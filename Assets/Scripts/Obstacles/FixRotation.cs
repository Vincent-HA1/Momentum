using UnityEngine;

public class FixRotation : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        KeepRotationTheSame();
    }


    /// <summary>
    /// Sets the object to have no rotation
    /// </summary>
    private void KeepRotationTheSame()
    {
        transform.rotation = Quaternion.identity;
    }
}
