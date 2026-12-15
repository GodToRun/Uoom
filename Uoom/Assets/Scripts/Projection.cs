using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projection : MonoBehaviour
{
    Rigidbody rb;
    public Vector3 dir;
    public Controller controller;
    public int projectionDamage = 20;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rb.MovePosition(transform.position + dir * 0.8f);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject == controller.gameObject)
            controller.Damage(projectionDamage);
        Destroy(gameObject);
    }
}
