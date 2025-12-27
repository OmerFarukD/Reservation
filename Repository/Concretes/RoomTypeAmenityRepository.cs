using Models.Entities;
using Repository.Abstracts;
using Repository.Abstracts.Repositories;
using Repository.Contexts;

namespace Repository.Concretes;

public class RoomTypeAmenityRepository : EfRepositoryBase<RoomTypeAmenity, AppDbContext>, IRoomTypeAmenityRepository
{
    public RoomTypeAmenityRepository(AppDbContext context) : base(context)
    {
    }
}