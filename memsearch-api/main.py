"""
MemSearch API 服务
为 NetNewsWire.Windows 提供智能记忆和语义搜索功能
灵感来自 OpenClaw 的 Markdown-first 记忆架构
"""

import os
import hashlib
import json
from datetime import datetime
from typing import Optional, List
from pathlib import Path

from fastapi import FastAPI, HTTPException
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel
from loguru import logger
from dotenv import load_dotenv

# 加载环境变量
load_dotenv()

# 配置日志
logger.add(
    "logs/memsearch_{time}.log",
    rotation="1 day",
    retention="7 days",
    level="INFO"
)

# 创建 FastAPI 应用
app = FastAPI(
    title="MemSearch API",
    description="智能记忆服务 - 为 NetNewsWire.Windows 提供语义搜索和记忆管理",
    version="1.0.0"
)

# 配置 CORS
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],  # 生产环境应限制来源
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

# MemSearch 实例（延迟初始化）
_memsearch_instance = None


def get_memsearch():
    """
    获取 MemSearch 实例（单例模式）
    延迟初始化以避免启动时加载模型
    """
    global _memsearch_instance
    if _memsearch_instance is None:
        memory_dir = os.getenv("MEMORY_DIR", "./memory")
        Path(memory_dir).mkdir(parents=True, exist_ok=True)
        
        # 尝试导入 memsearch
        try:
            from memsearch import MemSearch
            _memsearch_instance = MemSearch(paths=[memory_dir])
            logger.info(f"MemSearch 初始化成功，记忆目录: {memory_dir}")
        except ImportError:
            logger.warning("memsearch 库未安装，使用模拟模式")
            _memsearch_instance = MockMemSearch(memory_dir)
    
    return _memsearch_instance


class MockMemSearch:
    """
    模拟 MemSearch 实现
    用于 memsearch 库未安装时的降级处理
    """
    
    def __init__(self, memory_dir: str):
        self.memory_dir = Path(memory_dir)
        self.memory_dir.mkdir(parents=True, exist_ok=True)
        self.memories = {}
        self._load_memories()
    
    def _load_memories(self):
        """从 Markdown 文件加载记忆"""
        for md_file in self.memory_dir.glob("*.md"):
            content = md_file.read_text(encoding="utf-8")
            content_hash = hashlib.sha256(content.encode()).hexdigest()
            self.memories[content_hash] = {
                "id": md_file.stem,
                "title": content.split("\n")[0].replace("# ", "") if content else "无标题",
                "content": content,
                "content_hash": content_hash,
                "source": "local"
            }
    
    async def index(self):
        """索引记忆（模拟）"""
        self._load_memories()
        return len(self.memories)
    
    async def search(self, query: str, top_k: int = 5) -> List[dict]:
        """搜索记忆（简单文本匹配）"""
        results = []
        query_lower = query.lower()
        
        for mem in self.memories.values():
            if query_lower in mem["content"].lower() or query_lower in mem["title"].lower():
                results.append({
                    **mem,
                    "score": 0.8  # 模拟分数
                })
        
        return results[:top_k]


# ==================== 请求/响应模型 ====================

class SearchRequest(BaseModel):
    """搜索请求"""
    query: str
    top_k: int = 5


class MemoryItem(BaseModel):
    """记忆项"""
    id: str
    title: str
    content: str
    type: Optional[str] = None
    source: Optional[str] = None
    tags: Optional[List[str]] = None
    content_hash: Optional[str] = None
    score: float = 0.0


class IndexRequest(BaseModel):
    """索引请求"""
    id: str
    title: str
    content: str
    type: str = "UserNote"
    source: Optional[str] = None
    tags: Optional[List[str]] = None
    content_hash: Optional[str] = None


class EmbedRequest(BaseModel):
    """嵌入请求"""
    text: str


class EmbedResponse(BaseModel):
    """嵌入响应"""
    embedding_json: Optional[str] = None


class HealthResponse(BaseModel):
    """健康检查响应"""
    status: str
    version: str
    memory_count: int
    uptime: str


# ==================== API 端点 ====================

@app.get("/health", response_model=HealthResponse)
async def health_check():
    """
    健康检查端点
    返回服务状态和统计信息
    """
    mem = get_memsearch()
    memory_count = len(getattr(mem, 'memories', {}))
    
    return HealthResponse(
        status="healthy",
        version="1.0.0",
        memory_count=memory_count,
        uptime=datetime.now().isoformat()
    )


@app.post("/search", response_model=List[MemoryItem])
async def search_memories(request: SearchRequest):
    """
    语义搜索记忆
    使用向量相似度查找最相关的记忆
    """
    if not request.query.strip():
        raise HTTPException(status_code=400, detail="搜索查询不能为空")
    
    try:
        mem = get_memsearch()
        results = await mem.search(request.query, top_k=request.top_k)
        
        return [
            MemoryItem(
                id=r.get("id", ""),
                title=r.get("title", "无标题"),
                content=r.get("content", ""),
                source=r.get("source"),
                content_hash=r.get("content_hash"),
                score=r.get("score", 0.0)
            )
            for r in results
        ]
    except Exception as e:
        logger.error(f"搜索失败: {e}")
        raise HTTPException(status_code=500, detail=f"搜索失败: {str(e)}")


@app.post("/index")
async def index_memory(request: IndexRequest):
    """
    索引新记忆
    将记忆内容向量化并存储
    """
    try:
        mem = get_memsearch()
        
        # 计算内容哈希
        content_hash = request.content_hash or hashlib.sha256(
            request.content.encode()
        ).hexdigest()
        
        # 保存为 Markdown 文件
        memory_dir = Path(os.getenv("MEMORY_DIR", "./memory"))
        md_file = memory_dir / f"{request.id}.md"
        
        # 构建 Markdown 内容
        md_content = f"""# {request.title}

**类型**: {request.type}
**来源**: {request.source or '未知'}
**标签**: {', '.join(request.tags or [])}
**时间**: {datetime.now().isoformat()}
**哈希**: {content_hash}

{request.content}
"""
        md_file.write_text(md_content, encoding="utf-8")
        
        # 重新索引
        await mem.index()
        
        logger.info(f"索引记忆: {request.title}")
        return {"status": "success", "id": request.id, "content_hash": content_hash}
    
    except Exception as e:
        logger.error(f"索引失败: {e}")
        raise HTTPException(status_code=500, detail=f"索引失败: {str(e)}")


@app.delete("/memory/{memory_id}")
async def delete_memory(memory_id: str):
    """
    删除记忆
    从存储中移除指定的记忆
    """
    try:
        memory_dir = Path(os.getenv("MEMORY_DIR", "./memory"))
        md_file = memory_dir / f"{memory_id}.md"
        
        if not md_file.exists():
            raise HTTPException(status_code=404, detail="记忆不存在")
        
        md_file.unlink()
        
        # 重新索引
        mem = get_memsearch()
        await mem.index()
        
        logger.info(f"删除记忆: {memory_id}")
        return {"status": "success", "id": memory_id}
    
    except HTTPException:
        raise
    except Exception as e:
        logger.error(f"删除失败: {e}")
        raise HTTPException(status_code=500, detail=f"删除失败: {str(e)}")


@app.post("/embed", response_model=EmbedResponse)
async def get_embedding(request: EmbedRequest):
    """
    获取文本嵌入向量
    返回向量嵌入的 JSON 表示
    """
    try:
        # 如果 memsearch 支持嵌入接口
        mem = get_memsearch()
        
        # 模拟嵌入（实际应调用嵌入模型）
        # 生产环境应使用 OpenAI、Gemini 或本地模型
        mock_embedding = [0.0] * 768  # 模拟 768 维向量
        
        return EmbedResponse(
            embedding_json=json.dumps(mock_embedding)
        )
    
    except Exception as e:
        logger.error(f"获取嵌入失败: {e}")
        raise HTTPException(status_code=500, detail=f"获取嵌入失败: {str(e)}")


@app.post("/sync")
async def sync_memories():
    """
    同步记忆
    重新索引所有记忆文件
    """
    try:
        mem = get_memsearch()
        count = await mem.index()
        
        logger.info(f"同步完成，共 {count} 条记忆")
        return {"status": "success", "count": count}
    
    except Exception as e:
        logger.error(f"同步失败: {e}")
        raise HTTPException(status_code=500, detail=f"同步失败: {str(e)}")


@app.get("/stats")
async def get_stats():
    """
    获取统计信息
    返回记忆系统的统计数据
    """
    try:
        mem = get_memsearch()
        memories = getattr(mem, 'memories', {})
        
        memory_dir = Path(os.getenv("MEMORY_DIR", "./memory"))
        total_size = sum(
            f.stat().st_size 
            for f in memory_dir.glob("*.md")
        )
        
        return {
            "total_memories": len(memories),
            "total_size_bytes": total_size,
            "memory_dir": str(memory_dir),
            "last_sync": datetime.now().isoformat()
        }
    
    except Exception as e:
        logger.error(f"获取统计失败: {e}")
        raise HTTPException(status_code=500, detail=f"获取统计失败: {str(e)}")


# ==================== 启动配置 ====================

if __name__ == "__main__":
    import uvicorn
    
    port = int(os.getenv("PORT", "8000"))
    host = os.getenv("HOST", "0.0.0.0")
    
    logger.info(f"启动 MemSearch API 服务: http://{host}:{port}")
    
    uvicorn.run(
        "main:app",
        host=host,
        port=port,
        reload=True,
        log_level="info"
    )
