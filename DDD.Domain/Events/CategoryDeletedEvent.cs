using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.Domain.Events
{
    public class CategoryDeletedEvent :INotification
    {
        public Guid CategoryId { get; }

        public CategoryDeletedEvent(Guid categoryId)
        {
            CategoryId = categoryId;
        }
    }
}
