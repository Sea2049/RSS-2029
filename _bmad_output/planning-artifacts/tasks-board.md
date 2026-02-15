# Development Task Board - Shopify AI 运营助手

## 📊 任务统计

| 状态 | 数量 | 占比 |
|------|------|------|
| Todo | 46 | 100% |
| In Progress | 0 | 0% |
| Done | 0 | 0% |

**总估算**: 8.5 天 | **已完成**: 0 天 | **剩余**: 8.5 天

---

## 🏃 Sprint 1 (Week 1)

### Day 1 - 项目初始化

| Task | 描述 | 负责人 | 状态 | 工时 |
|------|------|--------|------|------|
| 1.1.1 | 初始化 Monorepo 结构 | Tech Lead | ⬜ | 2h |
| 1.1.2 | 配置 Frontend 项目 | Frontend Dev | ⬜ | 2h |
| 1.1.3 | 配置 Backend 项目 | Backend Dev | ⬜ | 2h |
| 1.2.2 | Frontend 配置管理 | Frontend Dev | ⬜ | 1h |

### Day 2 - 配置与认证

| Task | 描述 | 负责人 | 状态 | 工时 |
|------|------|--------|------|------|
| 1.2.1 | Backend 配置管理 | Backend Dev | ⬜ | 1.5h |
| 1.3.1 | 结构化日志 | Backend Dev | ⬜ | 1.5h |
| 2.1.1 | Token 加密存储 | Backend Dev | ⬜ | 2h |
| 2.1.2 | Shopify API Client | Backend Dev | ⬜ | 2h |
| 2.2.1 | GET /api/shopify/products | Backend Dev | ⬜ | 1.5h |

### Day 3 - 数据与 AI 准备

| Task | 描述 | 负责人 | 状态 | 工时 |
|------|------|--------|------|------|
| 2.3.1 | POST /api/shopify/products | Backend Dev | ⬜ | 2h |
| 3.1.1 | CSV/Excel 数据上传 | Backend Dev | ⬜ | 2h |
| 3.1.2 | 市场数据 Schema 设计 | Backend Dev | ⬜ | 1h |
| 3.2.1 | 集成 OpenAI API | Backend Dev | ⬜ | 1.5h |

### Day 4 - AI 选品定价

| Task | 描述 | 负责人 | 状态 | 工时 |
|------|------|--------|------|------|
| 3.2.2 | 选品推荐 Service | Backend Dev | ⬜ | 2.5h |
| 3.2.3 | POST /api/ai/recommendations | Backend Dev | ⬜ | 1.5h |
| 3.3.1 | 智能定价 Service | Backend Dev | ⬜ | 2h |
| 3.3.2 | POST /api/ai/pricing | Backend Dev | ⬜ | 1h |

### Day 5 - AI 内容生成

| Task | 描述 | 负责人 | 状态 | 工时 |
|------|------|--------|------|------|
| 3.4.1 | 定价计算器 (Frontend) | Frontend Dev | ⬜ | 1.5h |
| 4.1.1 | 标题生成 Service | Backend Dev | ⬜ | 1.5h |
| 4.1.2 | POST /api/ai/generate-title | Backend Dev | ⬜ | 1h |
| 4.2.1 | 描述生成 Service | Backend Dev | ⬜ | 1.5h |
| 4.2.2 | POST /api/ai/generate-description | Backend Dev | ⬜ | 1h |
| 4.3.1 | 标签生成 Service & API | Backend Dev | ⬜ | 1.5h |

---

## 🏃 Sprint 2 (Week 2)

### Day 6 - 发布流程

| Task | 描述 | 负责人 | 状态 | 工时 |
|------|------|--------|------|------|
| 5.1.1 | 商品编辑表单组件 | Frontend Dev | ⬜ | 2h |
| 5.2.1 | 发布前验证逻辑 | Frontend Dev | ⬜ | 1h |
| 5.2.2 | 发布流程 UI | Frontend Dev | ⬜ | 2h |

### Day 7 - 历史与推荐

| Task | 描述 | 负责人 | 状态 | 工时 |
|------|------|--------|------|------|
| 5.3.1 | 发布历史存储 (Backend) | Backend Dev | ⬜ | 1.5h |
| 5.3.2 | 发布历史页面 (Frontend) | Frontend Dev | ⬜ | 1.5h |
| 6.1.1 | 商品推荐卡片组件 | Frontend Dev | ⬜ | 2h |
| 6.1.2 | 推荐列表页面 | Frontend Dev | ⬜ | 1.5h |

### Day 8 - 详情与工作流

| Task | 描述 | 负责人 | 状态 | 工时 |
|------|------|--------|------|------|
| 6.2.1 | 商品详情页面 | Frontend Dev | ⬜ | 1.5h |
| 6.3.1 | 步骤进度条组件 | Frontend Dev | ⬜ | 1.5h |
| 6.3.2 | 上架工作流页面 | Frontend Dev | ⬜ | 2h |

### Day 9 - Dashboard

| Task | 描述 | 负责人 | 状态 | 工时 |
|------|------|--------|------|------|
| 6.4.1 | 统计卡片组件 | Frontend Dev | ⬜ | 1h |
| 6.4.2 | Dashboard 首页 | Frontend Dev | ⬜ | 1.5h |
| 7.1.1 | API 性能指标收集 | Backend Dev | ⬜ | 1.5h |

### Day 10 - 监控与测试

| Task | 描述 | 负责人 | 状态 | 工时 |
|------|------|--------|------|------|
| 7.2.1 | 集成 Sentry 错误监控 | Backend Dev | ⬜ | 1h |
| 7.2.2 | AI 服务降级逻辑 | Backend Dev | ⬜ | 1h |
| - | 集成测试 | QA/Dev | ⬜ | - |
| - | Bug 修复 | All | ⬜ | - |

---

## 🔗 关键路径

```
项目初始化 (Day 1-2)
├── Frontend: 1.1.1 → 1.1.2 → 1.2.2
└── Backend: 1.1.1 → 1.1.3 → 1.2.1 → 1.3.1

Shopify 集成 (Day 2-3)
└── 1.2.1 → 2.1.1 → 2.1.2 → 2.2.1 → 2.3.1

AI 能力 (Day 3-5)
├── 选品: 3.1.1 → 3.2.1 → 3.2.2 → 3.2.3
├── 定价: 3.2.1 → 3.3.1 → 3.3.2
└── 内容: 3.2.1 → (4.1.1, 4.2.1, 4.3.1)

发布流程 (Day 6-7)
└── 2.3.1 → 5.3.1 → 5.3.2
    └── 5.1.1 → 5.2.1 → 5.2.2

UI 完善 (Day 7-9)
├── 3.2.3 → 6.1.2 → 6.2.1
└── 6.3.1 → 6.3.2 (依赖 3.4.1, 4.1.2, 4.2.2, 4.3.1, 5.1.1, 5.2.2)

监控 (Day 9-10)
└── 1.3.1 → (7.1.1, 7.2.1)
    └── 3.2.2 → 7.2.2
```

---

## 🚨 阻塞风险

| 风险点 | 影响任务 | 缓解措施 |
|--------|----------|----------|
| OpenAI API 延迟高 | 3.2.2, 3.3.1, 4.x | 实现超时处理和缓存 |
| Shopify API 限流 | 2.2.1, 2.3.1 | 请求队列 + 指数退避 |
| 前端依赖后端 API | 6.x | 使用 Mock 数据并行开发 |

---

## ✅ 验收里程碑

- [ ] **Day 5**: AI 能力可用（选品+定价+内容）
- [ ] **Day 7**: 完整上架流程跑通
- [ ] **Day 10**: MVP 发布

---

*Last Updated: 2026-02-08*
