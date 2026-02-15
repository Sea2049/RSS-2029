import crypto from 'crypto';
import { encryptionKey } from '../config';
import logger from './logger';

const ALGORITHM = 'aes-256-gcm';
const IV_LENGTH = 16;
const AUTH_TAG_LENGTH = 16;
const KEY_LENGTH = 32;

/**
 * Get encryption key from config, padded or truncated to 32 bytes
 */
function getKey(): Buffer {
  const keyBuffer = Buffer.from(encryptionKey, 'utf8');
  
  if (keyBuffer.length < KEY_LENGTH) {
    // Pad with zeros if too short
    return Buffer.concat([keyBuffer, Buffer.alloc(KEY_LENGTH - keyBuffer.length)]);
  }
  
  if (keyBuffer.length > KEY_LENGTH) {
    // Truncate if too long
    return keyBuffer.slice(0, KEY_LENGTH);
  }
  
  return keyBuffer;
}

/**
 * Encrypt sensitive data using AES-256-GCM
 */
export function encrypt(text: string): string {
  try {
    const iv = crypto.randomBytes(IV_LENGTH);
    const key = getKey();
    const cipher = crypto.createCipheriv(ALGORITHM, key, iv);
    
    let encrypted = cipher.update(text, 'utf8', 'hex');
    encrypted += cipher.final('hex');
    
    const authTag = cipher.getAuthTag();
    
    // Combine IV, authTag, and encrypted data
    const result = iv.toString('hex') + ':' + authTag.toString('hex') + ':' + encrypted;
    
    logger.debug('Data encrypted successfully');
    return result;
  } catch (error) {
    logger.error('Encryption failed', { error });
    throw new Error('Failed to encrypt data');
  }
}

/**
 * Decrypt data that was encrypted using AES-256-GCM
 */
export function decrypt(encryptedData: string): string {
  try {
    const parts = encryptedData.split(':');
    
    if (parts.length !== 3) {
      throw new Error('Invalid encrypted data format');
    }
    
    const iv = Buffer.from(parts[0], 'hex');
    const authTag = Buffer.from(parts[1], 'hex');
    const encrypted = parts[2];
    
    const key = getKey();
    const decipher = crypto.createDecipheriv(ALGORITHM, key, iv);
    decipher.setAuthTag(authTag);
    
    let decrypted = decipher.update(encrypted, 'hex', 'utf8');
    decrypted += decipher.final('utf8');
    
    logger.debug('Data decrypted successfully');
    return decrypted;
  } catch (error) {
    logger.error('Decryption failed', { error });
    throw new Error('Failed to decrypt data');
  }
}

/**
 * Mask sensitive token for logging
 * Example: shpat_xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx -> shpat_****xxxx
 */
export function maskToken(token: string): string {
  if (!token || token.length < 8) {
    return '****';
  }
  
  const prefix = token.slice(0, 6);
  const suffix = token.slice(-4);
  return `${prefix}****${suffix}`;
}

/**
 * Check if text appears to be encrypted (has the correct format)
 */
export function isEncrypted(text: string): boolean {
  if (!text) return false;
  const parts = text.split(':');
  return parts.length === 3 && 
         parts[0].length === IV_LENGTH * 2 && 
         parts[1].length === AUTH_TAG_LENGTH * 2;
}
