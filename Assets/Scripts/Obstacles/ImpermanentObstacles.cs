using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Interface for all Obstacles which need to reset their state in some way
/// </summary>
public interface ImpermanentObstacles
{
    public void Reset();
}
