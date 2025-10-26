using DDD.Application.Features.Products.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.Application.Features.Products.Commands.UpdateProduct
{
    public record UpdateProductCommand : IRequest<ProductDto>
    {
        public Guid Id { get; init; }  
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public Guid CategoryId { get; init; }
    }
}
