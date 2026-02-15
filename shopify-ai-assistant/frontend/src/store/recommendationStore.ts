import { create } from 'zustand';

export interface Recommendation {
  name: string;
  demand: 'high' | 'medium' | 'low';
  competition: 'high' | 'medium' | 'low';
  profitMargin: number;
  reasoning: string;
  marketData?: {
    priceRange: { min: number; max: number };
    trend: 'up' | 'down' | 'stable';
  };
}

interface RecommendationState {
  recommendations: Recommendation[];
  selectedRecommendation: Recommendation | null;
  isLoading: boolean;
  error: string | null;
  lastQuery: { budget: number; category: string } | null;
  
  // Actions
  setRecommendations: (recommendations: Recommendation[]) => void;
  selectRecommendation: (recommendation: Recommendation | null) => void;
  setLoading: (loading: boolean) => void;
  setError: (error: string | null) => void;
  setLastQuery: (query: { budget: number; category: string }) => void;
  reset: () => void;
}

const initialState = {
  recommendations: [],
  selectedRecommendation: null,
  isLoading: false,
  error: null,
  lastQuery: null,
};

export const useRecommendationStore = create<RecommendationState>((set) => ({
  ...initialState,
  
  setRecommendations: (recommendations) => set({ recommendations }),
  
  selectRecommendation: (recommendation) =>
    set({ selectedRecommendation: recommendation }),
  
  setLoading: (loading) => set({ isLoading: loading }),
  
  setError: (error) => set({ error }),
  
  setLastQuery: (query) => set({ lastQuery: query }),
  
  reset: () => set(initialState),
}));
