using FreeSql.DataAnnotations;
using ZhonTai.Admin.Core.Entities;

namespace ZhonTai.Admin.Domain.Dongle;

/// <summary>
/// 加密狗
/// </summary>
[Table(Name = DbConsts.TableNamePrefix + "dongle", OldName = DbConsts.TableOldNamePrefix + "dongle")]
public partial class DongleEntity : EntityBase
{
    /// <summary>
    /// 硬件ID
    /// </summary>
    [Column(StringLength = 64)]
    public string DongleId { get; set; }

    /// <summary>
    /// 型号
    /// </summary>
    [Column(StringLength = 100)]
    public string Model { get; set; }

    /// <summary>
    /// 加密密钥
    /// </summary>
    [Column(StringLength = 256)]
    public string SecretKey { get; set; }

    /// <summary>
    /// 名称
    /// </summary>
    [Column(StringLength = 200)]
    public string Name { get; set; }

    /// <summary>
    /// 启用
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// 过期时间
    /// </summary>
    public DateTime? ExpireTime { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [Column(StringLength = 500)]
    public string Description { get; set; }
}
