using System.ComponentModel.DataAnnotations;

namespace NetNewsWire.Windows.Models.Entities;

/// <summary>
/// 文件夹实体
/// 用于组织订阅源，支持嵌套文件夹结构
/// </summary>
public class Folder : BaseEntity
{
    /// <summary>
    /// 文件夹名称
    /// 用户可见的显示名称
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 父文件夹 ID
    /// 支持嵌套文件夹结构，null 表示根级文件夹
    /// </summary>
    public Guid? ParentId { get; set; }

    /// <summary>
    /// 排序顺序
    /// 用于在同一层级内的显示排序
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// 是否展开
    /// 记录用户在 UI 中的展开状态
    /// </summary>
    public bool IsExpanded { get; set; } = true;

    #region 导航属性

    /// <summary>
    /// 父文件夹导航属性
    /// 指向父级文件夹
    /// </summary>
    public Folder? Parent { get; set; }

    /// <summary>
    /// 子文件夹集合
    /// 包含所有直接子文件夹
    /// </summary>
    public virtual ICollection<Folder> Children { get; set; } = new List<Folder>();

    /// <summary>
    /// 包含的订阅源集合
    /// 该文件夹下的所有订阅源
    /// </summary>
    public virtual ICollection<Feed> Feeds { get; set; } = new List<Feed>();

    #endregion
}
