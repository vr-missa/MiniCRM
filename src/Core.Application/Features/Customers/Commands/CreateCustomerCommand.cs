using Core.Application.Interfaces;
using Core.Domain.Entities;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Features.Customers.Commands
{
    public record CreateCustomerCommand(string Name) : IRequest<int>;

    public class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
    {
        public CreateCustomerCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        }
    }

    public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, int>
    {
        private readonly ICustomerRepository _repo;

        public CreateCustomerCommandHandler(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public async Task<int> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = new Customer
            {
                Name = request.Name,
                CreatedDate = DateTime.UtcNow
            };

            await _repo.AddAsync(customer, cancellationToken);
            await _repo.SaveChangesAsync(cancellationToken);
            return customer.Id;
        }
    }
}
