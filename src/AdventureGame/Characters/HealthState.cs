namespace AdventureGame;

/// <summary>Estado de salud del jugador mientras está vivo.</summary>
public enum HealthState
{
    Healthy,
    Wounded
}

public static class HealthStateExtensions
{
    public static string ToSpanish(this HealthState state) => state == HealthState.Healthy ? "Sano" : "Herido";
}
