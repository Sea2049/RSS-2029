// Jest setup file
import dotenv from 'dotenv';

// Load test environment variables
dotenv.config({ path: '.env.test' });

// Set test environment
process.env.NODE_ENV = 'test';
process.env.DATABASE_URL = 'file:./test.db';
process.env.ENCRYPTION_KEY = 'test-encryption-key-32chars-long!!';
process.env.OPENAI_API_KEY = 'test-openai-key';
process.env.SHOPIFY_SHOP_DOMAIN = 'test-shop.myshopify.com';
process.env.SHOPIFY_ACCESS_TOKEN = 'test-token';

// Mock console methods in test
// global.console = {
//   ...console,
//   log: jest.fn(),
//   debug: jest.fn(),
//   info: jest.fn(),
//   warn: jest.fn(),
//   error: jest.fn(),
// };
