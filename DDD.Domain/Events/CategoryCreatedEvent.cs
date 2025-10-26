using DDD.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.Domain.Events
{
    public class CategoryCreatedEvent : INotification
    {
        public Category Category { get; }

        public CategoryCreatedEvent(Category category)
        {
            Category = category;
        }
    }
}
