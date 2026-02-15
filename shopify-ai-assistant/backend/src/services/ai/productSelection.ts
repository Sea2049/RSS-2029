import { chatCompletion } from './openai';
import { getMarketData } from '../marketDataService';
import logger from '../../utils/logger';
import { ProductRecommendation, RecommendationResponse } from '../../types';

interface AIRecommendationResponse {
  recommendations: Array<{
    name: string;
    demand: 'high' | 'medium' | 'low';
    competition: 'high' | 'medium' | 'low';
    profit_margin: number;
    reasoning: string;
  }>;
}

/**
 * Get product recommendations based on budget and category
 */
export async function getRecommendations(
  budget: number,
  category: string,
  options: {
    count?: number;
    useUploadedData?: boolean;
  } = {}
): Promise<RecommendationResponse> {
  const childLogger = logger.child({ service: 'productSelection' });
  const startTime = Date.now();
  
  try {
    // Get market data (use uploaded data if available)
    let marketData: any[] = [];
    
    if (options.useUploadedData !== false) {
      const { data } = await getMarketData({
        category: category || undefined,
        limit: 100,
      });
      marketData = data;
    }
    
    // Prepare market data summary for AI
    const marketDataSummary = marketData.length > 0
      ? marketData.slice(0, 20).map((d: any) => ({
          name: d.name,
          category: d.category,
          priceRange: `${d.priceMin}-${d.priceMax}`,
          trend: d.trend,
          salesEstimate: d.salesEstimate,
        }))
      : 'No specific market data available. Please provide general recommendations.';
    
    const messages = [
      {
        role: 'system' as const,
        content: `You are an expert e-commerce product selection assistant. Your task is to recommend products for a Shopify store based on budget and category.

Analyze market trends, competition, and profit potential to provide the best recommendations.

Respond in JSON format with the following structure:
{
  "recommendations": [
    {
      "name": "Product name",
      "demand": "high|medium|low",
      "competition": "high|medium|low",
      "profit_margin": 45,
      "reasoning": "Brief explanation of why this is a good choice"
    }
  ]
}`,
      },
      {
        role: 'user' as const,
        content: `Please recommend ${options.count || 10} products for my Shopify store.

Budget: ${budget} CNY
Category preference: ${category || 'Any'}

Market data available:
${JSON.stringify(marketDataSummary, null, 2)}

Please provide recommendations that:
1. Fit within the budget for initial inventory
2. Have good profit potential
3. Match current market trends
4. Consider competition levels`,
      },
    ];
    
    childLogger.info('Requesting AI recommendations', { budget, category });
    
    const aiResponse = await chatCompletion<AIRecommendationResponse>(messages, {
      temperature: 0.7,
      maxTokens: 2000,
    });
    
    // Transform and enrich recommendations
    const recommendations: ProductRecommendation[] = aiResponse.recommendations.map(rec => {
      // Try to find matching market data
      const matchingData = marketData.find(d => 
        d.name.toLowerCase().includes(rec.name.toLowerCase()) ||
        rec.name.toLowerCase().includes(d.name.toLowerCase())
      );
      
      return {
        name: rec.name,
        demand: rec.demand,
        competition: rec.competition,
        profitMargin: rec.profit_margin,
        reasoning: rec.reasoning,
        marketData: matchingData,
      };
    });
    
    const duration = Date.now() - startTime;
    
    childLogger.info('Recommendations generated', {
      count: recommendations.length,
      duration,
    });
    
    return {
      recommendations,
      metadata: {
        budget,
        category,
        generatedAt: new Date().toISOString(),
        count: recommendations.length,
      },
    };
  } catch (error) {
    childLogger.error('Failed to generate recommendations', { error });
    throw error;
  }
}

/**
 * Fallback recommendations when AI service fails
 */
export function getFallbackRecommendations(category: string): ProductRecommendation[] {
  const fallbacks: Record<string, ProductRecommendation[]> = {
    '家居': [
      { name: '智能LED台灯', demand: 'high', competition: 'medium', profitMargin: 40, reasoning: '智能家居趋势，需求稳定增长' },
      { name: '收纳整理盒套装', demand: 'medium', competition: 'low', profitMargin: 55, reasoning: '实用性强，复购率高' },
      { name: '香薰蜡烛', demand: 'medium', competition: 'medium', profitMargin: 60, reasoning: '生活品质提升需求' },
    ],
    '电子': [
      { name: '无线蓝牙耳机', demand: 'high', competition: 'high', profitMargin: 35, reasoning: '刚需产品，市场成熟' },
      { name: '手机支架', demand: 'high', competition: 'medium', profitMargin: 50, reasoning: '低客单价，高转化' },
    ],
    'default': [
      { name: '创意马克杯', demand: 'medium', competition: 'low', profitMargin: 50, reasoning: '通用产品，适合新手' },
      { name: '环保购物袋', demand: 'medium', competition: 'low', profitMargin: 45, reasoning: '环保趋势，政策利好' },
      { name: '手机壳', demand: 'high', competition: 'high', profitMargin: 40, reasoning: '刚需高频，款式多样' },
    ],
  };
  
  return fallbacks[category] || fallbacks['default'];
}
