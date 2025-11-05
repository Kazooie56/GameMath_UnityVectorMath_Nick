using UnityEngine;

public class SecondScript : MonoBehaviour
{
    public Transform Cube;
    public Transform Cube2;

    void Update()
    {
        transform.position = Cube.position + Cube2.position;
    }
}
