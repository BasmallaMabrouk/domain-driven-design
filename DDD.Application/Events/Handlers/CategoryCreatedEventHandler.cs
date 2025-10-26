using DDD.Application.Common.interfaces;
using DDD.Domain.Events;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.Application.Events.Handlers
{
    public class CategoryCreatedEventHandler : INotificationHandler<CategoryCreatedEvent>
    {
        private readonly IApplicationDbContext _context;
        private readonly ILogger<CategoryCreatedEventHandler> _logger;

        public CategoryCreatedEventHandler(IApplicationDbContext context, ILogger<CategoryCreatedEventHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task Handle(CategoryCreatedEvent notification, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Category created: {CategoryName} (ID: {CategoryId})",
                notification.Category.Name, notification.Category.Id);

            await Task.CompletedTask;
        }
    }}
