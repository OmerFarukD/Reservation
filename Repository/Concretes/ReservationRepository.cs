using Models.Entities;
using Repository.Abstracts;
using Repository.Abstracts.Repositories;
using Repository.Contexts;

namespace Repository.Concretes;

public class ReservationRepository : EfRepositoryBase<Reservation, AppDbContext>, IReservationRepository
{
    public ReservationRepository(AppDbContext context) : base(context)
    {
    }
}