// Optional interface: explains why an otherwise eligible interaction is blocked.
// Empty string means the target should not offer a blocked-interaction prompt.
public interface IInteractionBlockReason
{
    string GetBlockReason(PlayerInteractor interactor);
}
