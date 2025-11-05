using Unity.VisualScripting;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] float amplitude = 1f;
    [SerializeField] float frequency = 1f;
    [SerializeField] Vector3 direction = Vector3.zero; // movement direction

    private Vector3 startPos;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float Sine = Mathf.Sin(Time.time * frequency) * amplitude;
        transform.position = startPos + direction * Sine;
    }
}

//This scene will demonstrate Vector Addition 

//Write the code in such a way that you can choose the movement axis in the inspector.
//Add 2 cubes to the scene, and attach the script to each.
