namespace ZhonTai.Admin.Services.Dongle.Dto;

/// <summary>
/// 分页请求
/// </summary>
public class DongleGetPageInput
{
    /// <summary>
    /// 硬件ID
    /// </summary>
    public string DongleId { get; set; }

    /// <summary>
    /// 名称
    /// </summary>
    public string Name { get; set; }
}
