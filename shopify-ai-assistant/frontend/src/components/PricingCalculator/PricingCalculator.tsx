import React, { useEffect } from 'react';
import { usePricingCalculator } from '../../hooks/usePricingCalculator';
import './PricingCalculator.css';

interface PricingCalculatorProps {
  initialCost: number;
  initialPrice: number;
  marketAverage?: number;
  suggestedPrice?: number;
  onPriceChange?: (price: number) => void;
  onRestoreSuggested?: () => void;
}

export const PricingCalculator: React.FC<PricingCalculatorProps> = ({
  initialCost,
  initialPrice,
  marketAverage,
  suggestedPrice,
  onPriceChange,
  onRestoreSuggested,
}) => {
  const {
    cost,
    setCost,
    sellingPrice,
    setSellingPrice,
    calculation,
    getCompetitivenessLabel,
    getCompetitivenessColor,
  } = usePricingCalculator({
    initialCost,
    initialPrice,
    marketAverage,
  });

  // Sync with parent when price changes
  useEffect(() => {
    onPriceChange?.(sellingPrice);
  }, [sellingPrice, onPriceChange]);

  return (
    <div className="pricing-calculator">
      <div className="pricing-inputs">
        <div className="input-group">
          <label htmlFor="cost">成本 (元)</label>
          <input
            type="number"
            id="cost"
            value={cost}
            onChange={(e) => setCost(Number(e.target.value))}
            min={0}
            step={0.01}
          />
        </div>
        
        <div className="input-group">
          <label htmlFor="sellingPrice">售价 (元)</label>
          <input
            type="number"
            id="sellingPrice"
            value={sellingPrice}
            onChange={(e) => setSellingPrice(Number(e.target.value))}
            min={0}
            step={0.01}
          />
        </div>
        
        {suggestedPrice && (
          <button
            className="btn-restore"
            onClick={() => {
              setSellingPrice(suggestedPrice);
              onRestoreSuggested?.();
            }}
          >
            恢复AI建议价 ({suggestedPrice}元)
          </button>
        )}
      </div>

      {calculation && (
        <div className="pricing-results">
          <div className="result-grid">
            <div className="result-item">
              <span className="result-label">毛利润</span>
              <span className="result-value profit">
                ¥{calculation.profit.toFixed(2)}
              </span>
            </div>
            
            <div className="result-item">
              <span className="result-label">毛利率</span>
              <span className="result-value margin">
                {calculation.profitMargin}%
              </span>
            </div>
            
            {marketAverage && (
              <>
                <div className="result-item">
                  <span className="result-label">相对市场均价</span>
                  <span
                    className="result-value"
                    style={{
                      color: calculation.priceVsMarket > 0 ? '#ef4444' : '#22c55e',
                    }}
                  >
                    {calculation.priceVsMarket > 0 ? '+' : ''}
                    {calculation.priceVsMarket}%
                  </span>
                </div>
                
                <div className="result-item">
                  <span className="result-label">竞争力</span>
                  <span
                    className="result-value"
                    style={{ color: getCompetitivenessColor(calculation.competitiveness) }}
                  >
                    {getCompetitivenessLabel(calculation.competitiveness)}
                  </span>
                </div>
              </>
            )}
          </div>
        </div>
      )}
    </div>
  );
};

export default PricingCalculator;
