using System;
using Unity.VisualScripting;
using UnityEngine;

public class ScalarPosition : MonoBehaviour
{
    [SerializeField] int step = 1;
    public int scalar = 1;
    Vector3 startPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W)) scalar += step; //GetKeyDown only checks once unstead of while held

        if (Input.GetKeyDown(KeyCode.S)) scalar -= step;

        transform.position = startPos * scalar;
    }
}

//Each frame, set the gameObject's position to be its startPos multiplied by the scalar. 
