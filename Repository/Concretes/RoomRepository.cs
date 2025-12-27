using Models.Entities;
using Repository.Abstracts;
using Repository.Abstracts.Repositories;
using Repository.Contexts;

namespace Repository.Concretes;

public class RoomRepository : EfRepositoryBase<Room, AppDbContext>, IRoomRepository
{
    public RoomRepository(AppDbContext context) : base(context)
    {
    }
}