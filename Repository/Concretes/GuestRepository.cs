using Models.Entities;
using Repository.Abstracts;
using Repository.Abstracts.Repositories;
using Repository.Contexts;

namespace Repository.Concretes;

public class GuestRepository : EfRepositoryBase<Guest, AppDbContext>, IGuestRepository
{
    public GuestRepository(AppDbContext context) : base(context)
    {
    }
}