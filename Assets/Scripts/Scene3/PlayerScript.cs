using Unity.VisualScripting;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public float speed = 5f;
    Vector3 startPos;
    Vector3 enemyDir;
    public Transform childCube;
    public Transform enemy;
    public float playerDotEnemyDir = 0;
    void Start()
    {
        startPos = transform.position;

        childCube.position = transform.position + transform.forward;
    }

    void Update()
    {
        float moveZ = 0f;
        if (Input.GetKey(KeyCode.W)) moveZ += 1f;
        if (Input.GetKey(KeyCode.S)) moveZ -= 1f;

        transform.Translate(transform.forward * moveZ * speed * Time.deltaTime, Space.World);

        //Vector3 move = new Vector3(0, 0, moveZ) * speed * Time.deltaTime;
        //transform.Translate(move, Space.World);     // this updates the position of the Player

        enemyDir = (enemy.position - transform.position).normalized;

        playerDotEnemyDir = Vector3.Dot(transform.forward, enemyDir);

        //Debug.Log("EnemyDir: " + enemyDir);
    }
}