import { z } from 'zod';
import dotenv from 'dotenv';

// Load environment variables
dotenv.config();

// Define configuration schema with validation
const configSchema = z.object({
  // Server
  port: z.number().default(3001),
  nodeEnv: z.enum(['development', 'production', 'test']).default('development'),
  
  // Shopify - allow placeholder values for demo mode
  shopify: z.object({
    shopDomain: z.string().default('demo-shop.myshopify.com'),
    accessToken: z.string().default('demo-token'),
  }),
  
  // OpenAI - allow empty for demo mode (will use fallback)
  openai: z.object({
    apiKey: z.string().default(''),
    model: z.string().default('gpt-4'),
  }),
  
  // Security - min 32 chars or default
  encryptionKey: z.string().default('demo-encryption-key-32chars-long!'),
  
  // Optional: Database
  databaseUrl: z.string().optional(),
  
  // Optional: Monitoring
  sentryDsn: z.string().optional(),
  logLevel: z.enum(['debug', 'info', 'warn', 'error']).default('info'),
});

export type Config = z.infer<typeof configSchema>;

// Parse and validate configuration
function loadConfig(): Config {
  const rawConfig = {
    port: process.env.PORT ? parseInt(process.env.PORT, 10) : 3001,
    nodeEnv: process.env.NODE_ENV || 'development',
    shopify: {
      shopDomain: process.env.SHOPIFY_SHOP_DOMAIN || 'demo-shop.myshopify.com',
      accessToken: process.env.SHOPIFY_ACCESS_TOKEN || 'demo-token',
    },
    openai: {
      apiKey: process.env.OPENAI_API_KEY || '',
      model: process.env.OPENAI_MODEL || 'gpt-4',
    },
    encryptionKey: process.env.ENCRYPTION_KEY || 'demo-encryption-key-32chars-long!',
    databaseUrl: process.env.DATABASE_URL,
    sentryDsn: process.env.SENTRY_DSN,
  };

  const result = configSchema.safeParse(rawConfig);

  if (!result.success) {
    const errors = result.error.errors.map(e => `${e.path.join('.')}: ${e.message}`);
    console.error('❌ Configuration validation failed:');
    errors.forEach(error => console.error(`   - ${error}`));
    process.exit(1);
  }

  return result.data;
}

// Export validated config
export const config = loadConfig();

// Export individual config sections for convenience
export const { port, nodeEnv, shopify, openai, encryptionKey } = config;

export default config;
