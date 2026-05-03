namespace ZhonTai.Admin.Services.Dongle.Dto;

/// <summary>
/// 用户授权请求
/// </summary>
public class UserDongleGetPageInput
{
    /// <summary>
    /// 加密狗Id
    /// </summary>
    public long? DongleId { get; set; }

    /// <summary>
    /// 用户名
    /// </summary>
    public string UserName { get; set; }
}
