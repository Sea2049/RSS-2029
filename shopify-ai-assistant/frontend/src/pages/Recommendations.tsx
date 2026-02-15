import React, { useState } from 'react';
import { ProductCard } from '../components/ProductCard/ProductCard';
import { api } from '../services/api';
import { useRecommendationStore } from '../store/recommendationStore';
import { useProductStore } from '../store/productStore';
import './Recommendations.css';

const Recommendations: React.FC = () => {
  const [budget, setBudget] = useState<number>(5000);
  const [category, setCategory] = useState<string>('家居');
  
  const { recommendations, isLoading, error, setRecommendations, setLoading, setError, selectRecommendation } = useRecommendationStore();
  const { setCurrentProduct } = useProductStore();

  const handleGetRecommendations = async () => {
    setLoading(true);
    setError(null);
    
    try {
      const response = await api.ai.getRecommendations({
        budget,
        category,
        count: 10,
      });
      
      if (response.success) {
        setRecommendations(response.data.recommendations);
      } else {
        setError('获取推荐失败');
      }
    } catch (err) {
      setError('网络错误，请稍后重试');
    } finally {
      setLoading(false);
    }
  };

  const handleQuickList = (rec: any) => {
    setCurrentProduct({
      name: rec.name,
      title: '',
      description: '',
      price: 0,
      cost: 0,
      tags: [],
      category,
    });
    selectRecommendation(rec);
    // Navigate to listing workflow
    window.location.href = '/listing';
  };

  return (
    <div className="recommendations-page">
      <header className="page-header">
        <h1>AI 选品推荐</h1>
        <p>输入预算和品类，获取AI智能选品建议</p>
      </header>

      <div className="filter-section">
        <div className="filter-row">
          <div className="filter-group">
            <label htmlFor="budget">预算 (元)</label>
            <input
              type="number"
              id="budget"
              value={budget}
              onChange={(e) => setBudget(Number(e.target.value))}
              min={100}
              step={100}
            />
          </div>
          
          <div className="filter-group">
            <label htmlFor="category">品类</label>
            <select
              id="category"
              value={category}
              onChange={(e) => setCategory(e.target.value)}
            >
              <option value="家居">家居</option>
              <option value="电子">电子</option>
              <option value="服装">服装</option>
              <option value="美妆">美妆</option>
              <option value="食品">食品</option>
              <option value="运动">运动</option>
            </select>
          </div>
          
          <button
            className="btn btn-primary btn-large"
            onClick={handleGetRecommendations}
            disabled={isLoading}
          >
            {isLoading ? (
              <>
                <span className="spinner" />
                分析中...
              </>
            ) : (
              '获取推荐'
            )}
          </button>
        </div>
      </div>

      {error && (
        <div className="error-message">
          {error}
        </div>
      )}

      {recommendations.length > 0 && (
        <div className="recommendations-list">
          <div className="results-header">
            <h2>推荐商品 ({recommendations.length})</h2>
            <div className="sort-options">
              <span>排序：</span>
              <button className="sort-btn active">综合得分</button>
              <button className="sort-btn">利润率</button>
              <button className="sort-btn">需求度</button>
            </div>
          </div>
          
          <div className="product-grid">
            {recommendations.map((rec, index) => (
              <ProductCard
                key={index}
                name={rec.name}
                demand={rec.demand}
                competition={rec.competition}
                profitMargin={rec.profitMargin}
                reasoning={rec.reasoning}
                onViewDetails={() => selectRecommendation(rec)}
                onQuickList={() => handleQuickList(rec)}
              />
            ))}
          </div>
        </div>
      )}

      {!isLoading && recommendations.length === 0 && !error && (
        <div className="empty-state">
          <div className="empty-icon">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.5">
              <circle cx="11" cy="11" r="8" />
              <path d="m21 21-4.35-4.35" />
            </svg>
          </div>
          <h3>开始选品</h3>
          <p>设置预算和品类，点击"获取推荐"开始AI选品</p>
        </div>
      )}
    </div>
  );
};

export default Recommendations;
