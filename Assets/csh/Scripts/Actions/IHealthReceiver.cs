public interface IHealthReceiver
{
    // Return true only if health was actually restored.
    bool TryHeal(float amount);
}
