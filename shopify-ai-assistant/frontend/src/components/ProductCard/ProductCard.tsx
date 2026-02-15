import React from 'react';
import './ProductCard.css';

interface ProductCardProps {
  name: string;
  demand: 'high' | 'medium' | 'low';
  competition: 'high' | 'medium' | 'low';
  profitMargin: number;
  reasoning: string;
  onViewDetails?: () => void;
  onQuickList?: () => void;
}

const getDemandLabel = (demand: string) => {
  switch (demand) {
    case 'high':
      return { label: '高需求', color: '#22c55e' };
    case 'medium':
      return { label: '中需求', color: '#f59e0b' };
    case 'low':
      return { label: '低需求', color: '#6b7280' };
    default:
      return { label: '未知', color: '#9ca3af' };
  }
};

const getCompetitionLabel = (competition: string) => {
  switch (competition) {
    case 'high':
      return { label: '竞争激烈', color: '#ef4444' };
    case 'medium':
      return { label: '竞争中等', color: '#f59e0b' };
    case 'low':
      return { label: '竞争较小', color: '#22c55e' };
    default:
      return { label: '未知', color: '#9ca3af' };
  }
};

export const ProductCard: React.FC<ProductCardProps> = ({
  name,
  demand,
  competition,
  profitMargin,
  reasoning,
  onViewDetails,
  onQuickList,
}) => {
  const demandInfo = getDemandLabel(demand);
  const competitionInfo = getCompetitionLabel(competition);
  
  return (
    <div className="product-card">
      <div className="product-card-header">
        <h3 className="product-name">{name}</h3>
        <div className="product-badges">
          <span
            className="badge"
            style={{ backgroundColor: demandInfo.color + '20', color: demandInfo.color }}
          >
            {demandInfo.label}
          </span>
          <span
            className="badge"
            style={{ backgroundColor: competitionInfo.color + '20', color: competitionInfo.color }}
          >
            {competitionInfo.label}
          </span>
        </div>
      </div>
      
      <div className="product-card-body">
        <div className="profit-section">
          <span className="profit-label">预估利润率</span>
          <span className="profit-value" style={{ color: profitMargin >= 50 ? '#22c55e' : '#f59e0b' }}>
            {profitMargin}%
          </span>
        </div>
        
        <p className="reasoning">{reasoning}</p>
      </div>
      
      <div className="product-card-footer">
        <button className="btn btn-secondary" onClick={onViewDetails}>
          查看详情
        </button>
        <button className="btn btn-primary" onClick={onQuickList}>
          快速上架
        </button>
      </div>
    </div>
  );
};

export default ProductCard;
