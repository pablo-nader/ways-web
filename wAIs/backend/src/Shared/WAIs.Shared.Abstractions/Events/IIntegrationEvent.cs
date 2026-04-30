using MediatR;

namespace WAIs.Shared.Abstractions.Events;

/// <summary>
/// Marker interface for events published across module boundaries.
/// Modules MUST only depend on integration events, never on each other's
/// internal types.
/// </summary>
public interface IIntegrationEvent : INotification
{
}
