import { create } from 'zustand';

export interface Product {
  id?: string;
  name: string;
  title: string;
  description: string;
  price: number;
  cost: number;
  tags: string[];
  category: string;
  images?: string[];
  // AI-generated content
  aiTitles?: Array<{ title: string; keywords: string[] }>;
  aiDescription?: {
    content: string;
    sections: {
      opening: string;
      features: string[];
      scenarios: string;
      specs: string;
      callToAction: string;
    };
  };
  aiTags?: string[];
  // Pricing
  suggestedPrice?: number;
  marketAverage?: number;
  profitMargin?: number;
  pricingStrategy?: string;
}

interface ProductState {
  // Current product being edited
  currentProduct: Product | null;
  
  // Product list
  products: Product[];
  
  // Publish history
  publishHistory: any[];
  publishStats: {
    total: number;
    success: number;
    failed: number;
    today: number;
    thisWeek: number;
  } | null;
  
  // Loading states
  isLoading: boolean;
  isPublishing: boolean;
  
  // Error
  error: string | null;
  
  // Actions
  setCurrentProduct: (product: Product | null) => void;
  updateCurrentProduct: (updates: Partial<Product>) => void;
  setProducts: (products: Product[]) => void;
  addProduct: (product: Product) => void;
  setPublishHistory: (history: any[]) => void;
  setPublishStats: (stats: any) => void;
  setLoading: (loading: boolean) => void;
  setPublishing: (publishing: boolean) => void;
  setError: (error: string | null) => void;
  reset: () => void;
}

const initialState = {
  currentProduct: null,
  products: [],
  publishHistory: [],
  publishStats: null,
  isLoading: false,
  isPublishing: false,
  error: null,
};

export const useProductStore = create<ProductState>((set) => ({
  ...initialState,
  
  setCurrentProduct: (product) => set({ currentProduct: product }),
  
  updateCurrentProduct: (updates) =>
    set((state) => ({
      currentProduct: state.currentProduct
        ? { ...state.currentProduct, ...updates }
        : null,
    })),
  
  setProducts: (products) => set({ products }),
  
  addProduct: (product) =>
    set((state) => ({
      products: [...state.products, product],
    })),
  
  setPublishHistory: (history) => set({ publishHistory: history }),
  
  setPublishStats: (stats) => set({ publishStats: stats }),
  
  setLoading: (loading) => set({ isLoading: loading }),
  
  setPublishing: (publishing) => set({ isPublishing: publishing }),
  
  setError: (error) => set({ error }),
  
  reset: () => set(initialState),
}));
