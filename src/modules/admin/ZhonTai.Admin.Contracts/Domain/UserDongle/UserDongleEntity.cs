using FreeSql.DataAnnotations;
using ZhonTai.Admin.Core.Entities;
using ZhonTai.Admin.Domain.User;
using ZhonTai.Admin.Domain.Dongle;

namespace ZhonTai.Admin.Domain.UserDongle;

/// <summary>
/// 用户加密狗授权
/// </summary>
[Table(Name = DbConsts.TableNamePrefix + "user_dongle", OldName = DbConsts.TableOldNamePrefix + "user_dongle")]
[Index("idx_{tablename}_UserId", nameof(UserId), false)]
[Index("idx_{tablename}_DongleId", nameof(DongleId), false)]
public partial class UserDongleEntity : EntityAdd
{
    /// <summary>
    /// 用户Id
    /// </summary>
    public long UserId { get; set; }

    /// <summary>
    /// 用户
    /// </summary>
    [Navigate(nameof(UserId))]
    public UserEntity User { get; set; }

    /// <summary>
    /// 加密狗Id
    /// </summary>
    public long DongleId { get; set; }

    /// <summary>
    /// 加密狗
    /// </summary>
    [Navigate(nameof(DongleId))]
    public DongleEntity Dongle { get; set; }

    /// <summary>
    /// 启用
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// 备注
    /// </summary>
    [Column(StringLength = 500)]
    public string Description { get; set; }
}
