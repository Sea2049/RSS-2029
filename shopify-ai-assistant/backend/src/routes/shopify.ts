import { Router } from 'express';
import { getGraphQLClient, isShopifyConfigured } from '../services/shopify/client';
import logger from '../utils/logger';
import { createPublishHistory } from '../services/publishHistoryService';
import { shopify } from '../config';

const router = Router();

// Mock products for demo mode
const mockProducts = [
  { id: 'gid://shopify/Product/1', title: '智能LED台灯', description: '护眼学习专用', price: '89.00', inventory: 100 },
  { id: 'gid://shopify/Product/2', title: '无线蓝牙耳机', description: '高品质音效', price: '199.00', inventory: 50 },
  { id: 'gid://shopify/Product/3', title: '手机支架', description: '桌面便携', price: '29.00', inventory: 200 },
];

/**
 * GET /api/shopify/products
 * Get list of products from Shopify
 */
router.get('/products', async (req, res) => {
  const startTime = Date.now();
  const childLogger = logger.child({ traceId: req.traceId });
  
  // Return mock data if Shopify not configured
  if (!isShopifyConfigured()) {
    childLogger.info('Returning mock products (Shopify not configured)');
    return res.json({
      success: true,
      data: mockProducts,
      meta: {
        count: mockProducts.length,
        mock: true,
        message: '使用演示数据 (Shopify 未配置)',
      },
    });
  }
  
  try {
    const client = getGraphQLClient();
    
    const query = `
      query GetProducts($first: Int!) {
        products(first: $first) {
          edges {
            node {
              id
              title
              description
              variants(first: 1) {
                edges {
                  node {
                    id
                    price
                    inventoryQuantity
                  }
                }
              }
            }
          }
        }
      }
    `;
    
    const response = await client.request(query, {
      variables: { first: 50 },
    });
    
    const products = (response.data as any).products.edges.map((edge: any) => ({
      id: edge.node.id,
      title: edge.node.title,
      description: edge.node.description,
      price: edge.node.variants.edges[0]?.node?.price || '0.00',
      inventory: edge.node.variants.edges[0]?.node?.inventoryQuantity || 0,
    }));
    
    const duration = Date.now() - startTime;
    childLogger.info('Products fetched successfully', { count: products.length, duration });
    
    res.json({
      success: true,
      data: products,
      meta: {
        count: products.length,
        responseTime: `${duration}ms`,
      },
    });
  } catch (error) {
    childLogger.error('Failed to fetch products', { error });
    res.status(500).json({
      success: false,
      error: 'Failed to fetch products from Shopify',
      message: error instanceof Error ? error.message : 'Unknown error',
    });
  }
});

/**
 * POST /api/shopify/products
 * Create a new product in Shopify
 */
router.post('/products', async (req, res) => {
  const startTime = Date.now();
  const childLogger = logger.child({ traceId: req.traceId });
  
  try {
    const { title, description, price, tags, images } = req.body;
    
    // Validate required fields
    if (!title || !price) {
      return res.status(400).json({
        success: false,
        error: 'Missing required fields: title and price are required',
      });
    }
    
    // Mock mode if Shopify not configured
    if (!isShopifyConfigured()) {
      childLogger.info('Creating mock product (Shopify not configured)', { title });
      
      const mockProduct = {
        shopifyId: `gid://shopify/Product/${Date.now()}`,
        title,
        description,
        price: price.toString(),
        tags: tags || [],
      };
      
      // Create publish history
      createPublishHistory({
        productName: title,
        shopifyId: mockProduct.shopifyId,
        status: 'success',
        shopifyUrl: `https://example.myshopify.com/products/${Date.now()}`,
      });
      
      return res.status(201).json({
        success: true,
        data: mockProduct,
        meta: {
          mock: true,
          message: '演示模式：商品已保存 (Shopify 未配置)',
          responseTime: `${Date.now() - startTime}ms`,
        },
      });
    }
    
    const client = getGraphQLClient();
    
    const mutation = `
      mutation CreateProduct($input: ProductInput!) {
        productCreate(input: $input) {
          product {
            id
            title
            description
            tags
            variants(first: 1) {
              edges {
                node {
                  id
                  price
                }
              }
            }
          }
          userErrors {
            field
            message
          }
        }
      }
    `;
    
    const variables = {
      input: {
        title,
        descriptionHtml: description,
        tags: tags || [],
        variants: [
          {
            price: price.toString(),
          },
        ],
      },
    };
    
    const response = await client.request(mutation, { variables });
    const result = (response.data as any).productCreate;
    
    // Check for user errors
    if (result.userErrors && result.userErrors.length > 0) {
      childLogger.warn('Product creation validation errors', { errors: result.userErrors });
      return res.status(400).json({
        success: false,
        error: 'Validation failed',
        details: result.userErrors,
      });
    }
    
    const product = result.product;
    const duration = Date.now() - startTime;
    
    // Create publish history record
    const shopifyUrl = `https://${shopify.shopDomain}/products/${product.id.split('/').pop()}`;
    createPublishHistory({
      productName: product.title,
      shopifyId: product.id,
      status: 'success',
      shopifyUrl,
    });
    
    childLogger.info('Product created successfully', { 
      shopifyId: product.id, 
      title: product.title,
      duration,
    });
    
    res.status(201).json({
      success: true,
      data: {
        shopifyId: product.id,
        title: product.title,
        description: product.description,
        price: product.variants.edges[0]?.node?.price,
        tags: product.tags,
        shopifyUrl,
      },
      meta: {
        responseTime: `${duration}ms`,
      },
    });
  } catch (error) {
    // Record failed publish attempt
    const title = req.body?.title || 'Unknown Product';
    createPublishHistory({
      productName: title,
      status: 'failed',
      errorMessage: error instanceof Error ? error.message : 'Unknown error',
    });
    
    childLogger.error('Failed to create product', { error });
    res.status(500).json({
      success: false,
      error: 'Failed to create product in Shopify',
      message: error instanceof Error ? error.message : 'Unknown error',
    });
  }
});

export default router;
