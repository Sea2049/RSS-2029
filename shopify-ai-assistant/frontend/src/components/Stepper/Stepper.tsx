import React from 'react';
import './Stepper.css';

export interface Step {
  id: string;
  label: string;
  description?: string;
}

interface StepperProps {
  steps: Step[];
  currentStep: number;
  onStepClick?: (stepIndex: number) => void;
}

export const Stepper: React.FC<StepperProps> = ({
  steps,
  currentStep,
  onStepClick,
}) => {
  return (
    <div className="stepper">
      {steps.map((step, index) => {
        const isActive = index === currentStep;
        const isCompleted = index < currentStep;
        const isClickable = onStepClick && (isCompleted || index === currentStep + 1);
        
        return (
          <div
            key={step.id}
            className={`stepper-item ${isActive ? 'active' : ''} ${
              isCompleted ? 'completed' : ''
            } ${isClickable ? 'clickable' : ''}`}
            onClick={() => isClickable && onStepClick(index)}
          >
            <div className="stepper-indicator">
              {isCompleted ? (
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="3">
                  <polyline points="20 6 9 17 4 12" />
                </svg>
              ) : (
                <span>{index + 1}</span>
              )}
            </div>
            <div className="stepper-content">
              <div className="stepper-label">{step.label}</div>
              {step.description && (
                <div className="stepper-description">{step.description}</div>
              )}
            </div>
            {index < steps.length - 1 && (
              <div className={`stepper-line ${isCompleted ? 'completed' : ''}`} />
            )}
          </div>
        );
      })}
    </div>
  );
};

export default Stepper;
