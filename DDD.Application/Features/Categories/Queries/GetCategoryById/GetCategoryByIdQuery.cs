using DDD.Application.Features.Categories.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.Application.Features.Categories.Queries.GetCategoryById
{
    public record GetCategoryByIdQuery : IRequest<CategoryDto>
    {
        public Guid Id { get; init; }
    }
}
