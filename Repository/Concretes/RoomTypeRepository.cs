using Models.Entities;
using Repository.Abstracts;
using Repository.Abstracts.Repositories;
using Repository.Contexts;

namespace Repository.Concretes;

public class RoomTypeRepository : EfRepositoryBase<RoomType, AppDbContext>, IRoomTypeRepository
{
    public RoomTypeRepository(AppDbContext context) : base(context)
    {
    }
}