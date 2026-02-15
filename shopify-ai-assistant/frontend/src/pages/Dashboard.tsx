import React, { useEffect, useState } from 'react';
import { StatCard } from '../components/StatCard/StatCard';
import { api } from '../services/api';
import './Dashboard.css';

// 提取内联样式为常量，避免每次渲染重新创建
const ACTION_ICON_STYLES = {
  blue: { backgroundColor: '#3b82f615', color: '#3b82f6' },
  purple: { backgroundColor: '#8b5cf615', color: '#8b5cf6' },
  green: { backgroundColor: '#22c55e15', color: '#22c55e' },
};

const Dashboard: React.FC = () => {
  const [stats, setStats] = useState({
    total: 0,
    success: 0,
    failed: 0,
    today: 0,
    thisWeek: 0,
  });
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    loadStats();
  }, []);

  const loadStats = async () => {
    try {
      const response = await api.publishHistory.getStats();
      if (response.success) {
        setStats(response.data);
      }
    } catch (error) {
      console.error('Failed to load stats:', error);
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="dashboard">
      <header className="dashboard-header">
        <h1>Dashboard</h1>
        <p className="subtitle">欢迎回来，查看今日运营数据</p>
      </header>

      <div className="stats-grid">
        <StatCard
          title="今日上架"
          value={isLoading ? '-' : stats.today}
          icon={
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" aria-hidden="true">
              <rect x="3" y="3" width="18" height="18" rx="2" ry="2" />
              <line x1="12" y1="8" x2="12" y2="16" />
              <line x1="8" y1="12" x2="16" y2="12" />
            </svg>
          }
          color="#3b82f6"
        />
        
        <StatCard
          title="本周上架"
          value={isLoading ? '-' : stats.thisWeek}
          icon={
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" aria-hidden="true">
              <rect x="3" y="4" width="18" height="18" rx="2" ry="2" />
              <line x1="16" y1="2" x2="16" y2="6" />
              <line x1="8" y1="2" x2="8" y2="6" />
              <line x1="3" y1="10" x2="21" y2="10" />
            </svg>
          }
          color="#8b5cf6"
        />
        
        <StatCard
          title="总上架数"
          value={isLoading ? '-' : stats.total}
          trend={{ value: 12, isPositive: true }}
          icon={
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" aria-hidden="true">
              <path d="M21 16V8a2 2 0 0 0-1-1.73l-7-4a2 2 0 0 0-2 0l-7 4A2 2 0 0 0 3 8v8a2 2 0 0 0 1 1.73l7 4a2 2 0 0 0 2 0l7-4A2 2 0 0 0 21 16z" />
              <polyline points="3.27 6.96 12 12.01 20.73 6.96" />
              <line x1="12" y1="22.08" x2="12" y2="12" />
            </svg>
          }
          color="#22c55e"
        />
        
        <StatCard
          title="成功率"
          value={
            isLoading
              ? '-'
              : stats.total > 0
              ? `${Math.round((stats.success / stats.total) * 100)}%`
              : '100%'
          }
          icon={
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" aria-hidden="true">
              <path d="M12 2v20M2 12h20" />
              <path d="M12 2a10 10 0 0 1 10 10" />
            </svg>
          }
          color="#f59e0b"
        />
      </div>

      <div className="quick-actions">
        <h2>快速操作</h2>
        <div className="action-buttons">
          <a href="/recommendations" className="action-card">
            <div className="action-icon" style={ACTION_ICON_STYLES.blue}>
              <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" aria-hidden="true">
                <circle cx="11" cy="11" r="8" />
                <path d="m21 21-4.35-4.35" />
              </svg>
            </div>
            <span>开始选品</span>
          </a>
          
          <a href="/history" className="action-card">
            <div className="action-icon" style={ACTION_ICON_STYLES.purple}>
              <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" aria-hidden="true">
                <circle cx="12" cy="12" r="10" />
                <polyline points="12 6 12 12 16 14" />
              </svg>
            </div>
            <span>查看历史</span>
          </a>
          
          <a href="/upload" className="action-card">
            <div className="action-icon" style={ACTION_ICON_STYLES.green}>
              <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" aria-hidden="true">
                <path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4" />
                <polyline points="17 8 12 3 7 8" />
                <line x1="12" y1="3" x2="12" y2="15" />
              </svg>
            </div>
            <span>上传数据</span>
          </a>
        </div>
      </div>

      <div className="recent-activity">
        <h2>最近动态</h2>
        <div className="activity-placeholder">
          <p>暂无最近动态</p>
          <p className="hint">开始选品并上架商品，这里将显示您的操作记录</p>
        </div>
      </div>
    </div>
  );
};

export default Dashboard;
