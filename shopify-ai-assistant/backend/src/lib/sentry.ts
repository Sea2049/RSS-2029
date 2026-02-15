import * as Sentry from '@sentry/node';
import { config } from '../config';
import logger from '../utils/logger';

export function initSentry() {
  if (!config.sentryDsn) {
    logger.info('Sentry not configured, skipping error tracking');
    return;
  }

  Sentry.init({
    dsn: config.sentryDsn,
    environment: config.nodeEnv,
    tracesSampleRate: 1.0,
    integrations: [
      // Enable HTTP calls tracing
      Sentry.httpIntegration(),
    ],
  });

  logger.info('Sentry initialized');
}

export function captureException(error: Error, context?: Record<string, any>) {
  if (config.sentryDsn) {
    Sentry.captureException(error, { extra: context });
  }
  logger.error('Exception captured', { error, context });
}

export function captureMessage(message: string, level: Sentry.SeverityLevel = 'info') {
  if (config.sentryDsn) {
    Sentry.captureMessage(message, level);
  }
  logger.info(message);
}

export default Sentry;
