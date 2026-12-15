using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    public Controller controller;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    IEnumerator open()
    {
        for (int i = 0; i < 100; i++)
        {
            transform.Translate(0, 0.13f, 0);
            yield return new WaitForSeconds(0.03f);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == controller.gameObject)
        {
            StartCoroutine(open());
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
