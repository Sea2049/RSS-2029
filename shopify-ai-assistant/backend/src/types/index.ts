/**
 * Shared TypeScript Types
 */

// Market Data Types
export interface MarketData {
  id: string;
  name: string;
  category: string;
  priceRange: {
    min: number;
    max: number;
  };
  salesEstimate: number;
  trend: 'up' | 'down' | 'stable';
  source: string;
  createdAt: Date;
}

export interface MarketDataInput {
  name: string;
  category: string;
  priceMin: number;
  priceMax: number;
  salesEstimate: number;
  trend: 'up' | 'down' | 'stable';
}

// AI Recommendation Types
export interface ProductRecommendation {
  name: string;
  demand: 'high' | 'medium' | 'low';
  competition: 'high' | 'medium' | 'low';
  profitMargin: number;
  reasoning: string;
  marketData?: MarketData;
}

export interface RecommendationResponse {
  recommendations: ProductRecommendation[];
  metadata: {
    budget: number;
    category: string;
    generatedAt: string;
    count: number;
  };
}

// AI Pricing Types
export interface PricingSuggestion {
  suggestedPrice: number;
  marketAverage: number;
  profitMargin: number;
  strategy: string;
}

export interface PricingCalculation {
  sellingPrice: number;
  cost: number;
  profit: number;
  profitMargin: number;
  competitiveness: 'high' | 'medium' | 'low';
  priceVsMarket: number; // percentage difference from market average
}

// AI Content Generation Types
export interface GeneratedTitle {
  title: string;
  keywords: string[];
}

export interface GeneratedDescription {
  content: string;
  sections: {
    opening: string;
    features: string[];
    scenarios: string;
    specs: string;
    callToAction: string;
  };
}

export interface GeneratedTags {
  tags: string[];
  categories: {
    core: string[];
    longTail: string[];
    category: string[];
    scenario: string[];
  };
}

// Shopify Product Types
export interface ShopifyProduct {
  id?: string;
  title: string;
  description: string;
  price: number;
  compareAtPrice?: number;
  tags: string[];
  images?: string[];
  inventory?: number;
}

// Publishing Types
export interface PublishHistory {
  id: string;
  productName: string;
  shopifyId?: string;
  status: 'success' | 'failed';
  publishedAt: Date;
  errorMessage?: string;
  shopifyUrl?: string;
}

// API Response Types
export interface ApiResponse<T> {
  success: boolean;
  data?: T;
  error?: string;
  message?: string;
  meta?: {
    count?: number;
    responseTime?: string;
    page?: number;
    totalPages?: number;
  };
}
