using PC212206.U202416903.Clerky.Platform.Shared.Domain.Model.Events;
using Cortex.Mediator.Notifications;

namespace PC212206.U202416903.Clerky.Platform.Shared.Application.Internal.EventHandlers;

public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
}