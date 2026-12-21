namespace NeonFrontier.Vehicle
{
    public interface IVehicleInput
    {
        float Throttle { get; }
        float Brake { get; }
        float Steering { get; }
        bool Handbrake { get; }
    }
}
