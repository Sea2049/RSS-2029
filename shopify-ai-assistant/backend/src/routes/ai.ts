import { Router } from 'express';
import logger from '../utils/logger';
import { getRecommendations, getFallbackRecommendations } from '../services/ai/productSelection';
import { getPricingSuggestion, calculatePricing } from '../services/ai/pricing';
import { generateTitles, generateDescription, generateTags } from '../services/ai/contentGeneration';

const router = Router();

/**
 * POST /api/ai/recommendations
 * Get AI product recommendations
 */
router.post('/recommendations', async (req, res) => {
  const childLogger = logger.child({ traceId: req.traceId, service: 'ai' });
  const startTime = Date.now();
  
  try {
    const { budget, category, count = 10, useUploadedData = true } = req.body;
    
    // Validate input
    if (!budget || typeof budget !== 'number' || budget <= 0) {
      return res.status(400).json({
        success: false,
        error: 'Invalid budget. Must be a positive number.',
      });
    }
    
    if (!category || typeof category !== 'string') {
      return res.status(400).json({
        success: false,
        error: 'Category is required.',
      });
    }
    
    childLogger.info('Getting recommendations', { budget, category, count });
    
    let result;
    try {
      result = await getRecommendations(budget, category, {
        count,
        useUploadedData,
      });
    } catch (aiError) {
      childLogger.warn('AI service failed, using fallback', { error: aiError });
      // Use fallback recommendations
      const fallbackRecs = getFallbackRecommendations(category);
      result = {
        recommendations: fallbackRecs,
        metadata: {
          budget,
          category,
          generatedAt: new Date().toISOString(),
          count: fallbackRecs.length,
        },
      };
    }
    
    const duration = Date.now() - startTime;
    
    res.json({
      success: true,
      data: result,
      meta: {
        responseTime: `${duration}ms`,
      },
    });
  } catch (error) {
    childLogger.error('Failed to get recommendations', { error });
    res.status(500).json({
      success: false,
      error: 'Failed to generate recommendations',
      message: error instanceof Error ? error.message : 'Unknown error',
    });
  }
});

/**
 * POST /api/ai/pricing
 * Get AI pricing suggestion
 */
router.post('/pricing', async (req, res) => {
  const childLogger = logger.child({ traceId: req.traceId, service: 'ai' });
  const startTime = Date.now();
  
  try {
    const { cost, category, marketAverage, targetMargin } = req.body;
    
    // Validate input
    if (!cost || typeof cost !== 'number' || cost <= 0) {
      return res.status(400).json({
        success: false,
        error: 'Invalid cost. Must be a positive number.',
      });
    }
    
    if (!category || typeof category !== 'string') {
      return res.status(400).json({
        success: false,
        error: 'Category is required.',
      });
    }
    
    childLogger.info('Getting pricing suggestion', { cost, category });
    
    const suggestion = await getPricingSuggestion(cost, category, {
      marketAverage,
      targetMargin,
    });
    
    const duration = Date.now() - startTime;
    
    res.json({
      success: true,
      data: suggestion,
      meta: {
        responseTime: `${duration}ms`,
      },
    });
  } catch (error) {
    childLogger.error('Failed to get pricing', { error });
    res.status(500).json({
      success: false,
      error: 'Failed to generate pricing suggestion',
    });
  }
});

/**
 * POST /api/ai/calculate-pricing
 * Calculate pricing metrics for a given price
 */
router.post('/calculate-pricing', (req, res) => {
  const childLogger = logger.child({ traceId: req.traceId, service: 'ai' });
  
  try {
    const { sellingPrice, cost, marketAverage } = req.body;
    
    if (!sellingPrice || !cost || typeof sellingPrice !== 'number' || typeof cost !== 'number') {
      return res.status(400).json({
        success: false,
        error: 'Invalid input. sellingPrice and cost are required numbers.',
      });
    }
    
    const calculation = calculatePricing(sellingPrice, cost, marketAverage);
    
    childLogger.info('Pricing calculated', { sellingPrice, cost, margin: calculation.profitMargin });
    
    res.json({
      success: true,
      data: calculation,
    });
  } catch (error) {
    childLogger.error('Failed to calculate pricing', { error });
    res.status(500).json({
      success: false,
      error: 'Failed to calculate pricing',
    });
  }
});

/**
 * POST /api/ai/generate-title
 * Generate product titles
 */
router.post('/generate-title', async (req, res) => {
  const childLogger = logger.child({ traceId: req.traceId, service: 'ai' });
  const startTime = Date.now();
  
  try {
    const { productName, category, targetAudience, count = 3, keywords } = req.body;
    
    if (!productName || !category || !targetAudience) {
      return res.status(400).json({
        success: false,
        error: 'productName, category, and targetAudience are required.',
      });
    }
    
    childLogger.info('Generating titles', { productName, category });
    
    const titles = await generateTitles(productName, category, targetAudience, {
      count,
      keywords,
    });
    
    const duration = Date.now() - startTime;
    
    res.json({
      success: true,
      data: { titles },
      meta: {
        responseTime: `${duration}ms`,
      },
    });
  } catch (error) {
    childLogger.error('Failed to generate titles', { error });
    res.status(500).json({
      success: false,
      error: 'Failed to generate titles',
    });
  }
});

/**
 * POST /api/ai/generate-description
 * Generate product description
 */
router.post('/generate-description', async (req, res) => {
  const childLogger = logger.child({ traceId: req.traceId, service: 'ai' });
  const startTime = Date.now();
  
  try {
    const { productName, title, category, audience, sellingPoints } = req.body;
    
    if (!productName || !title || !category || !audience) {
      return res.status(400).json({
        success: false,
        error: 'productName, title, category, and audience are required.',
      });
    }
    
    childLogger.info('Generating description', { productName });
    
    const description = await generateDescription(productName, title, category, audience, sellingPoints);
    
    const duration = Date.now() - startTime;
    
    res.json({
      success: true,
      data: description,
      meta: {
        responseTime: `${duration}ms`,
      },
    });
  } catch (error) {
    childLogger.error('Failed to generate description', { error });
    res.status(500).json({
      success: false,
      error: 'Failed to generate description',
    });
  }
});

/**
 * POST /api/ai/generate-tags
 * Generate SEO tags
 */
router.post('/generate-tags', async (req, res) => {
  const childLogger = logger.child({ traceId: req.traceId, service: 'ai' });
  const startTime = Date.now();
  
  try {
    const { productName, title, description, category, count = 10 } = req.body;
    
    if (!productName || !title || !description || !category) {
      return res.status(400).json({
        success: false,
        error: 'productName, title, description, and category are required.',
      });
    }
    
    childLogger.info('Generating tags', { productName });
    
    const tags = await generateTags(productName, title, description, category, { count });
    
    const duration = Date.now() - startTime;
    
    res.json({
      success: true,
      data: tags,
      meta: {
        responseTime: `${duration}ms`,
      },
    });
  } catch (error) {
    childLogger.error('Failed to generate tags', { error });
    res.status(500).json({
      success: false,
      error: 'Failed to generate tags',
    });
  }
});

export default router;
