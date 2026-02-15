import React from 'react';
import './StatCard.css';

interface StatCardProps {
  title: string;
  value: string | number;
  trend?: {
    value: number;
    isPositive: boolean;
  };
  icon?: React.ReactNode;
  color?: string;
}

export const StatCard: React.FC<StatCardProps> = ({
  title,
  value,
  trend,
  icon,
  color = '#3b82f6',
}) => {
  return (
    <div className="stat-card">
      <div className="stat-card-header">
        <div
          className="stat-icon"
          style={{ backgroundColor: color + '15', color }}
        >
          {icon}
        </div>
        {trend && (
          <div
            className={`stat-trend ${trend.isPositive ? 'positive' : 'negative'}`}
          >
            <svg
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              strokeWidth="2"
              style={{ transform: trend.isPositive ? 'rotate(0deg)' : 'rotate(180deg)' }}
            >
              <polyline points="23 6 13.5 15.5 8.5 10.5 1 18" />
              <polyline points="17 6 23 6 23 12" />
            </svg>
            <span>{Math.abs(trend.value)}%</span>
          </div>
        )}
      </div>
      
      <div className="stat-card-body">
        <div className="stat-value">{value}</div>
        <div className="stat-title">{title}</div>
      </div>
    </div>
  );
};

export default StatCard;
