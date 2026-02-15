# Shopify AI 运营助手 - 测试计划

## 🎯 目标
建立完整的测试体系，确保代码质量和系统稳定性。

---

## 测试金字塔

```
    /\
   /  \     E2E 测试 (Playwright) - 用户场景
  /____\
 /      \   集成测试 (API) - 接口契约
/________\
/          \ 单元测试 (Jest/Vitest) - 函数/组件
------------
```

---

## 实施步骤

### Step 1: 后端单元测试 ⏳
**框架**: Jest + Supertest

**覆盖模块**:
- [ ] 加密工具 (encryption.ts)
- [ ] 日志工具 (logger.ts)
- [ ] 配置验证 (config/index.ts)
- [ ] AI 服务 (pricing.ts, productSelection.ts)
- [ ] 数据库服务 (marketDataService.ts, publishHistoryService.ts)

**预计**: 2-3小时

---

### Step 2: API 集成测试 ⏳
**框架**: Jest + Supertest

**覆盖接口**:
- [ ] `/api/health` - 健康检查
- [ ] `/api/ai/*` - AI 服务接口
- [ ] `/api/shopify/*` - Shopify 接口
- [ ] `/api/market-data/*` - 市场数据接口
- [ ] `/api/publish-history/*` - 发布历史接口

**预计**: 2小时

---

### Step 3: 前端组件测试 ⏳
**框架**: Vitest + React Testing Library

**覆盖组件**:
- [ ] Stepper - 步骤进度条
- [ ] ProductCard - 商品卡片
- [ ] StatCard - 统计卡片
- [ ] PricingCalculator - 定价计算器
- [ ] 页面组件 (Dashboard, Recommendations)

**预计**: 2-3小时

---

### Step 4: E2E 测试 ⏳
**框架**: Playwright

**覆盖场景**:
- [ ] 完整上架流程
- [ ] AI 选品流程
- [ ] 发布历史查看
- [ ] 错误处理

**预计**: 2小时

---

### Step 5: 测试覆盖率 ⏳
**目标**:
- 单元测试: > 80%
- 集成测试: > 60%
- E2E 测试: 核心流程 100%

---

## 🚀 开始实施

从 **Step 1: 后端单元测试** 开始...
