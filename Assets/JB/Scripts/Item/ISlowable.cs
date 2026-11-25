public interface ISlowable
{
    void ApplySlow(object source, float multiplier);
    void RemoveSlow(object source);
}