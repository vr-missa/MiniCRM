using AutoMapper;
using Core.Application.Features.Customers.Commands;
using Core.Domain.Entities;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Tests
{
    //private CustomerDbContext CreateInMemoryDb()
    //{
    //    var options = new DbContextOptionsBuilder<CustomerDbContext>()
    //        .UseInMemoryDatabase(Guid.NewGuid().ToString())
    //        .Options;
    //    return new CustomerDbContext(options);
    //}

    //[Fact]
    //public async Task CreateAndGetCustomer_Workflow()
    //{
    //    using var db = CreateInMemoryDb();
    //    var repo = new CustomerRepository(db);

    //    var handler = new CreateCustomerCommandHandler(repo);
    //    var id = await handler.Handle(new CreateCustomerCommand("Test Name"), CancellationToken.None);

    //    await repo.SaveChangesAsync();

    //    var added = await repo.GetByIdAsync(id);
    //    Assert.NotNull(added);
    //    Assert.Equal("Test Name", added!.Name);
    //}

    //[Fact]
    //public async Task GetAllQuery_ReturnsList()
    //{
    //    using var db = CreateInMemoryDb();
    //    db.Customers.Add(new Customer { Name = "A", CreatedDate = DateTime.UtcNow });
    //    db.Customers.Add(new Customer { Name = "B", CreatedDate = DateTime.UtcNow });
    //    await db.SaveChangesAsync();

    //    var repo = new CustomerRepository(db);

    //    // Map
    //    var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile(new CustomerProfile()));
    //    var mapper = mapperConfig.CreateMapper();

    //    var handler = new Core.Application.Features.Customers.Queries.GetAllCustomersQueryHandler(repo, mapper);
    //    var result = await handler.Handle(new Core.Application.Features.Customers.Queries.GetAllCustomersQuery(), CancellationToken.None);
    //    Assert.Equal(2, result.Count);
    //}
}
