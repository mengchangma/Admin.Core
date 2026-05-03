namespace ZhonTai.Admin.Services.Dongle.Dto;

/// <summary>
/// 添加用户授权
/// </summary>
public class UserDongleAddInput
{
    /// <summary>
    /// 加密狗Id
    /// </summary>
    public long DongleId { get; set; }

    /// <summary>
    /// 用户Id
    /// </summary>
    public long UserId { get; set; }

    /// <summary>
    /// 启用
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// 备注
    /// </summary>
    public string Description { get; set; }
}
