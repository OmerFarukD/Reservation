using Models.Entities;
using Repository.Abstracts;
using Repository.Abstracts.Repositories;
using Repository.Contexts;

namespace Repository.Concretes;

public class RoomGuestRepository : EfRepositoryBase<RoomGuest, AppDbContext>, IRoomGuestRepository
{
    public RoomGuestRepository(AppDbContext context) : base(context)
    {
    }
}