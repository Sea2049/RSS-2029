import { shopifyApi, ApiVersion } from '@shopify/shopify-api';
import '@shopify/shopify-api/adapters/node';
import { shopify as shopifyConfig } from '../../config';
import { decrypt } from '../../utils/encryption';
import logger from '../../utils/logger';

// Check if Shopify is configured (not using demo values)
const isConfigured = shopifyConfig.shopDomain !== 'demo-shop.myshopify.com' && 
                     shopifyConfig.shopDomain !== 'your-shop.myshopify.com' &&
                     !shopifyConfig.accessToken.startsWith('demo') &&
                     !shopifyConfig.accessToken.startsWith('shpat_xxx');

let shopify: ReturnType<typeof shopifyApi> | null = null;

// Initialize Shopify API client only if configured
if (isConfigured) {
  try {
    shopify = shopifyApi({
      apiKey: 'dummy-api-key',
      apiSecretKey: 'dummy-secret-key',
      apiVersion: ApiVersion.January24,
      scopes: ['read_products', 'write_products'],
      isCustomStoreApp: true,
      isEmbeddedApp: false,
      hostScheme: 'https',
      hostName: shopifyConfig.shopDomain,
    });
    logger.info('Shopify API client initialized');
  } catch (error) {
    logger.error('Failed to initialize Shopify API client', { error });
  }
} else {
  logger.warn('Shopify not configured, using mock mode');
}

/**
 * Get authenticated Shopify session
 */
export function getShopifySession() {
  if (!shopify) {
    throw new Error('Shopify not configured');
  }
  
  // Decrypt the access token if it's encrypted
  let accessToken = shopifyConfig.accessToken;
  
  try {
    if (accessToken.includes(':')) {
      accessToken = decrypt(accessToken);
      logger.debug('Shopify token decrypted successfully');
    }
  } catch (error) {
    logger.debug('Using plaintext Shopify token (not encrypted)');
  }
  
  const session = shopify.session.customAppSession(shopifyConfig.shopDomain);
  session.accessToken = accessToken;
  
  return session;
}

/**
 * Get Shopify GraphQL client
 */
export function getGraphQLClient() {
  const session = getShopifySession();
  return new shopify!.clients.Graphql({ session });
}

/**
 * Get Shopify REST client
 */
export function getRESTClient() {
  const session = getShopifySession();
  return new shopify!.clients.Rest({ session });
}

/**
 * Check if Shopify is configured
 */
export function isShopifyConfigured(): boolean {
  return isConfigured && shopify !== null;
}

export { shopify };
export default shopify;
