using Common.Messaging;

namespace GameInterface.Services.UI.Messages;

/// <summary>
/// Published when a co-op session or session attempt is torn down, whatever the cause, so UI
/// that shows a join in progress can reset.
/// </summary>
public record JoinAttemptEnded : IEvent
{
}
