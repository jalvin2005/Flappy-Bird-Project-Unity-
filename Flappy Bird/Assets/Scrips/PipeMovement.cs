using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeMovement : MonoBehaviour
{
    public float speed = 2f;
    public float destroyX = -10f;

    void Update()
    {
        // Gerakkan pipa ke kiri
        transform.position += Vector3.left * speed * Time.deltaTime;

        // Hancurkan pipa jika sudah melewati batas kiri
        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }
}
