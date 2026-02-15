import { v4 as uuidv4 } from 'uuid';
import { PublishHistory } from '../types';

// In-memory storage for MVP (replace with database in production)
const publishHistoryStore: Map<string, PublishHistory> = new Map();

export interface CreatePublishHistoryInput {
  productName: string;
  shopifyId?: string;
  status: 'success' | 'failed';
  errorMessage?: string;
  shopifyUrl?: string;
}

export interface PublishHistoryFilter {
  status?: 'success' | 'failed';
  startDate?: Date;
  endDate?: Date;
  search?: string;
  limit?: number;
  offset?: number;
}

/**
 * Create a new publish history entry
 */
export function createPublishHistory(input: CreatePublishHistoryInput): PublishHistory {
  const history: PublishHistory = {
    id: uuidv4(),
    productName: input.productName,
    shopifyId: input.shopifyId,
    status: input.status,
    publishedAt: new Date(),
    errorMessage: input.errorMessage,
    shopifyUrl: input.shopifyUrl,
  };

  publishHistoryStore.set(history.id, history);
  return history;
}

/**
 * Get publish history by ID
 */
export function getPublishHistoryById(id: string): PublishHistory | undefined {
  return publishHistoryStore.get(id);
}

/**
 * Get all publish history with filtering
 */
export function getPublishHistory(filter: PublishHistoryFilter = {}): {
  items: PublishHistory[];
  total: number;
} {
  let items = Array.from(publishHistoryStore.values());

  // Apply filters
  if (filter.status) {
    items = items.filter(h => h.status === filter.status);
  }

  if (filter.startDate) {
    items = items.filter(h => h.publishedAt >= filter.startDate!);
  }

  if (filter.endDate) {
    items = items.filter(h => h.publishedAt <= filter.endDate!);
  }

  if (filter.search) {
    const searchLower = filter.search.toLowerCase();
    items = items.filter(h => 
      h.productName.toLowerCase().includes(searchLower)
    );
  }

  // Sort by published date (newest first)
  items.sort((a, b) => b.publishedAt.getTime() - a.publishedAt.getTime());

  const total = items.length;

  // Apply pagination
  const offset = filter.offset || 0;
  const limit = filter.limit || 50;
  items = items.slice(offset, offset + limit);

  return { items, total };
}

/**
 * Get publish statistics
 */
export function getPublishStats(): {
  total: number;
  success: number;
  failed: number;
  today: number;
  thisWeek: number;
} {
  const all = Array.from(publishHistoryStore.values());
  const now = new Date();
  const today = new Date(now.getFullYear(), now.getMonth(), now.getDate());
  const weekAgo = new Date(today.getTime() - 7 * 24 * 60 * 60 * 1000);

  return {
    total: all.length,
    success: all.filter(h => h.status === 'success').length,
    failed: all.filter(h => h.status === 'failed').length,
    today: all.filter(h => h.publishedAt >= today).length,
    thisWeek: all.filter(h => h.publishedAt >= weekAgo).length,
  };
}

/**
 * Delete publish history entry
 */
export function deletePublishHistory(id: string): boolean {
  return publishHistoryStore.delete(id);
}
