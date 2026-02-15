# Shopify AI 运营助手

AI-powered product selection, pricing, and listing automation for Shopify stores.

## 🎯 Project Goal

Prove "1 person can do the work of 3" through AI-powered:
- **Product Selection**: AI-driven market analysis and recommendations
- **Smart Pricing**: AI-suggested pricing with real-time profit calculation
- **Content Generation**: Automated title, description, and SEO tag generation
- **One-click Publishing**: Seamless Shopify integration

## 📁 Project Structure

```
shopify-ai-assistant/
├── frontend/          # React + TypeScript + Vite
├── backend/           # Node.js + Express + TypeScript
├── shared/            # Shared types and utilities
├── docs/              # Documentation
├── tests/             # Test files
└── package.json       # Root workspace configuration
```

## 🚀 Quick Start

### Prerequisites

- Node.js >= 18.0.0
- npm >= 9.0.0
- Shopify Partner Account (for API access)
- OpenAI API Key

### Installation

```bash
# Install dependencies for all workspaces
npm install

# Set up environment variables
cp backend/.env.example backend/.env
# Edit backend/.env with your credentials

# Start development servers
npm run dev
```

This will start:
- Frontend: http://localhost:5173
- Backend: http://localhost:3001

### Environment Variables

Create `backend/.env`:

```env
# Server
PORT=3001
NODE_ENV=development

# Shopify
SHOPIFY_SHOP_DOMAIN=your-shop.myshopify.com
SHOPIFY_ACCESS_TOKEN=your-access-token

# OpenAI
OPENAI_API_KEY=your-openai-api-key

# Security
ENCRYPTION_KEY=your-32-character-encryption-key

# Optional: Database (default: in-memory)
# DATABASE_URL=sqlite:./data/app.db
```

## 📦 Workspaces

### Frontend

```bash
cd frontend
npm run dev      # Start dev server
npm run build    # Build for production
npm run lint     # Run ESLint
npm run typecheck # Run TypeScript check
```

### Backend

```bash
cd backend
npm run dev      # Start dev server with hot reload
npm run build    # Build for production
npm run test     # Run tests
```

## 🛠️ Development Workflow

### Week 1: Core Capabilities
- Day 1-2: Project setup + Shopify integration
- Day 3-4: AI product selection & pricing
- Day 5: AI content generation

### Week 2: User Experience
- Day 6-7: Publishing flow
- Day 8-9: Dashboard UI
- Day 10: Monitoring + Integration testing

## 📚 Documentation

- [Product Requirements](./docs/prd.md)
- [API Documentation](./docs/api.md)
- [Architecture](./docs/architecture.md)

## 🔒 Security

- API tokens encrypted with AES-256
- HTTPS-only communication
- Sensitive data never logged
- Environment-based configuration

## 📝 License

MIT
