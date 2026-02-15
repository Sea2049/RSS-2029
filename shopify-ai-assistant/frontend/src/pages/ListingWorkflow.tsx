import React, { useState, useEffect } from 'react';
import { Stepper } from '../components/Stepper/Stepper';
import { PricingCalculator } from '../components/PricingCalculator/PricingCalculator';
import { api } from '../services/api';
import { useProductStore } from '../store/productStore';
import './ListingWorkflow.css';

const steps = [
  { id: 'selection', label: '选品确认', description: '确认商品信息' },
  { id: 'pricing', label: '定价确认', description: 'AI定价建议' },
  { id: 'content', label: '内容生成', description: 'AI生成标题/描述' },
  { id: 'edit', label: '内容编辑', description: '调整商品信息' },
  { id: 'preview', label: '预览确认', description: '检查最终效果' },
  { id: 'publish', label: '发布上架', description: '发布到Shopify' },
];

const ListingWorkflow: React.FC = () => {
  const [currentStep, setCurrentStep] = useState(0);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState<string | null>(null);
  
  const { 
    currentProduct, 
    updateCurrentProduct,
    setCurrentProduct,
  } = useProductStore();

  // Load product from store or create empty
  useEffect(() => {
    if (!currentProduct) {
      setCurrentProduct({
        name: '',
        title: '',
        description: '',
        price: 0,
        cost: 0,
        tags: [],
        category: '',
      });
    }
  }, [currentProduct, setCurrentProduct]);

  // AI Content Generation
  const generateContent = async () => {
    if (!currentProduct?.name) return;
    
    setIsLoading(true);
    setError(null);
    
    try {
      // Generate titles
      const titleResponse = await api.ai.generateTitle({
        productName: currentProduct.name,
        category: currentProduct.category || '通用',
        targetAudience: 'general',
        count: 3,
      });
      
      if (titleResponse.success && titleResponse.data.titles.length > 0) {
        updateCurrentProduct({
          aiTitles: titleResponse.data.titles,
          title: titleResponse.data.titles[0].title,
        });
      }
      
      // Generate description
      const descResponse = await api.ai.generateDescription({
        productName: currentProduct.name,
        title: currentProduct.title || currentProduct.name,
        category: currentProduct.category || '通用',
        audience: 'general',
      });
      
      if (descResponse.success) {
        updateCurrentProduct({
          aiDescription: descResponse.data,
          description: descResponse.data.content,
        });
      }
      
      // Generate tags
      const tagsResponse = await api.ai.generateTags({
        productName: currentProduct.name,
        title: currentProduct.title || currentProduct.name,
        description: descResponse.data?.content || '',
        category: currentProduct.category || '通用',
      });
      
      if (tagsResponse.success) {
        updateCurrentProduct({
          aiTags: tagsResponse.data.tags,
          tags: tagsResponse.data.tags.slice(0, 5),
        });
      }
      
      setSuccess('AI内容生成完成！');
      setTimeout(() => setSuccess(null), 3000);
    } catch (err) {
      setError('AI内容生成失败，请重试');
    } finally {
      setIsLoading(false);
    }
  };

  // AI Pricing
  const getPricingSuggestion = async () => {
    if (!currentProduct?.cost || currentProduct.cost <= 0) return;
    
    setIsLoading(true);
    setError(null);
    
    try {
      const response = await api.ai.getPricing({
        cost: currentProduct.cost,
        category: currentProduct.category || '通用',
      });
      
      if (response.success) {
        updateCurrentProduct({
          suggestedPrice: response.data.suggestedPrice,
          marketAverage: response.data.marketAverage,
          profitMargin: response.data.profitMargin,
          pricingStrategy: response.data.strategy,
          price: response.data.suggestedPrice,
        });
      }
    } catch (err) {
      setError('定价建议获取失败');
    } finally {
      setIsLoading(false);
    }
  };

  // Publish to Shopify
  const publishToShopify = async () => {
    if (!currentProduct?.title || !currentProduct?.price) {
      setError('请填写完整的商品信息');
      return;
    }
    
    setIsLoading(true);
    setError(null);
    
    try {
      const response = await api.shopify.createProduct({
        title: currentProduct.title,
        description: currentProduct.description,
        price: currentProduct.price,
        tags: currentProduct.tags,
      });
      
      if (response.success) {
        setSuccess('商品发布成功！');
        // Reset after successful publish
        setTimeout(() => {
          setCurrentProduct(null);
          setCurrentStep(0);
        }, 2000);
      } else {
        setError('发布失败');
      }
    } catch (err) {
      setError('发布失败，请检查网络连接');
    } finally {
      setIsLoading(false);
    }
  };

  // Render step content
  const renderStepContent = () => {
    if (!currentProduct) return null;

    switch (currentStep) {
      case 0: // Selection
        return (
          <div className="step-content">
            <h3>确认商品信息</h3>
            <div className="form-group">
              <label>商品名称</label>
              <input
                type="text"
                value={currentProduct.name}
                onChange={(e) => updateCurrentProduct({ name: e.target.value })}
                placeholder="输入商品名称"
              />
            </div>
            <div className="form-group">
              <label>商品品类</label>
              <select
                value={currentProduct.category}
                onChange={(e) => updateCurrentProduct({ category: e.target.value })}
              >
                <option value="">选择品类</option>
                <option value="家居">家居</option>
                <option value="电子">电子</option>
                <option value="服装">服装</option>
                <option value="美妆">美妆</option>
                <option value="食品">食品</option>
                <option value="运动">运动</option>
              </select>
            </div>
          </div>
        );

      case 1: // Pricing
        return (
          <div className="step-content">
            <h3>定价确认</h3>
            <div className="form-group">
              <label>商品成本 (元)</label>
              <input
                type="number"
                value={currentProduct.cost || ''}
                onChange={(e) => updateCurrentProduct({ cost: Number(e.target.value) })}
                placeholder="输入成本"
              />
            </div>
            <button
              className="btn btn-secondary"
              onClick={getPricingSuggestion}
              disabled={isLoading || !currentProduct.cost}
            >
              {isLoading ? '获取中...' : '获取AI定价建议'}
            </button>
            
            {currentProduct.suggestedPrice && (
              <div className="suggestion-box">
                <p><strong>AI建议售价:</strong> ¥{currentProduct.suggestedPrice}</p>
                <p><strong>市场均价:</strong> ¥{currentProduct.marketAverage}</p>
                <p><strong>预期利润率:</strong> {currentProduct.profitMargin}%</p>
                <p className="strategy">{currentProduct.pricingStrategy}</p>
              </div>
            )}
            
            <PricingCalculator
              initialCost={currentProduct.cost || 0}
              initialPrice={currentProduct.price || 0}
              marketAverage={currentProduct.marketAverage}
              suggestedPrice={currentProduct.suggestedPrice}
              onPriceChange={(price) => updateCurrentProduct({ price })}
            />
          </div>
        );

      case 2: // Content Generation
        return (
          <div className="step-content">
            <h3>AI 内容生成</h3>
            <button
              className="btn btn-primary"
              onClick={generateContent}
              disabled={isLoading || !currentProduct.name}
            >
              {isLoading ? '生成中...' : '生成标题/描述/标签'}
            </button>
            
            {currentProduct.aiTitles && (
              <div className="generated-content">
                <div className="content-section">
                  <h4>生成的标题</h4>
                  {currentProduct.aiTitles.map((t, i) => (
                    <div key={i} className="title-option">
                      <input
                        type="radio"
                        name="title"
                        checked={currentProduct.title === t.title}
                        onChange={() => updateCurrentProduct({ title: t.title })}
                      />
                      <span>{t.title}</span>
                    </div>
                  ))}
                </div>
                
                {currentProduct.aiDescription && (
                  <div className="content-section">
                    <h4>生成的描述</h4>
                    <p className="description-preview">
                      {currentProduct.aiDescription.content.substring(0, 200)}...
                    </p>
                  </div>
                )}
                
                {currentProduct.aiTags && (
                  <div className="content-section">
                    <h4>生成的标签</h4>
                    <div className="tags-preview">
                      {currentProduct.aiTags.slice(0, 5).map((tag, i) => (
                        <span key={i} className="tag">{tag}</span>
                      ))}
                    </div>
                  </div>
                )}
              </div>
            )}
          </div>
        );

      case 3: // Edit
        return (
          <div className="step-content">
            <h3>编辑商品信息</h3>
            <div className="form-group">
              <label>商品标题</label>
              <input
                type="text"
                value={currentProduct.title}
                onChange={(e) => updateCurrentProduct({ title: e.target.value })}
                placeholder="商品标题"
              />
              <span className="char-count">{currentProduct.title.length} 字符</span>
            </div>
            
            <div className="form-group">
              <label>商品描述</label>
              <textarea
                value={currentProduct.description}
                onChange={(e) => updateCurrentProduct({ description: e.target.value })}
                placeholder="商品描述"
                rows={6}
              />
              <span className="char-count">{currentProduct.description.length} 字符</span>
            </div>
            
            <div className="form-group">
              <label>商品标签 (用逗号分隔)</label>
              <input
                type="text"
                value={currentProduct.tags.join(', ')}
                onChange={(e) => updateCurrentProduct({ 
                  tags: e.target.value.split(',').map(t => t.trim()).filter(Boolean)
                })}
                placeholder="标签1, 标签2, 标签3"
              />
            </div>
            
            <div className="form-group">
              <label>售价 (元)</label>
              <input
                type="number"
                value={currentProduct.price || ''}
                onChange={(e) => updateCurrentProduct({ price: Number(e.target.value) })}
                placeholder="售价"
              />
            </div>
          </div>
        );

      case 4: // Preview
        return (
          <div className="step-content">
            <h3>预览确认</h3>
            <div className="preview-card">
              <h4>{currentProduct.title || '未填写标题'}</h4>
              <p className="price">¥{currentProduct.price || 0}</p>
              <p className="description">{currentProduct.description || '未填写描述'}</p>
              <div className="tags">
                {currentProduct.tags.map((tag, i) => (
                  <span key={i} className="tag">{tag}</span>
                ))}
              </div>
            </div>
          </div>
        );

      case 5: // Publish
        return (
          <div className="step-content">
            <h3>发布到 Shopify</h3>
            <p>确认发布此商品到您的 Shopify 店铺？</p>
            
            <div className="publish-summary">
              <p><strong>商品:</strong> {currentProduct.title}</p>
              <p><strong>售价:</strong> ¥{currentProduct.price}</p>
              <p><strong>标签:</strong> {currentProduct.tags.join(', ') || '无'}</p>
            </div>
            
            <button
              className="btn btn-primary btn-large"
              onClick={publishToShopify}
              disabled={isLoading}
            >
              {isLoading ? '发布中...' : '确认发布'}
            </button>
          </div>
        );

      default:
        return null;
    }
  };

  return (
    <div className="listing-workflow">
      <header className="workflow-header">
        <h1>商品上架工作流</h1>
      </header>

      <Stepper
        steps={steps}
        currentStep={currentStep}
        onStepClick={(step) => {
          // Allow going back to previous steps
          if (step < currentStep) {
            setCurrentStep(step);
          }
        }}
      />

      {error && (
        <div className="alert alert-error">
          {error}
        </div>
      )}

      {success && (
        <div className="alert alert-success">
          {success}
        </div>
      )}

      <div className="workflow-content">
        {renderStepContent()}
      </div>

      <div className="workflow-actions">
        {currentStep > 0 && (
          <button
            className="btn btn-secondary"
            onClick={() => setCurrentStep(currentStep - 1)}
          >
            上一步
          </button>
        )}
        
        {currentStep < steps.length - 1 && (
          <button
            className="btn btn-primary"
            onClick={() => setCurrentStep(currentStep + 1)}
          >
            下一步
          </button>
        )}
      </div>
    </div>
  );
};

export default ListingWorkflow;
