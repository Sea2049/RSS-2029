import axios, { AxiosError, type AxiosInstance, type AxiosRequestConfig } from 'axios';
import { config } from '../config';

// Create axios instance
const apiClient: AxiosInstance = axios.create({
  baseURL: config.API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
  timeout: 30000, // 30 seconds
});

// Request interceptor
apiClient.interceptors.request.use(
  (config) => {
    // Add trace ID for request tracking
    const traceId = Math.random().toString(36).substring(2, 15);
    config.headers['X-Trace-Id'] = traceId;
    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

// Response interceptor
apiClient.interceptors.response.use(
  (response) => response,
  (error: AxiosError) => {
    if (error.response) {
      // Server returned error response
      console.error('API Error:', error.response.data);
    } else if (error.request) {
      // Request made but no response
      console.error('Network Error:', error.message);
    } else {
      // Error in setting up request
      console.error('Request Error:', error.message);
    }
    return Promise.reject(error);
  }
);

// Generic API request wrapper
export async function apiRequest<T>(
  method: string,
  url: string,
  data?: unknown,
  config?: AxiosRequestConfig
): Promise<T> {
  const response = await apiClient.request({
    method,
    url,
    data,
    ...config,
  });
  return response.data;
}

// API Endpoints
export const api = {
  // Health
  health: () => apiRequest<{ status: string }>('GET', '/health'),

  // Shopify
  shopify: {
    getProducts: () => apiRequest<{ success: boolean; data: any[] }>('GET', '/api/shopify/products'),
    createProduct: (data: {
      title: string;
      description: string;
      price: number;
      tags?: string[];
    }) => apiRequest<{ success: boolean; data: any }>('POST', '/api/shopify/products', data),
  },

  // Market Data
  marketData: {
    upload: (file: File) => {
      const formData = new FormData();
      formData.append('file', file);
      return apiRequest<{ success: boolean; data: any }>('POST', '/api/market-data/upload', formData, {
        headers: { 'Content-Type': 'multipart/form-data' },
      });
    },
    getAll: (params?: { category?: string; limit?: number }) =>
      apiRequest<{ success: boolean; data: any[] }>('GET', '/api/market-data', undefined, { params }),
  },

  // AI
  ai: {
    getRecommendations: (data: { budget: number; category: string; count?: number }) =>
      apiRequest<{ success: boolean; data: any }>('POST', '/api/ai/recommendations', data),
    
    getPricing: (data: { cost: number; category: string; marketAverage?: number }) =>
      apiRequest<{ success: boolean; data: any }>('POST', '/api/ai/pricing', data),
    
    calculatePricing: (data: { sellingPrice: number; cost: number; marketAverage?: number }) =>
      apiRequest<{ success: boolean; data: any }>('POST', '/api/ai/calculate-pricing', data),
    
    generateTitle: (data: { productName: string; category: string; targetAudience: string; count?: number }) =>
      apiRequest<{ success: boolean; data: { titles: any[] } }>('POST', '/api/ai/generate-title', data),
    
    generateDescription: (data: { productName: string; title: string; category: string; audience: string }) =>
      apiRequest<{ success: boolean; data: any }>('POST', '/api/ai/generate-description', data),
    
    generateTags: (data: { productName: string; title: string; description: string; category: string }) =>
      apiRequest<{ success: boolean; data: any }>('POST', '/api/ai/generate-tags', data),
  },

  // Publish History
  publishHistory: {
    getAll: (params?: { status?: string; search?: string; limit?: number; offset?: number }) =>
      apiRequest<{ success: boolean; data: any[]; meta: any }>('GET', '/api/publish-history', undefined, { params }),
    getStats: () => apiRequest<{ success: boolean; data: any }>('GET', '/api/publish-history/stats'),
    delete: (id: string) => apiRequest<{ success: boolean }>('DELETE', `/api/publish-history/${id}`),
  },
};

export default apiClient;
