using Models.Entities;
using Repository.Abstracts;
using Repository.Abstracts.Repositories;
using Repository.Contexts;

namespace Repository.Concretes;

public class PaymentRepository : EfRepositoryBase<Payment, AppDbContext>, IPaymentRepository
{
    public PaymentRepository(AppDbContext context) : base(context)
    {
    }
}