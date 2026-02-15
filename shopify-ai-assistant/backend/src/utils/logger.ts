import winston from 'winston';
import { config } from '../config';

// Custom format for structured JSON logging
const jsonFormat = winston.format.combine(
  winston.format.timestamp({ format: 'ISO-8601' }),
  winston.format.errors({ stack: true }),
  winston.format.json()
);

// Development format with colors
const devFormat = winston.format.combine(
  winston.format.colorize(),
  winston.format.timestamp({ format: 'YYYY-MM-DD HH:mm:ss' }),
  winston.format.printf(({ level, message, timestamp, ...metadata }) => {
    let msg = `${timestamp} [${level}]: ${message}`;
    if (Object.keys(metadata).length > 0) {
      msg += ` ${JSON.stringify(metadata)}`;
    }
    return msg;
  })
);

// Create logger instance
const logger = winston.createLogger({
  level: config.nodeEnv === 'production' ? 'info' : 'debug',
  defaultMeta: {
    service: 'shopify-ai-assistant',
    environment: config.nodeEnv,
  },
  transports: [
    // Console transport
    new winston.transports.Console({
      format: config.nodeEnv === 'production' ? jsonFormat : devFormat,
    }),
    
    // File transport for production
    ...(config.nodeEnv === 'production'
      ? [
          new winston.transports.File({
            filename: 'logs/error.log',
            level: 'error',
            format: jsonFormat,
          }),
          new winston.transports.File({
            filename: 'logs/combined.log',
            format: jsonFormat,
          }),
        ]
      : []),
  ],
  // Don't exit on uncaught errors
  exitOnError: false,
});

// Create a child logger with trace ID for request context
export function createChildLogger(traceId: string) {
  return logger.child({ traceId });
}

// Export logger instance
export default logger;
