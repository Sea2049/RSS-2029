namespace NetNewsWire.Windows.Models.Entities;

/// <summary>
/// 实体基类
/// 提供所有实体共用的属性
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// 实体唯一标识符
    /// 使用 Guid 确保全局唯一性
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 创建时间
    /// 记录实体首次创建的时间戳
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// 记录实体最后一次修改的时间戳
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// 构造函数
    /// 初始化 Id 和时间戳
    /// </summary>
    protected BaseEntity()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
}
