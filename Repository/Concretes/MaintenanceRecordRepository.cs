using Models.Entities;
using Repository.Abstracts;
using Repository.Abstracts.Repositories;
using Repository.Contexts;

namespace Repository.Concretes;

public class MaintenanceRecordRepository : EfRepositoryBase<MaintenanceRecord, AppDbContext>, IMaintenanceRecordRepository
{
    public MaintenanceRecordRepository(AppDbContext context) : base(context)
    {
    }
}