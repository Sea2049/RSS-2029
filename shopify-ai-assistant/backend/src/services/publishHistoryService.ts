import prisma from '../lib/prisma';
import logger from '../utils/logger';

export interface CreatePublishHistoryInput {
  productId?: string;
  productName: string;
  shopifyId?: string;
  status: 'success' | 'failed';
  errorMessage?: string;
  shopifyUrl?: string;
}

export interface PublishHistoryFilter {
  status?: 'success' | 'failed';
  search?: string;
  limit?: number;
  offset?: number;
}

/**
 * Create a new publish history entry
 */
export async function createPublishHistory(input: CreatePublishHistoryInput) {
  const childLogger = logger.child({ service: 'publishHistory' });
  
  try {
    const history = await prisma.publishHistory.create({
      data: {
        productId: input.productId || `temp-${Date.now()}`,
        productName: input.productName,
        shopifyId: input.shopifyId,
        status: input.status,
        errorMessage: input.errorMessage,
        shopifyUrl: input.shopifyUrl,
      },
    });
    
    childLogger.info('Publish history created', { id: history.id, status: input.status });
    return history;
  } catch (error) {
    childLogger.error('Failed to create publish history', { error });
    throw error;
  }
}

/**
 * Get publish history with filtering
 */
export async function getPublishHistory(filter: PublishHistoryFilter = {}) {
  const { status, search, limit = 50, offset = 0 } = filter;
  
  const where: any = {};
  if (status) where.status = status;
  if (search) {
    where.productName = {
      contains: search,
      mode: 'insensitive',
    };
  }
  
  const [items, total] = await Promise.all([
    prisma.publishHistory.findMany({
      where,
      orderBy: { publishedAt: 'desc' },
      take: limit,
      skip: offset,
    }),
    prisma.publishHistory.count({ where }),
  ]);
  
  return { items, total };
}

/**
 * Get publish statistics
 */
export async function getPublishStats() {
  const [total, success, failed, today, thisWeek] = await Promise.all([
    prisma.publishHistory.count(),
    prisma.publishHistory.count({ where: { status: 'success' } }),
    prisma.publishHistory.count({ where: { status: 'failed' } }),
    prisma.publishHistory.count({
      where: {
        publishedAt: {
          gte: new Date(new Date().setHours(0, 0, 0, 0)),
        },
      },
    }),
    prisma.publishHistory.count({
      where: {
        publishedAt: {
          gte: new Date(Date.now() - 7 * 24 * 60 * 60 * 1000),
        },
      },
    }),
  ]);
  
  return { total, success, failed, today, thisWeek };
}

/**
 * Delete publish history by ID
 */
export async function deletePublishHistory(id: string) {
  try {
    await prisma.publishHistory.delete({
      where: { id },
    });
    return true;
  } catch (error) {
    return false;
  }
}
