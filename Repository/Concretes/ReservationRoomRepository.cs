using Models.Entities;
using Repository.Abstracts;
using Repository.Abstracts.Repositories;
using Repository.Contexts;

namespace Repository.Concretes;

public class ReservationRoomRepository : EfRepositoryBase<ReservationRoom, AppDbContext>, IReservationRoomRepository
{
    public ReservationRoomRepository(AppDbContext context) : base(context)
    {
    }
}