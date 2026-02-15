/**
 * Frontend Configuration
 * 
 * All environment variables must be prefixed with VITE_ to be exposed to the client.
 */

export const config = {
  // API
  API_BASE_URL: import.meta.env.VITE_API_BASE_URL || 'http://localhost:3001',
  
  // App
  APP_NAME: 'Shopify AI 运营助手',
  APP_VERSION: '1.0.0',
  
  // Feature Flags
  FEATURES: {
    ENABLE_AI_DEBUG: import.meta.env.VITE_ENABLE_AI_DEBUG === 'true',
    ENABLE_MOCK_DATA: import.meta.env.VITE_ENABLE_MOCK_DATA === 'true',
  },
} as const;

// Validate required config
export function validateConfig(): void {
  // Frontend has no required env vars for MVP
  // All sensitive config stays in backend
}

export default config;
