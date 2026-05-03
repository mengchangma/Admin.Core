using System.ComponentModel.DataAnnotations;

namespace ZhonTai.Admin.Services.Dongle.Dto;

/// <summary>
/// 添加
/// </summary>
public class DongleAddInput
{
    /// <summary>
    /// 加密狗Id
    /// </summary>
    public virtual long Id { get; set; }

    /// <summary>
    /// 硬件ID
    /// </summary>
    [Required(ErrorMessage = "请输入硬件ID")]
    public string DongleId { get; set; }

    /// <summary>
    /// 型号
    /// </summary>
    public string Model { get; set; }

    /// <summary>
    /// 加密密钥
    /// </summary>
    public string SecretKey { get; set; }

    /// <summary>
    /// 名称
    /// </summary>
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
    public string Description { get; set; }
}
