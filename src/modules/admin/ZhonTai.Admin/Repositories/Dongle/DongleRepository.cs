using ZhonTai.Admin.Core.Db.Transaction;
using ZhonTai.Admin.Domain.Dongle;

namespace ZhonTai.Admin.Repositories;

public class DongleRepository : AdminRepositoryBase<DongleEntity>, IDongleRepository
{
    public DongleRepository(UnitOfWorkManagerCloud muowm) : base(muowm)
    {
    }
}
