using System.ComponentModel.DataAnnotations;
using ZhonTai.Admin.Core.Validators;

namespace ZhonTai.Admin.Services.Dongle.Dto;

/// <summary>
/// 修改
/// </summary>
public partial class DongleUpdateInput : DongleAddInput
{
    /// <summary>
    /// 加密狗Id
    /// </summary>
    [Required]
    [ValidateRequired("请选择加密狗")]
    public override long Id { get; set; }
}
