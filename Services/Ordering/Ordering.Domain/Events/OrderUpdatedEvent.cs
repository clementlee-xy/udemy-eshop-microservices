using Ordering.Domain.Abstractions;
using Ordering.Domain.Models;

namespace Ordering.Domain.Events
{
    namespace Ordering.Domain.Events
    {
        public record OrderUpdatedEvent(Order order) : IDomainEvent;
    }

}
