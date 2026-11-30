using UnityEngine;

public class CircleEffect : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        transform.Rotate(Vector3.up * 180 *  Time.deltaTime);
    }
}
