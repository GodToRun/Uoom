using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Item : MonoBehaviour
{
    public Controller controller;
    float initialY;
    float i = 0;
    private void Start()
    {
        initialY = transform.position.y;
    }
    public abstract void OnActive();
    public void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject == controller.gameObject)
        {
            OnActive();
            Destroy(gameObject);
        }
    }
    private void FixedUpdate()
    {
        transform.position = new Vector3(transform.position.x, initialY + Mathf.Sin(i) * 0.8f, transform.position.z);
        i += 0.3f;
    }
}
