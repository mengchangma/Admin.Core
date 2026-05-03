using ZhonTai.Admin.Core.Dto;
using ZhonTai.Admin.Services.Dongle.Dto;

namespace ZhonTai.Admin.Services.Dongle;

/// <summary>
/// 加密狗服务接口
/// </summary>
public interface IDongleService
{
    Task<DongleGetOutput> GetAsync(long id);

    Task<PageOutput<DongleGetPageOutput>> GetPageAsync(PageInput<DongleGetPageInput> input);

    Task<long> AddAsync(DongleAddInput input);

    Task UpdateAsync(DongleUpdateInput input);

    Task DeleteAsync(long id);

    Task SoftDeleteAsync(long id);

    Task BatchSoftDeleteAsync(long[] ids);

    Task SetEnableAsync(DongleSetEnableInput input);

    // 用户授权
    Task<PageOutput<UserDongleGetPageOutput>> GetUserDonglePageAsync(PageInput<UserDongleGetPageInput> input);

    Task<long> AddUserDongleAsync(UserDongleAddInput input);

    Task DeleteUserDongleAsync(long id);

    Task SoftDeleteUserDongleAsync(long id);

    // 验证
    Task<bool> VerifyDongleAsync(string dongleId, string signature);
}
