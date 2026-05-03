using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using ZhonTai.Admin.Core.Attributes;
using ZhonTai.Admin.Core.Consts;
using ZhonTai.Admin.Core.Dto;
using ZhonTai.Admin.Domain.Dongle;
using ZhonTai.Admin.Domain.UserDongle;
using ZhonTai.Admin.Resources;
using ZhonTai.Admin.Services.Dongle.Dto;
using ZhonTai.DynamicApi;
using ZhonTai.DynamicApi.Attributes;

namespace ZhonTai.Admin.Services.Dongle;

/// <summary>
/// 加密狗服务
/// </summary>
[Order(70)]
[DynamicApi(Area = AdminConsts.AreaName)]
public class DongleService : BaseService, IDongleService, IDynamicApi
{
    private readonly IDongleRepository _dongleRep;
    private readonly IUserDongleRepository _userDongleRep;
    private readonly AdminLocalizer _adminLocalizer;

    public DongleService(
        IDongleRepository dongleRep,
        IUserDongleRepository userDongleRep,
        AdminLocalizer adminLocalizer)
    {
        _dongleRep = dongleRep;
        _userDongleRep = userDongleRep;
        _adminLocalizer = adminLocalizer;
    }

    /// <summary>
    /// 查询
    /// </summary>
    public async Task<DongleGetOutput> GetAsync(long id)
    {
        var result = await _dongleRep.GetAsync<DongleGetOutput>(id);
        return result;
    }

    /// <summary>
    /// 查询分页
    /// </summary>
    [HttpPost]
    public async Task<PageOutput<DongleGetPageOutput>> GetPageAsync(PageInput<DongleGetPageInput> input)
    {
        var key = input.Filter?.DongleId;
        var name = input.Filter?.Name;

        var list = await _dongleRep.Select
        .WhereDynamicFilter(input.DynamicFilter)
        .WhereIf(key.NotNull(), a => a.DongleId.Contains(key))
        .WhereIf(name.NotNull(), a => a.Name.Contains(name))
        .Count(out var total)
        .OrderByDescending(true, a => a.Id)
        .Page(input.CurrentPage, input.PageSize)
        .ToListAsync<DongleGetPageOutput>();

        var data = new PageOutput<DongleGetPageOutput>()
        {
            List = list,
            Total = total
        };

        return data;
    }

    /// <summary>
    /// 新增
    /// </summary>
    public async Task<long> AddAsync(DongleAddInput input)
    {
        if (await _dongleRep.Select.AnyAsync(a => a.DongleId == input.DongleId))
        {
            throw ResultOutput.Exception(_adminLocalizer["加密狗硬件ID已存在"]);
        }

        var entity = Mapper.Map<DongleEntity>(input);
        // 自动生成密钥
        if (string.IsNullOrWhiteSpace(entity.SecretKey))
        {
            entity.SecretKey = GenerateSecretKey();
        }
        await _dongleRep.InsertAsync(entity);
        return entity.Id;
    }

    /// <summary>
    /// 修改
    /// </summary>
    public async Task UpdateAsync(DongleUpdateInput input)
    {
        var entity = await _dongleRep.GetAsync(input.Id);
        if (!(entity?.Id > 0))
        {
            throw ResultOutput.Exception(_adminLocalizer["加密狗不存在"]);
        }

        if (await _dongleRep.Select.AnyAsync(a => a.Id != input.Id && a.DongleId == input.DongleId))
        {
            throw ResultOutput.Exception(_adminLocalizer["加密狗硬件ID已存在"]);
        }

        Mapper.Map(input, entity);
        await _dongleRep.UpdateAsync(entity);
    }

    /// <summary>
    /// 彻底删除
    /// </summary>
    [AdminTransaction]
    public virtual async Task DeleteAsync(long id)
    {
        await _userDongleRep.DeleteAsync(a => a.DongleId == id);
        await _dongleRep.DeleteAsync(a => a.Id == id);
    }

    /// <summary>
    /// 删除
    /// </summary>
    [AdminTransaction]
    public virtual async Task SoftDeleteAsync(long id)
    {
        await _userDongleRep.SoftDeleteAsync(a => a.DongleId == id);
        await _dongleRep.SoftDeleteAsync(id);
    }

    /// <summary>
    /// 批量删除
    /// </summary>
    [AdminTransaction]
    public virtual async Task BatchSoftDeleteAsync(long[] ids)
    {
        await _userDongleRep.SoftDeleteAsync(a => ids.Contains(a.DongleId));
        await _dongleRep.SoftDeleteAsync(ids);
    }

    /// <summary>
    /// 设置启用
    /// </summary>
    public async Task SetEnableAsync(DongleSetEnableInput input)
    {
        var entity = await _dongleRep.GetAsync(input.DongleId);
        if (entity == null)
        {
            throw ResultOutput.Exception(_adminLocalizer["加密狗不存在"]);
        }
        entity.Enabled = input.Enabled;
        await _dongleRep.UpdateAsync(entity);
    }

    /// <summary>
    /// 查询用户授权分页
    /// </summary>
    [HttpPost]
    public async Task<PageOutput<UserDongleGetPageOutput>> GetUserDonglePageAsync(PageInput<UserDongleGetPageInput> input)
    {
        var dongleId = input.Filter?.DongleId;
        var userName = input.Filter?.UserName;

        var list = await _userDongleRep.Select
        .WhereDynamicFilter(input.DynamicFilter)
        .WhereIf(dongleId.HasValue && dongleId > 0, a => a.DongleId == dongleId)
        .WhereIf(userName.NotNull(), a => a.User.UserName.Contains(userName) || a.User.Name.Contains(userName))
        .Count(out var total)
        .OrderByDescending(true, a => a.Id)
        .Page(input.CurrentPage, input.PageSize)
        .ToListAsync(a => new UserDongleGetPageOutput
        {
            Id = a.Id,
            DongleId = a.DongleId,
            DongleHardwareId = a.Dongle.DongleId,
            DongleName = a.Dongle.Name,
            UserId = a.UserId,
            UserName = a.User.UserName,
            UserRealName = a.User.Name,
            Enabled = a.Enabled,
            Description = a.Description,
            CreatedTime = a.CreatedTime
        });

        var data = new PageOutput<UserDongleGetPageOutput>()
        {
            List = list,
            Total = total
        };

        return data;
    }

    /// <summary>
    /// 添加用户授权
    /// </summary>
    public async Task<long> AddUserDongleAsync(UserDongleAddInput input)
    {
        if (await _userDongleRep.Select.AnyAsync(a => a.UserId == input.UserId && a.DongleId == input.DongleId))
        {
            throw ResultOutput.Exception(_adminLocalizer["该用户已授权此加密狗"]);
        }

        var entity = Mapper.Map<UserDongleEntity>(input);
        await _userDongleRep.InsertAsync(entity);
        return entity.Id;
    }

    /// <summary>
    /// 删除用户授权（彻底删除）
    /// </summary>
    public async Task DeleteUserDongleAsync(long id)
    {
        await _userDongleRep.DeleteAsync(a => a.Id == id);
    }

    /// <summary>
    /// 删除用户授权（软删除）
    /// </summary>
    public async Task SoftDeleteUserDongleAsync(long id)
    {
        await _userDongleRep.SoftDeleteAsync(id);
    }

    /// <summary>
    /// 验证加密狗签名
    /// </summary>
    /// <param name="dongleId">硬件ID</param>
    /// <param name="signature">客户端签名</param>
    /// <returns></returns>
    [HttpGet]
    public async Task<bool> VerifyDongleAsync(string dongleId, string signature)
    {
        var dongle = await _dongleRep.Where(d => d.DongleId == dongleId && d.Enabled).FirstAsync();
        if (dongle == null) return false;
        if (dongle.ExpireTime.HasValue && dongle.ExpireTime < DateTime.Now) return false;

        // 检查是否有授权用户
        var hasUser = await _userDongleRep.Select
            .Where(a => a.DongleId == dongle.Id && a.Enabled)
            .AnyAsync();
        if (!hasUser) return false;

        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(dongle.SecretKey));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(dongleId + "|" + DateTime.Now.ToString("yyyyMMdd")));
        var computed = Convert.ToBase64String(hash);
        return computed == signature;
    }

    /// <summary>
    /// 生成随机密钥
    /// </summary>
    private static string GenerateSecretKey()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToBase64String(bytes);
    }
}
