using Core.Application.Interfaces;
using Core.Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly CustomerDbContext _db;

        public CustomerRepository(CustomerDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Customer customer, CancellationToken ct = default)
        {
            await _db.Customers.AddAsync(customer, ct);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var e = await _db.Customers.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (e != null) _db.Customers.Remove(e);
        }

        public async Task<List<Customer>> GetAllAsync(CancellationToken ct = default)
        {
            return await _db.Customers.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Customer?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _db.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task SaveChangesAsync(CancellationToken ct = default)
        {
            await _db.SaveChangesAsync(ct);
        }
    }
}
