import { Router } from 'express';
import multer from 'multer';
import xlsx from 'xlsx';
import logger from '../utils/logger';
import { createMarketDataBatch, getMarketData, deleteMarketData } from '../services/marketDataService';

const router = Router();

// Configure multer for file uploads
const upload = multer({
  storage: multer.memoryStorage(),
  limits: {
    fileSize: 10 * 1024 * 1024, // 10MB limit
  },
  fileFilter: (req, file, cb) => {
    const allowedMimes = [
      'text/csv',
      'application/vnd.ms-excel',
      'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
    ];
    
    if (allowedMimes.includes(file.mimetype)) {
      cb(null, true);
    } else {
      cb(new Error('Invalid file type. Only CSV and Excel files are allowed.'));
    }
  },
});

/**
 * Parse CSV/Excel buffer to JSON
 */
function parseFileBuffer(buffer: Buffer, mimetype: string): any[] {
  let workbook: xlsx.WorkBook;
  
  if (mimetype === 'text/csv') {
    workbook = xlsx.read(buffer.toString(), { type: 'string' });
  } else {
    workbook = xlsx.read(buffer, { type: 'buffer' });
  }
  
  const sheetName = workbook.SheetNames[0];
  const worksheet = workbook.Sheets[sheetName];
  
  return xlsx.utils.sheet_to_json(worksheet);
}

/**
 * Validate and transform raw data
 */
function transformToMarketData(rawData: any[], source: string) {
  return rawData
    .filter(row => row.name || row.商品名称)
    .map(row => ({
      name: String(row.name || row.商品名称 || row.product || '').trim(),
      category: String(row.category || row.品类 || row.分类 || '未分类').trim(),
      priceMin: parseFloat(row.priceMin || row.price_min || row.最低价 || row['价格下限'] || 0),
      priceMax: parseFloat(row.priceMax || row.price_max || row.最高价 || row['价格上限'] || 0),
      salesEstimate: parseInt(row.salesEstimate || row.sales || row.销量 || row['销量预估'] || 0, 10),
      trend: validateTrend(row.trend || row.趋势 || row['趋势方向'] || 'stable'),
      source,
    }))
    .filter(item => item.name && item.priceMax > 0);
}

function validateTrend(trend: string): 'up' | 'down' | 'stable' {
  const normalized = String(trend).toLowerCase().trim();
  if (['up', '上升', '上涨', '增长', 'increasing'].includes(normalized)) return 'up';
  if (['down', '下降', '下跌', '下滑', 'decreasing'].includes(normalized)) return 'down';
  return 'stable';
}

/**
 * POST /api/market-data/upload
 * Upload market data from CSV/Excel file
 */
router.post('/upload', upload.single('file'), async (req, res) => {
  const childLogger = logger.child({ traceId: req.traceId });
  
  try {
    if (!req.file) {
      return res.status(400).json({
        success: false,
        error: 'No file uploaded',
      });
    }
    
    childLogger.info('Processing market data upload', {
      filename: req.file.originalname,
      size: req.file.size,
    });
    
    // Parse file
    const rawData = parseFileBuffer(req.file.buffer, req.file.mimetype);
    
    if (!Array.isArray(rawData) || rawData.length === 0) {
      return res.status(400).json({
        success: false,
        error: 'No valid data found in file',
      });
    }
    
    // Transform data
    const transformedData = transformToMarketData(rawData, req.file.originalname);
    
    if (transformedData.length === 0) {
      return res.status(400).json({
        success: false,
        error: 'No valid market data could be extracted',
      });
    }
    
    // Save to database
    const count = await createMarketDataBatch(transformedData);
    
    childLogger.info('Market data uploaded successfully', { count });
    
    res.json({
      success: true,
      data: {
        uploaded: count,
        sample: transformedData.slice(0, 3).map(d => ({
          name: d.name,
          category: d.category,
          priceRange: `${d.priceMin}-${d.priceMax}`,
        })),
      },
      meta: {
        totalRecords: count,
      },
    });
  } catch (error) {
    childLogger.error('Failed to process market data upload', { error });
    res.status(500).json({
      success: false,
      error: 'Failed to process file',
      message: error instanceof Error ? error.message : 'Unknown error',
    });
  }
});

/**
 * GET /api/market-data
 * Get all market data
 */
router.get('/', async (req, res) => {
  const childLogger = logger.child({ traceId: req.traceId });
  const { category, trend, limit = '50', offset = '0' } = req.query;
  
  try {
    const { data, total } = await getMarketData({
      category: category as string,
      trend: trend as string,
      limit: parseInt(String(limit), 10),
      offset: parseInt(String(offset), 10),
    });
    
    childLogger.info('Market data retrieved', { count: data.length, total });
    
    res.json({
      success: true,
      data,
      meta: {
        total,
        limit: parseInt(String(limit), 10),
        offset: parseInt(String(offset), 10),
      },
    });
  } catch (error) {
    childLogger.error('Failed to retrieve market data', { error });
    res.status(500).json({
      success: false,
      error: 'Failed to retrieve market data',
    });
  }
});

/**
 * DELETE /api/market-data/:id
 * Delete specific market data entry
 */
router.delete('/:id', async (req, res) => {
  const { id } = req.params;
  const childLogger = logger.child({ traceId: req.traceId });
  
  try {
    const deleted = await deleteMarketData(id);
    
    if (deleted) {
      childLogger.info('Market data deleted', { id });
      res.json({ success: true, message: 'Data deleted successfully' });
    } else {
      res.status(404).json({ success: false, error: 'Data not found' });
    }
  } catch (error) {
    childLogger.error('Failed to delete market data', { error });
    res.status(500).json({ success: false, error: 'Failed to delete data' });
  }
});

export default router;
