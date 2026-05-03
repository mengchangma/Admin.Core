namespace ZhonTai.Admin.Services.Dongle.Dto;

/// <summary>
/// 用户授权分页响应
/// </summary>
public class UserDongleGetPageOutput
{
    /// <summary>
    /// 主键
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 加密狗Id
    /// </summary>
    public long DongleId { get; set; }

    /// <summary>
    /// 硬件ID
    /// </summary>
    public string DongleHardwareId { get; set; }

    /// <summary>
    /// 加密狗名称
    /// </summary>
    public string DongleName { get; set; }

    /// <summary>
    /// 用户Id
    /// </summary>
    public long UserId { get; set; }

    /// <summary>
    /// 用户名
    /// </summary>
    public string UserName { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    public string UserRealName { get; set; }

    /// <summary>
    /// 启用
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime? CreatedTime { get; set; }
}
