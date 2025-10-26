using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.Application.Features.Products.Commands.DeleteProduct
{
    public record DeleteProductCommand : IRequest<Unit>
    {
        public Guid Id { get; init; }
    }
}
