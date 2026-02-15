import express from 'express';
import cors from 'cors';
import helmet from 'helmet';
import dotenv from 'dotenv';
import { v4 as uuidv4 } from 'uuid';
import { config, port } from './config';
import logger from './utils/logger';
import shopifyRoutes from './routes/shopify';
import marketDataRoutes from './routes/marketData';
import aiRoutes from './routes/ai';
import publishHistoryRoutes from './routes/publishHistory';

// Load environment variables
dotenv.config();

const app = express();

// Middleware
app.use(helmet());
app.use(cors());
app.use(express.json());

// Request logging middleware with trace ID
app.use((req, res, next) => {
  req.startTime = Date.now();
  const traceId = req.headers['x-trace-id'] as string || uuidv4();
  req.traceId = traceId;
  
  const childLogger = logger.child({ traceId });
  
  childLogger.info('Request started', {
    method: req.method,
    path: req.path,
    ip: req.ip,
  });
  
  res.on('finish', () => {
    childLogger.info('Request completed', {
      method: req.method,
      path: req.path,
      statusCode: res.statusCode,
      duration: Date.now() - (req.startTime || Date.now()),
    });
  });
  
  next();
});

// Health check endpoint
app.get('/health', (req, res) => {
  res.json({ 
    status: 'ok', 
    timestamp: new Date().toISOString(),
    version: '1.0.0',
    environment: config.nodeEnv,
  });
});

// Root endpoint
app.get('/', (req, res) => {
  res.json({
    name: 'Shopify AI 运营助手 API',
    version: '1.0.0',
    status: 'running',
    environment: config.nodeEnv,
    endpoints: {
      health: '/health',
      shopify: {
        products: '/api/shopify/products',
      },
      marketData: {
        upload: '/api/market-data/upload',
        list: '/api/market-data',
      },
      ai: {
        recommendations: '/api/ai/recommendations',
        pricing: '/api/ai/pricing',
        calculatePricing: '/api/ai/calculate-pricing',
        generateTitle: '/api/ai/generate-title',
        generateDescription: '/api/ai/generate-description',
        generateTags: '/api/ai/generate-tags',
      },
      publishHistory: '/api/publish-history',
    },
  });
});

// API Routes
app.use('/api/shopify', shopifyRoutes);
app.use('/api/market-data', marketDataRoutes);
app.use('/api/ai', aiRoutes);
app.use('/api/publish-history', publishHistoryRoutes);

// 404 handler
app.use((req, res) => {
  res.status(404).json({
    success: false,
    error: 'Not Found',
    message: `Cannot ${req.method} ${req.path}`,
  });
});

// Error handler
app.use((err: any, req: express.Request, res: express.Response, _next: express.NextFunction) => {
  logger.error('Unhandled error', { error: err, path: req.path });
  res.status(500).json({
    success: false,
    error: 'Internal Server Error',
    message: config.nodeEnv === 'development' ? err.message : 'Something went wrong',
  });
});

// Start server
app.listen(port, () => {
  logger.info(`🚀 Server running on http://localhost:${port}`);
  logger.info(`📊 Health check: http://localhost:${port}/health`);
  logger.info(`🔧 Environment: ${config.nodeEnv}`);
});

export default app;
