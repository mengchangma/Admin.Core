namespace ZhonTai.Admin.Services.Dongle.Dto;

/// <summary>
/// 查询
/// </summary>
public class DongleGetOutput : DongleUpdateInput
{
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime? CreatedTime { get; set; }
}
