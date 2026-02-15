import { Router } from 'express';
import logger from '../utils/logger';
import { getPublishHistory, getPublishStats, deletePublishHistory } from '../services/publishHistoryService';

const router = Router();

/**
 * GET /api/publish-history
 * Get publish history with filtering and pagination
 */
router.get('/', async (req, res) => {
  const childLogger = logger.child({ traceId: req.traceId });
  
  try {
    const { status, search, limit = '50', offset = '0' } = req.query;

    const { items, total } = await getPublishHistory({
      status: status as 'success' | 'failed' | undefined,
      search: search as string | undefined,
      limit: parseInt(String(limit), 10),
      offset: parseInt(String(offset), 10),
    });

    childLogger.info('Publish history retrieved', { count: items.length, total });

    res.json({
      success: true,
      data: items,
      meta: {
        total,
        limit: parseInt(String(limit), 10),
        offset: parseInt(String(offset), 10),
        hasMore: parseInt(String(offset), 10) + items.length < total,
      },
    });
  } catch (error) {
    childLogger.error('Failed to retrieve publish history', { error });
    res.status(500).json({
      success: false,
      error: 'Failed to retrieve publish history',
    });
  }
});

/**
 * GET /api/publish-history/stats
 * Get publish statistics
 */
router.get('/stats', async (req, res) => {
  const childLogger = logger.child({ traceId: req.traceId });
  
  try {
    const stats = await getPublishStats();

    childLogger.info('Publish stats retrieved', { stats });

    res.json({
      success: true,
      data: stats,
    });
  } catch (error) {
    childLogger.error('Failed to retrieve publish stats', { error });
    res.status(500).json({
      success: false,
      error: 'Failed to retrieve publish stats',
    });
  }
});

/**
 * DELETE /api/publish-history/:id
 * Delete a publish history entry
 */
router.delete('/:id', async (req, res) => {
  const childLogger = logger.child({ traceId: req.traceId });
  const { id } = req.params;
  
  try {
    const deleted = await deletePublishHistory(id);
    
    if (deleted) {
      childLogger.info('Publish history deleted', { id });
      res.json({
        success: true,
        message: 'Publish history deleted successfully',
      });
    } else {
      res.status(404).json({
        success: false,
        error: 'Publish history not found',
      });
    }
  } catch (error) {
    childLogger.error('Failed to delete publish history', { error, id });
    res.status(500).json({
      success: false,
      error: 'Failed to delete publish history',
    });
  }
});

export default router;
