using Models.Entities;
using Repository.Abstracts;
using Repository.Abstracts.Repositories;
using Repository.Contexts;

namespace Repository.Concretes;

public class SeasonalPriceRepository : EfRepositoryBase<SeasonalPrice, AppDbContext>, ISeasonalPriceRepository
{
    public SeasonalPriceRepository(AppDbContext context) : base(context)
    {
    }
}