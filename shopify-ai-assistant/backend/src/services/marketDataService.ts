import prisma from '../lib/prisma';
import logger from '../utils/logger';

export interface CreateMarketDataInput {
  name: string;
  category: string;
  priceMin: number;
  priceMax: number;
  salesEstimate: number;
  trend: 'up' | 'down' | 'stable';
  source: string;
}

export interface MarketDataFilter {
  category?: string;
  trend?: string;
  limit?: number;
  offset?: number;
}

/**
 * Create multiple market data entries
 */
export async function createMarketDataBatch(data: CreateMarketDataInput[]) {
  const childLogger = logger.child({ service: 'marketData' });
  
  try {
    const result = await prisma.marketData.createMany({
      data: data.map(item => ({
        ...item,
        trend: item.trend as string,
      })),
    });
    
    childLogger.info('Market data batch created', { count: result.count });
    return result.count;
  } catch (error) {
    childLogger.error('Failed to create market data batch', { error });
    throw error;
  }
}

/**
 * Get all market data with filtering
 */
export async function getMarketData(filter: MarketDataFilter = {}) {
  const { category, trend, limit = 50, offset = 0 } = filter;
  
  const where: any = {};
  if (category) where.category = category;
  if (trend) where.trend = trend;
  
  const [data, total] = await Promise.all([
    prisma.marketData.findMany({
      where,
      orderBy: { createdAt: 'desc' },
      take: limit,
      skip: offset,
    }),
    prisma.marketData.count({ where }),
  ]);
  
  return { data, total };
}

/**
 * Delete market data by ID
 */
export async function deleteMarketData(id: string) {
  try {
    await prisma.marketData.delete({
      where: { id },
    });
    return true;
  } catch (error) {
    return false;
  }
}

/**
 * Clear all market data (for testing)
 */
export async function clearMarketData() {
  await prisma.marketData.deleteMany();
}
