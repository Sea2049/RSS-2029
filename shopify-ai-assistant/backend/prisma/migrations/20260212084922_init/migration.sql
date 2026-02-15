-- CreateTable
CREATE TABLE "MarketData" (
    "id" TEXT NOT NULL PRIMARY KEY,
    "name" TEXT NOT NULL,
    "category" TEXT NOT NULL,
    "priceMin" REAL NOT NULL,
    "priceMax" REAL NOT NULL,
    "salesEstimate" INTEGER NOT NULL,
    "trend" TEXT NOT NULL,
    "source" TEXT NOT NULL,
    "createdAt" DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "updatedAt" DATETIME NOT NULL
);

-- CreateTable
CREATE TABLE "Product" (
    "id" TEXT NOT NULL PRIMARY KEY,
    "name" TEXT NOT NULL,
    "title" TEXT,
    "description" TEXT,
    "price" REAL,
    "cost" REAL,
    "category" TEXT NOT NULL,
    "tags" TEXT,
    "aiTitles" TEXT,
    "aiDescription" TEXT,
    "aiTags" TEXT,
    "suggestedPrice" REAL,
    "marketAverage" REAL,
    "profitMargin" REAL,
    "pricingStrategy" TEXT,
    "status" TEXT NOT NULL DEFAULT 'draft',
    "createdAt" DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "updatedAt" DATETIME NOT NULL
);

-- CreateTable
CREATE TABLE "PublishHistory" (
    "id" TEXT NOT NULL PRIMARY KEY,
    "productId" TEXT NOT NULL,
    "productName" TEXT NOT NULL,
    "shopifyId" TEXT,
    "status" TEXT NOT NULL,
    "errorMessage" TEXT,
    "shopifyUrl" TEXT,
    "publishedAt" DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT "PublishHistory_productId_fkey" FOREIGN KEY ("productId") REFERENCES "Product" ("id") ON DELETE RESTRICT ON UPDATE CASCADE
);

-- CreateTable
CREATE TABLE "AIRequestLog" (
    "id" TEXT NOT NULL PRIMARY KEY,
    "type" TEXT NOT NULL,
    "request" TEXT NOT NULL,
    "response" TEXT,
    "success" BOOLEAN NOT NULL,
    "error" TEXT,
    "duration" INTEGER NOT NULL,
    "createdAt" DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- CreateIndex
CREATE INDEX "MarketData_category_idx" ON "MarketData"("category");

-- CreateIndex
CREATE INDEX "MarketData_createdAt_idx" ON "MarketData"("createdAt");

-- CreateIndex
CREATE INDEX "Product_category_idx" ON "Product"("category");

-- CreateIndex
CREATE INDEX "Product_status_idx" ON "Product"("status");

-- CreateIndex
CREATE UNIQUE INDEX "PublishHistory_productId_key" ON "PublishHistory"("productId");

-- CreateIndex
CREATE INDEX "PublishHistory_status_idx" ON "PublishHistory"("status");

-- CreateIndex
CREATE INDEX "PublishHistory_publishedAt_idx" ON "PublishHistory"("publishedAt");

-- CreateIndex
CREATE INDEX "AIRequestLog_type_idx" ON "AIRequestLog"("type");

-- CreateIndex
CREATE INDEX "AIRequestLog_createdAt_idx" ON "AIRequestLog"("createdAt");
