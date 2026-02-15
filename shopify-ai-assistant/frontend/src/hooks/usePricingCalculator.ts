import { useState, useCallback, useEffect } from 'react';
import { api } from '../services/api';

export interface PricingCalculation {
  sellingPrice: number;
  cost: number;
  profit: number;
  profitMargin: number;
  competitiveness: 'high' | 'medium' | 'low';
  priceVsMarket: number;
}

interface UsePricingCalculatorOptions {
  initialCost?: number;
  initialPrice?: number;
  marketAverage?: number;
}

export function usePricingCalculator(options: UsePricingCalculatorOptions = {}) {
  const { initialCost = 0, initialPrice = 0, marketAverage = 0 } = options;
  
  const [cost, setCost] = useState(initialCost);
  const [sellingPrice, setSellingPrice] = useState(initialPrice);
  const [calculation, setCalculation] = useState<PricingCalculation | null>(null);
  const [isCalculating, setIsCalculating] = useState(false);
  
  // Calculate pricing metrics
  const calculate = useCallback(async (price: number, costValue: number) => {
    if (price <= 0 || costValue < 0) {
      setCalculation(null);
      return;
    }
    
    setIsCalculating(true);
    
    try {
      const response = await api.ai.calculatePricing({
        sellingPrice: price,
        cost: costValue,
        marketAverage: marketAverage > 0 ? marketAverage : undefined,
      });
      
      if (response.success) {
        setCalculation(response.data);
      }
    } catch (error) {
      console.error('Failed to calculate pricing:', error);
      // Fallback calculation
      const profit = price - costValue;
      const profitMargin = price > 0 ? (profit / price) * 100 : 0;
      
      setCalculation({
        sellingPrice: price,
        cost: costValue,
        profit,
        profitMargin: Math.round(profitMargin * 100) / 100,
        competitiveness: 'medium',
        priceVsMarket: 0,
      });
    } finally {
      setIsCalculating(false);
    }
  }, [marketAverage]);
  
  // Recalculate when price or cost changes
  useEffect(() => {
    if (sellingPrice > 0) {
      calculate(sellingPrice, cost);
    }
  }, [sellingPrice, cost, calculate]);
  
  // Get competitiveness label
  const getCompetitivenessLabel = (competitiveness: string) => {
    switch (competitiveness) {
      case 'high':
        return '高竞争力 (低于市场均价)';
      case 'medium':
        return '中等竞争力 (接近市场均价)';
      case 'low':
        return '竞争力较低 (高于市场均价)';
      default:
        return '未知';
    }
  };
  
  // Get competitiveness color
  const getCompetitivenessColor = (competitiveness: string) => {
    switch (competitiveness) {
      case 'high':
        return '#22c55e'; // green
      case 'medium':
        return '#f59e0b'; // amber
      case 'low':
        return '#ef4444'; // red
      default:
        return '#6b7280'; // gray
    }
  };
  
  return {
    cost,
    setCost,
    sellingPrice,
    setSellingPrice,
    calculation,
    isCalculating,
    calculate,
    getCompetitivenessLabel,
    getCompetitivenessColor,
  };
}
