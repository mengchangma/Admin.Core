namespace ZhonTai.Admin.Services.Dongle.Dto;

/// <summary>
/// 设置启用
/// </summary>
public class DongleSetEnableInput
{
    /// <summary>
    /// 加密狗Id
    /// </summary>
    public long DongleId { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool Enabled { get; set; }
}
