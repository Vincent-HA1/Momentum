/// <summary>
/// Interface for all Obstacles which need to reset their state in some way
/// </summary>
public interface ImpermanentObstacles
{
    /// <summary>
    /// Reset state of the obstacle
    /// </summary>
    public void Reset();
}
