import { chatCompletion } from './openai';
import logger from '../../utils/logger';
import { PricingSuggestion, PricingCalculation } from '../../types';

interface AIPricingResponse {
  suggested_price: number;
  market_average: number;
  profit_margin: number;
  strategy: string;
}

/**
 * Get AI pricing suggestion
 */
export async function getPricingSuggestion(
  cost: number,
  category: string,
  options: {
    marketAverage?: number;
    targetMargin?: number;
    competitorPrices?: number[];
  } = {}
): Promise<PricingSuggestion> {
  const childLogger = logger.child({ service: 'pricing' });
  const startTime = Date.now();
  
  try {
    const messages = [
      {
        role: 'system' as const,
        content: `You are an expert e-commerce pricing strategist. Analyze the product and market conditions to provide optimal pricing recommendations.

Respond in JSON format:
{
  "suggested_price": 89.00,
  "market_average": 95.00,
  "profit_margin": 45.5,
  "strategy": "Pricing strategy explanation"
}`,
      },
      {
        role: 'user' as const,
        content: `Please provide pricing recommendation:

Product cost: ${cost} CNY
Category: ${category}
${options.marketAverage ? `Market average price: ${options.marketAverage} CNY` : ''}
${options.targetMargin ? `Target profit margin: ${options.targetMargin}%` : ''}
${options.competitorPrices ? `Competitor prices: ${options.competitorPrices.join(', ')} CNY` : ''}

Consider:
1. Market positioning (premium, mid-range, budget)
2. Profitability
3. Competitive landscape
4. Psychological pricing`,
      },
    ];
    
    childLogger.info('Requesting AI pricing suggestion', { cost, category });
    
    const aiResponse = await chatCompletion<AIPricingResponse>(messages, {
      temperature: 0.5,
      maxTokens: 500,
    });
    
    const duration = Date.now() - startTime;
    
    childLogger.info('Pricing suggestion generated', {
      suggestedPrice: aiResponse.suggested_price,
      duration,
    });
    
    return {
      suggestedPrice: aiResponse.suggested_price,
      marketAverage: aiResponse.market_average,
      profitMargin: aiResponse.profit_margin,
      strategy: aiResponse.strategy,
    };
  } catch (error) {
    childLogger.error('Failed to generate pricing suggestion', { error });
    
    // Return fallback pricing
    const fallbackMargin = options.targetMargin || 50;
    const suggestedPrice = Math.ceil(cost * (1 + fallbackMargin / 100));
    
    return {
      suggestedPrice,
      marketAverage: options.marketAverage || suggestedPrice,
      profitMargin: fallbackMargin,
      strategy: '使用标准利润率定价（AI服务暂时不可用）',
    };
  }
}

/**
 * Calculate pricing metrics based on selling price and cost
 */
export function calculatePricing(
  sellingPrice: number,
  cost: number,
  marketAverage?: number
): PricingCalculation {
  const profit = sellingPrice - cost;
  const profitMargin = (profit / sellingPrice) * 100;
  
  // Calculate competitiveness
  let competitiveness: 'high' | 'medium' | 'low' = 'medium';
  let priceVsMarket = 0;
  
  if (marketAverage && marketAverage > 0) {
    priceVsMarket = ((sellingPrice - marketAverage) / marketAverage) * 100;
    
    if (priceVsMarket <= -10) {
      competitiveness = 'high';
    } else if (priceVsMarket >= 10) {
      competitiveness = 'low';
    } else {
      competitiveness = 'medium';
    }
  }
  
  return {
    sellingPrice,
    cost,
    profit,
    profitMargin: Math.round(profitMargin * 100) / 100,
    competitiveness,
    priceVsMarket: Math.round(priceVsMarket * 100) / 100,
  };
}

/**
 * Generate price adjustment suggestions
 */
export function getPriceAdjustments(
  basePrice: number,
  cost: number
): Array<{ price: number; reason: string }> {
  const adjustments = [];
  
  // Psychological pricing
  adjustments.push({
    price: Math.floor(basePrice) - 0.01,
    reason: '心理定价：x.99 更有吸引力',
  });
  
  // Round number
  adjustments.push({
    price: Math.round(basePrice / 10) * 10,
    reason: '整数定价：高端定位',
  });
  
  // Higher margin
  const higherPrice = Math.ceil(basePrice * 1.1);
  const higherMargin = ((higherPrice - cost) / higherPrice) * 100;
  adjustments.push({
    price: higherPrice,
    reason: `提高利润率至 ${Math.round(higherMargin)}%`,
  });
  
  // Lower price for volume
  const lowerPrice = Math.floor(basePrice * 0.9);
  adjustments.push({
    price: lowerPrice,
    reason: '薄利多销：提高竞争力',
  });
  
  return adjustments;
}
