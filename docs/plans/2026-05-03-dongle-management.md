# 加密狗管理功能 实施计划

> **For Hermes:** 使用 subagent-driven-development 逐任务实施。

**目标：** 在 Admin.Core 权限管理系统中新增加密狗管理模块，实现加密狗注册、用户绑定、权限授权、验证 API。

**架构：** 遵循项目现有 FreeSql + DynamicApi + Vue3/ElementPlus 模式。新增 DongleEntity 和 UserDongleEntity 两个领域实体，配套 DTO、Service、前端页面。

**技术栈：** .NET 9 + FreeSql + Mapster + Vue 3 + Element Plus + TypeScript

---

## 项目结构关键路径

```
src/modules/admin/
  ZhonTai.Admin.Contracts/
    Domain/Dongle/          ← DongleEntity, IDongleRepository
    Domain/UserDongle/      ← UserDongleEntity, IUserDongleRepository
    Services/Dongle/Dto/    ← DongleAddInput, DongleUpdateInput, ...
    Services/Dongle/        ← IDongleService
  ZhonTai.Admin/
    Repositories/Dongle/    ← DongleRepository
    Repositories/UserDongle/← UserDongleRepository
    Services/Dongle/        ← DongleService
  ZhonTai.Admin.Host/
    InitData/Admin/         ← 种子数据: base_dongle_permission.json
ui/zhontai.ui.admin.vue3/src/
  api/admin/Dongle.ts      ← API Client
  views/admin/dongle/      ← 前端页面
```

---

## 任务列表

### Task 1: 创建 DongleEntity 领域实体

**目标：** 定义加密狗实体，含硬件ID、型号、密钥、状态、过期时间

**文件:**
- 创建: `src/modules/admin/ZhonTai.Admin.Contracts/Domain/Dongle/DongleEntity.cs`

**Step 1: 编写实体代码**

```csharp
using FreeSql.DataAnnotations;
using ZhonTai.Admin.Core.Entities;

namespace ZhonTai.Admin.Domain.Dongle;

/// <summary>
/// 加密狗
/// </summary>
[Table(Name = DbConsts.TableNamePrefix + "dongle", OldName = DbConsts.TableOldNamePrefix + "dongle")]
public partial class DongleEntity : EntityBase
{
    /// <summary>
    /// 硬件ID
    /// </summary>
    [Column(StringLength = 64)]
    public string DongleId { get; set; }

    /// <summary>
    /// 型号
    /// </summary>
    [Column(StringLength = 100)]
    public string Model { get; set; }

    /// <summary>
    /// 加密密钥
    /// </summary>
    [Column(StringLength = 256)]
    public string SecretKey { get; set; }

    /// <summary>
    /// 名称/备注
    /// </summary>
    [Column(StringLength = 200)]
    public string Name { get; set; }

    /// <summary>
    /// 状态 0=禁用 1=启用
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// 过期时间（null=永不过期）
    /// </summary>
    public DateTime? ExpireTime { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [Column(StringLength = 500)]
    public string Description { get; set; }
}
```

---

### Task 2: 创建 UserDongleEntity 用户-加密狗关联实体

**目标：** 记录用户与加密狗的绑定关系及授权信息

**文件:**
- 创建: `src/modules/admin/ZhonTai.Admin.Contracts/Domain/UserDongle/UserDongleEntity.cs`

```csharp
using FreeSql.DataAnnotations;
using ZhonTai.Admin.Core.Entities;
using ZhonTai.Admin.Domain.User;
using ZhonTai.Admin.Domain.Dongle;

namespace ZhonTai.Admin.Domain.UserDongle;

/// <summary>
/// 用户加密狗授权
/// </summary>
[Table(Name = DbConsts.TableNamePrefix + "user_dongle", OldName = DbConsts.TableOldNamePrefix + "user_dongle")]
[Index("idx_{tablename}_UserId", nameof(UserId), false)]
[Index("idx_{tablename}_DongleId", nameof(DongleId), false)]
public partial class UserDongleEntity : EntityAdd
{
    /// <summary>
    /// 用户Id
    /// </summary>
    public long UserId { get; set; }

    /// <summary>
    /// 用户
    /// </summary>
    [Navigate(nameof(UserId))]
    public UserEntity User { get; set; }

    /// <summary>
    /// 加密狗Id
    /// </summary>
    public long DongleId { get; set; }

    /// <summary>
    /// 加密狗
    /// </summary>
    [Navigate(nameof(DongleId))]
    public DongleEntity Dongle { get; set; }

    /// <summary>
    /// 授权开始时间
    /// </summary>
    public DateTime? StartTime { get; set; }

    /// <summary>
    /// 授权过期时间
    /// </summary>
    public DateTime? ExpireTime { get; set; }

    /// <summary>
    /// 启用
    /// </summary>
    public bool Enabled { get; set; } = true;
}
```

---

### Task 3: 创建 Repository 接口和实现

**目标：** 为两个实体创建 FreeSql Repository

**文件:**
- 创建: `src/modules/admin/ZhonTai.Admin.Contracts/Domain/Dongle/IDongleRepository.cs`
- 创建: `src/modules/admin/ZhonTai.Admin/Repositories/Dongle/DongleRepository.cs`
- 创建: `src/modules/admin/ZhonTai.Admin.Contracts/Domain/UserDongle/IUserDongleRepository.cs`
- 创建: `src/modules/admin/ZhonTai.Admin/Repositories/UserDongle/UserDongleRepository.cs`

**IDongleRepository.cs:**
```csharp
using ZhonTai.Admin.Core.Repositories;
using ZhonTai.Admin.Domain.Dongle;

namespace ZhonTai.Admin.Domain.Dongle;

public interface IDongleRepository : IRepositoryBase<DongleEntity>
{
}
```

**DongleRepository.cs:**
```csharp
using ZhonTai.Admin.Domain.Dongle;
using ZhonTai.Admin.Repositories;

namespace ZhonTai.Admin.Repositories.Dongle;

public class DongleRepository : AdminRepositoryBase<DongleEntity>, IDongleRepository
{
    public DongleRepository(UnitOfWorkManagerCloud uowm) : base(uowm)
    {
    }
}
```

**IUserDongleRepository.cs:**
```csharp
using ZhonTai.Admin.Core.Repositories;
using ZhonTai.Admin.Domain.UserDongle;

namespace ZhonTai.Admin.Domain.UserDongle;

public interface IUserDongleRepository : IRepositoryBase<UserDongleEntity>
{
}
```

**UserDongleRepository.cs:**
```csharp
using ZhonTai.Admin.Domain.UserDongle;
using ZhonTai.Admin.Repositories;

namespace ZhonTai.Admin.Repositories.UserDongle;

public class UserDongleRepository : AdminRepositoryBase<UserDongleEntity>, IUserDongleRepository
{
    public UserDongleRepository(UnitOfWorkManagerCloud uowm) : base(uowm)
    {
    }
}
```

---

### Task 4: 创建 DTO

**目标：** 定义增删改查和分页的输入输出 DTO

**文件:**
- 创建: `src/modules/admin/ZhonTai.Admin.Contracts/Services/Dongle/Dto/DongleAddInput.cs`
- 创建: `src/modules/admin/ZhonTai.Admin.Contracts/Services/Dongle/Dto/DongleUpdateInput.cs`
- 创建: `src/modules/admin/ZhonTai.Admin.Contracts/Services/Dongle/Dto/DongleGetPageInput.cs`
- 创建: `src/modules/admin/ZhonTai.Admin.Contracts/Services/Dongle/Dto/DongleGetPageOutput.cs`
- 创建: `src/modules/admin/ZhonTai.Admin.Contracts/Services/Dongle/Dto/DongleGetOutput.cs`
- 创建: `src/modules/admin/ZhonTai.Admin.Contracts/Services/Dongle/Dto/DongleSetEnableInput.cs`
- 创建: `src/modules/admin/ZhonTai.Admin.Contracts/Services/Dongle/Dto/UserDongleAddInput.cs`
- 创建: `src/modules/admin/ZhonTai.Admin.Contracts/Services/Dongle/Dto/UserDongleGetPageOutput.cs`

关键 DTO 示例：

**DongleAddInput.cs:**
```csharp
namespace ZhonTai.Admin.Services.Dongle.Dto;

public class DongleAddInput
{
    /// <summary>硬件ID</summary>
    public string DongleId { get; set; }
    /// <summary>型号</summary>
    public string Model { get; set; }
    /// <summary>加密密钥</summary>
    public string SecretKey { get; set; }
    /// <summary>名称</summary>
    public string Name { get; set; }
    /// <summary>启用</summary>
    public bool Enabled { get; set; } = true;
    /// <summary>过期时间</summary>
    public DateTime? ExpireTime { get; set; }
    /// <summary>备注</summary>
    public string Description { get; set; }
}
```

其余 DTO 参照 Tenant 模块的同名 DTO 模式编写。

---

### Task 5: 创建 IDongleService 接口

**目标：** 定义加密狗服务的契约接口

**文件:**
- 创建: `src/modules/admin/ZhonTai.Admin.Contracts/Services/Dongle/IDongleService.cs`

```csharp
using ZhonTai.Admin.Core.Dto;
using ZhonTai.Admin.Services.Dongle.Dto;

namespace ZhonTai.Admin.Services.Dongle;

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

    // 用户-加密狗授权
    Task<PageOutput<UserDongleGetPageOutput>> GetUserDonglePageAsync(PageInput<UserDongleGetPageInput> input);
    Task AddUserDongleAsync(UserDongleAddInput input);
    Task DeleteUserDongleAsync(long id);

    // 验证接口
    Task<bool> VerifyDongleAsync(string dongleId, string signature);
}
```

---

### Task 6: 创建 DongleService 实现

**目标：** 实现完整的加密狗 CRUD + 用户绑定 + 验证逻辑

**文件:**
- 创建: `src/modules/admin/ZhonTai.Admin/Services/Dongle/DongleService.cs`

参照 TenantService 模式实现，关键方法：

1. **AddAsync** — 生成 SecretKey（HMAC-SHA256），保存实体
2. **GetPageAsync** — 分页查询，支持按 DongleId/Name/Enabled 筛选
3. **VerifyDongleAsync** — 接收 dongleId + signature，查库校验密钥签名，检查过期和启用状态
4. **AddUserDongleAsync** — 绑定用户和加密狗，设置授权时间

验证逻辑：
```csharp
public async Task<bool> VerifyDongleAsync(string dongleId, string signature)
{
    var dongle = await _dongleRep.Where(d => d.DongleId == dongleId && d.Enabled).FirstAsync();
    if (dongle == null) return false;
    if (dongle.ExpireTime.HasValue && dongle.ExpireTime < DateTime.Now) return false;

    // HMAC-SHA256 签名验证
    using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(dongle.SecretKey));
    var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(dongleId + "|" + DateTime.Now.ToString("yyyyMMdd")));
    var computed = Convert.ToBase64String(hash);
    return computed == signature;
}
```

---

### Task 7: 注册 FreeSql 实体映射

**目标：** 在 DbHelper 或 Module 中注册新实体，确保数据库迁移创建表

**文件:**
- 修改: `src/modules/admin/ZhonTai.Admin.Core/Db/` 或 `RegisterModules/` 中的实体注册

在 `DbHelper.cs` 或相应的实体注册配置中添加上下文：
```csharp
// 在 FreeSql 配置中添加
fsql.CodeFirst.ConfigEntity<DongleEntity>(a => { ... });
fsql.CodeFirst.ConfigEntity<UserDongleEntity>(a => { ... });
```

---

### Task 8: 添加种子数据（菜单+权限）

**目标：** 在系统管理中新增"加密狗管理"菜单和对应权限点

**文件:**
- 修改: `src/modules/admin/ZhonTai.Admin.Host/InitData/Admin/base_view.json`
- 修改: `src/modules/admin/ZhonTai.Admin.Host/InitData/Admin/base_permission.json`
- 新增: `src/modules/admin/ZhonTai.Admin.Host/InitData/Admin/base_permission_api.json`

在 `base_view.json` 的"系统管理"子节点中添加：
```json
{
  "id": 700000000000001,
  "parentId": 161227168432197,
  "name": "admin/dongle",
  "label": "加密狗管理",
  "path": "admin/dongle/index",
  "cache": true,
  "sort": 12,
  "enabled": true,
  "childs": null
}
```

在 `base_permission.json` 中添加权限组（参照 tenant 模式）：
```json
{
  "id": 700000000000101,
  "parentId": 161227168436294,
  "label": "加密狗管理",
  "code": "dongle",
  "type": 1,
  "path": "/admin/dongle",
  "icon": "ele-Key",
  "sort": 8,
  "enabled": true,
  "childs": [
    {
      "id": 700000000000102,
      "parentId": 700000000000101,
      "label": "加密狗查询",
      "code": "api:admin:dongle:get-page",
      "type": 2,
      "enabled": true
    },
    ... (add/get/update/delete/soft-delete/batch-soft-delete/set-enable)
    {
      "id": 700000000000110,
      "parentId": 700000000000101,
      "label": "用户授权管理",
      "code": "api:admin:dongle:user-dongle-page",
      "type": 2,
      "enabled": true
    }
  ]
}
```

---

### Task 9: 创建前端 API Client

**目标：** 前端 TypeScript API 调用封装

**文件:**
- 创建: `ui/zhontai.ui.admin.vue3/src/api/admin/Dongle.ts`

参照 Tenant.ts 模式，包含方法：
- get, getPage, add, update, delete, softDelete, batchSoftDelete, setEnable
- getUserDonglePage, addUserDongle, deleteUserDongle
- verifyDongle

---

### Task 10: 创建前端加密狗管理页面

**目标：** 完整的列表页 + 新增/编辑弹窗

**文件:**
- 创建: `ui/zhontai.ui.admin.vue3/src/views/admin/dongle/index.vue` — 列表页
- 创建: `ui/zhontai.ui.admin.vue3/src/views/admin/dongle/components/dongle-form.vue` — 表单组件
- 创建: `ui/zhontai.ui.admin.vue3/src/views/admin/dongle/components/user-dongle-dialog.vue` — 用户授权弹窗

**index.vue 关键功能：**
- 搜索栏：硬件ID、名称
- 表格列：硬件ID、型号、名称、状态（开关）、过期时间、操作
- 操作按钮：新增、编辑、删除、授权用户

**dongle-form.vue 表单字段：**
- 硬件ID（DongleId）、型号（Model）、名称（Name）、密钥（SecretKey）、过期时间（ExpireTime）、启用（Enabled）、备注（Description）

**user-dongle-dialog.vue：**
- 选择用户（下拉搜索）
- 授权起止时间
- 启用开关

---

### Task 11: 注册前端路由

**目标：** 在路由表中添加加密狗管理路由

**文件:**
- 修改: `ui/zhontai.ui.admin.vue3/src/router/` 中的路由配置

添加：
```typescript
{
  path: '/admin/dongle',
  name: 'adminDongle',
  component: () => import('@/views/admin/dongle/index.vue'),
  meta: { title: '加密狗管理', icon: 'ele-Key' }
}
```

---

## 验证清单

- [ ] 后端编译通过 (`dotnet build`)
- [ ] 数据库自动创建 ad_dongle 和 ad_user_dongle 表
- [ ] 前端页面正常渲染，列表/新增/编辑功能正常
- [ ] 用户绑定和授权时间设置正常
- [ ] 加密狗验证 API 返回正确结果
- [ ] 权限控制生效（非管理员看不到菜单和操作按钮）
