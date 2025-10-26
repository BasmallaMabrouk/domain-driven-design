using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.Application.Features.Categories.Commands.DeleteCategory
{
    public record DeleteCategoryCommand : IRequest<Unit>
    {
        public Guid Id { get; init; }
    }
}
