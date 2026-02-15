import OpenAI from 'openai';
import { openai as openaiConfig } from '../../config';
import logger from '../../utils/logger';

// Initialize OpenAI client
const openai = new OpenAI({
  apiKey: openaiConfig.apiKey,
});

export { openai };
export default openai;

/**
 * Make a chat completion request with JSON mode
 */
export async function chatCompletion<T>(
  messages: OpenAI.Chat.ChatCompletionMessageParam[],
  options: {
    model?: string;
    temperature?: number;
    maxTokens?: number;
  } = {}
): Promise<T> {
  const childLogger = logger.child({ service: 'openai' });
  
  try {
    const startTime = Date.now();
    
    const response = await openai.chat.completions.create({
      model: options.model || openaiConfig.model,
      messages,
      temperature: options.temperature ?? 0.7,
      max_tokens: options.maxTokens,
      response_format: { type: 'json_object' },
    });
    
    const duration = Date.now() - startTime;
    const content = response.choices[0]?.message?.content;
    
    if (!content) {
      throw new Error('Empty response from OpenAI');
    }
    
    childLogger.info('OpenAI request completed', {
      duration,
      model: response.model,
      tokens: response.usage?.total_tokens,
    });
    
    return JSON.parse(content) as T;
  } catch (error) {
    childLogger.error('OpenAI request failed', { error });
    throw error;
  }
}

/**
 * Make a streaming chat completion request
 */
export async function* streamCompletion(
  messages: OpenAI.Chat.ChatCompletionMessageParam[],
  options: {
    model?: string;
    temperature?: number;
    maxTokens?: number;
  } = {}
): AsyncGenerator<string, void, unknown> {
  const childLogger = logger.child({ service: 'openai' });
  
  try {
    const stream = await openai.chat.completions.create({
      model: options.model || openaiConfig.model,
      messages,
      temperature: options.temperature ?? 0.7,
      max_tokens: options.maxTokens,
      stream: true,
    });
    
    childLogger.info('OpenAI stream started');
    
    for await (const chunk of stream) {
      const content = chunk.choices[0]?.delta?.content;
      if (content) {
        yield content;
      }
    }
    
    childLogger.info('OpenAI stream completed');
  } catch (error) {
    childLogger.error('OpenAI stream failed', { error });
    throw error;
  }
}
