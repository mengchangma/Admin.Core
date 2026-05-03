using ZhonTai.Admin.Core.Db.Transaction;
using ZhonTai.Admin.Domain.UserDongle;

namespace ZhonTai.Admin.Repositories;

public class UserDongleRepository : AdminRepositoryBase<UserDongleEntity>, IUserDongleRepository
{
    public UserDongleRepository(UnitOfWorkManagerCloud muowm) : base(muowm)
    {
    }
}
