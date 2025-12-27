using Models.Entities;
using Repository.Abstracts;
using Repository.Abstracts.Repositories;
using Repository.Contexts;

namespace Repository.Concretes;

public class RoomTypeImageRepository : EfRepositoryBase<RoomTypeImage, AppDbContext>, IRoomTypeImageRepository
{
    public RoomTypeImageRepository(AppDbContext context) : base(context)
    {
    }
}