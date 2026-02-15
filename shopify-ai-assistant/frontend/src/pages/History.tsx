import React, { useEffect, useState } from 'react';
import { api } from '../services/api';
import './History.css';

interface PublishRecord {
  id: string;
  productName: string;
  shopifyId?: string;
  status: 'success' | 'failed';
  publishedAt: string;
  errorMessage?: string;
  shopifyUrl?: string;
}

const History: React.FC = () => {
  const [records, setRecords] = useState<PublishRecord[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [filter, setFilter] = useState<'all' | 'success' | 'failed'>('all');
  const [search, setSearch] = useState('');
  const [meta, setMeta] = useState({ total: 0, limit: 50, offset: 0 });

  const loadHistory = async () => {
    setIsLoading(true);
    try {
      const params: any = { limit: 50 };
      if (filter !== 'all') params.status = filter;
      if (search) params.search = search;

      const response = await api.publishHistory.getAll(params);
      if (response.success) {
        setRecords(response.data);
        setMeta(response.meta);
      }
    } catch (error) {
      console.error('Failed to load history:', error);
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    loadHistory();
  }, [filter, search]);

  const formatDate = (dateString: string) => {
    const date = new Date(dateString);
    return date.toLocaleString('zh-CN', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit',
    });
  };

  return (
    <div className="history-page">
      <header className="page-header">
        <h1>发布历史</h1>
        <p>查看所有商品发布记录</p>
      </header>

      <div className="filter-bar">
        <div className="filter-tabs">
          <button
            className={`filter-tab ${filter === 'all' ? 'active' : ''}`}
            onClick={() => setFilter('all')}
          >
            全部
          </button>
          <button
            className={`filter-tab ${filter === 'success' ? 'active' : ''}`}
            onClick={() => setFilter('success')}
          >
            成功
          </button>
          <button
            className={`filter-tab ${filter === 'failed' ? 'active' : ''}`}
            onClick={() => setFilter('failed')}
          >
            失败
          </button>
        </div>

        <div className="search-box">
          <input
            type="text"
            placeholder="搜索商品名称..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
        </div>
      </div>

      <div className="history-stats">
        <span>总计: {meta.total} 条记录</span>
      </div>

      {isLoading ? (
        <div className="loading-state">加载中...</div>
      ) : records.length === 0 ? (
        <div className="empty-state">
          <p>暂无发布记录</p>
          <p className="hint">开始上架商品，这里将显示您的发布历史</p>
        </div>
      ) : (
        <div className="history-list">
          {records.map((record) => (
            <div
              key={record.id}
              className={`history-item ${record.status}`}
            >
              <div className="history-main">
                <div className="history-info">
                  <h4>{record.productName}</h4>
                  <span className="history-time">
                    {formatDate(record.publishedAt)}
                  </span>
                </div>
                
                <div className="history-status">
                  {record.status === 'success' ? (
                    <span className="badge badge-success">成功</span>
                  ) : (
                    <span className="badge badge-error">失败</span>
                  )}
                </div>
              </div>

              {record.status === 'failed' && record.errorMessage && (
                <div className="history-error">
                  错误: {record.errorMessage}
                </div>
              )}

              {record.status === 'success' && record.shopifyUrl && (
                <div className="history-actions">
                  <a
                    href={record.shopifyUrl}
                    target="_blank"
                    rel="noopener noreferrer"
                    className="link"
                  >
                    查看商品 →
                  </a>
                </div>
              )}
            </div>
          ))}
        </div>
      )}
    </div>
  );
};

export default History;
