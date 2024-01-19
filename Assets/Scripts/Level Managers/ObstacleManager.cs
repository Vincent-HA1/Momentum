using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject AllObstacles;

    private List<ImpermanentObstacles> impermanentObstacles; 
    // Start is called before the first frame update
    void Start()
    {
        GetAllImpermanentObstacles();

    }

    /// <summary>
    /// Gets all the impermanent obstacles under the AllObstacles game object
    /// </summary>
    private void GetAllImpermanentObstacles()
    {
        impermanentObstacles = new List<ImpermanentObstacles>();
        foreach (ImpermanentObstacles obstacle in AllObstacles.GetComponentsInChildren<ImpermanentObstacles>())
        {
            impermanentObstacles.Add(obstacle);
        }
    }

    /// <summary>
    /// Run Reset function on every obstacle
    /// </summary>
    public void ResetAllObstacles()
    {
        impermanentObstacles.ForEach(obstacle => obstacle.Reset());
    }
}
