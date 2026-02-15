import { chatCompletion } from './openai';
import logger from '../../utils/logger';
import { GeneratedTitle, GeneratedDescription, GeneratedTags } from '../../types';

interface AITitleResponse {
  titles: Array<{
    title: string;
    keywords: string[];
  }>;
}

interface AIDescriptionResponse {
  description: string;
  sections: {
    opening: string;
    features: string[];
    scenarios: string;
    specs: string;
    callToAction: string;
  };
}

interface AITagsResponse {
  tags: string[];
}

/**
 * Generate product titles
 */
export async function generateTitles(
  productName: string,
  category: string,
  targetAudience: string,
  options: {
    count?: number;
    keywords?: string[];
  } = {}
): Promise<GeneratedTitle[]> {
  const childLogger = logger.child({ service: 'contentGeneration', type: 'titles' });
  const startTime = Date.now();
  
  try {
    const messages = [
      {
        role: 'system' as const,
        content: `You are an expert e-commerce copywriter specializing in product titles.
Create compelling, SEO-friendly titles that drive clicks and conversions.

Requirements:
- Include core keywords for SEO
- Highlight unique selling points
- Length: 50-100 characters
- Use Chinese e-commerce style

Respond in JSON format:
{
  "titles": [
    {
      "title": "Product title here",
      "keywords": ["keyword1", "keyword2"]
    }
  ]
}`,
      },
      {
        role: 'user' as const,
        content: `Generate ${options.count || 3} product titles:

Product: ${productName}
Category: ${category}
Target Audience: ${targetAudience}
${options.keywords ? `Keywords to include: ${options.keywords.join(', ')}` : ''}`,
      },
    ];
    
    const aiResponse = await chatCompletion<AITitleResponse>(messages, {
      temperature: 0.8,
      maxTokens: 800,
    });
    
    const duration = Date.now() - startTime;
    childLogger.info('Titles generated', { count: aiResponse.titles.length, duration });
    
    return aiResponse.titles.map(t => ({
      title: t.title,
      keywords: t.keywords,
    }));
  } catch (error) {
    childLogger.error('Failed to generate titles', { error });
    
    // Return fallback titles
    return [
      { title: `高品质${productName} - ${category}首选`, keywords: [productName, category, '高品质'] },
      { title: `${targetAudience}必备${productName} | 限时优惠`, keywords: [productName, targetAudience, '优惠'] },
      { title: `热销${productName} ${category}推荐`, keywords: [productName, category, '热销'] },
    ];
  }
}

/**
 * Generate product description
 */
export async function generateDescription(
  productName: string,
  title: string,
  category: string,
  audience: string,
  sellingPoints?: string[]
): Promise<GeneratedDescription> {
  const childLogger = logger.child({ service: 'contentGeneration', type: 'description' });
  const startTime = Date.now();
  
  try {
    const messages = [
      {
        role: 'system' as const,
        content: `You are an expert e-commerce copywriter. Create compelling product descriptions.

Structure:
1. Opening hook (1-2 sentences)
2. Product features (3-5 bullet points)
3. Usage scenarios
4. Specifications
5. Call to action

Total: 200-400 Chinese characters
Tone: Professional and engaging

Respond in JSON format:
{
  "description": "Full description text",
  "sections": {
    "opening": "Opening text",
    "features": ["Feature 1", "Feature 2"],
    "scenarios": "Usage scenarios text",
    "specs": "Specifications text",
    "callToAction": "CTA text"
  }
}`,
      },
      {
        role: 'user' as const,
        content: `Generate product description:

Product: ${productName}
Title: ${title}
Category: ${category}
Target User: ${audience}
${sellingPoints ? `Selling Points: ${sellingPoints.join(', ')}` : ''}`,
      },
    ];
    
    const aiResponse = await chatCompletion<AIDescriptionResponse>(messages, {
      temperature: 0.7,
      maxTokens: 1000,
    });
    
    const duration = Date.now() - startTime;
    childLogger.info('Description generated', { duration });
    
    return {
      content: aiResponse.description,
      sections: aiResponse.sections,
    };
  } catch (error) {
    childLogger.error('Failed to generate description', { error });
    
    // Return fallback description
    return {
      content: `这款${productName}是${category}类别的优质选择。专为${audience}设计，带来卓越的使用体验。`,
      sections: {
        opening: `这款${productName}是${category}类别的优质选择。`,
        features: ['优质材质', '精致工艺', '实用设计'],
        scenarios: `适合${audience}日常使用。`,
        specs: '具体规格请咨询客服。',
        callToAction: '立即购买，享受优质体验！',
      },
    };
  }
}

/**
 * Generate SEO tags
 */
export async function generateTags(
  productName: string,
  title: string,
  description: string,
  category: string,
  options: {
    count?: number;
  } = {}
): Promise<GeneratedTags> {
  const childLogger = logger.child({ service: 'contentGeneration', type: 'tags' });
  const startTime = Date.now();
  
  try {
    const messages = [
      {
        role: 'system' as const,
        content: `You are an SEO expert. Generate relevant tags for e-commerce products.

Categories:
- Core keywords: High search volume
- Long-tail keywords: Specific matches
- Category keywords: Product type
- Scenario keywords: Use cases

Respond in JSON format:
{
  "tags": ["tag1", "tag2", "tag3"]
}`,
      },
      {
        role: 'user' as const,
        content: `Generate ${options.count || 10} SEO tags:

Product: ${productName}
Title: ${title}
Description: ${description.substring(0, 200)}...
Category: ${category}`,
      },
    ];
    
    const aiResponse = await chatCompletion<AITagsResponse>(messages, {
      temperature: 0.6,
      maxTokens: 500,
    });
    
    const duration = Date.now() - startTime;
    childLogger.info('Tags generated', { count: aiResponse.tags.length, duration });
    
    const tags = aiResponse.tags.slice(0, options.count || 10);
    
    // Categorize tags
    return {
      tags,
      categories: {
        core: tags.slice(0, 3),
        longTail: tags.slice(3, 6),
        category: [category, productName],
        scenario: tags.slice(6),
      },
    };
  } catch (error) {
    childLogger.error('Failed to generate tags', { error });
    
    // Return fallback tags
    const fallbackTags = [
      productName,
      category,
      '热销',
      '推荐',
      '品质',
      '优惠',
      `${category}推荐`,
      '精选',
      '新品',
      '爆款',
    ];
    
    return {
      tags: fallbackTags,
      categories: {
        core: [productName, category],
        longTail: ['热销推荐', '品质保证'],
        category: [category],
        scenario: ['日常使用', '送礼佳品'],
      },
    };
  }
}
