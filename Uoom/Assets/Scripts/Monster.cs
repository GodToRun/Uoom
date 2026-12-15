using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Monster : MonoBehaviour
{
    public Texture gibs;
    public bool died = false;
    public int hp = 60;
    Rigidbody rb;
    public Controller controller;
    public float tick = 50;
    public bool isFarAttack = false;
    public bool isProjectionAttack = false;
    public Projection projection;
    int frame = 0;
    public float speed = 3.5f;
    public Texture[] deathFrames;
    public Texture defaultTexture;
    Renderer monsterRenderer;
    // Start is called before the first frame update
    void Start()
    {
        monsterRenderer = GetComponent<Renderer>();
        rb = GetComponent<Rigidbody>();
    }
    public IEnumerator getDamage()
    {
        Material mat = transform.GetComponent<MeshRenderer>().material;
        mat.mainTexture = deathFrames[0];
        yield return new WaitForSeconds(0.3f);
        mat.mainTexture = defaultTexture;
    }
    IEnumerator dieAnimation()
    {
        Material mat = transform.GetComponent<MeshRenderer>().material;
        for (int i = 0; i < deathFrames.Length; i++)
        {
            mat.mainTexture = deathFrames[i];
            yield return new WaitForSeconds(0.15f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (hp < 1 && !died)
        {
            StartCoroutine(dieAnimation());
            Destroy(GetComponent<Collider>());
            died = true;
        }
        if (!died && Vector3.Distance(transform.position, controller.transform.position) < 35)
            rb.MovePosition(rb.position + transform.forward * speed * Time.deltaTime);
    }
    private void FixedUpdate()
    {
        if (!isFarAttack && !isProjectionAttack)
        {
            if (!died && Vector3.Distance(transform.position, controller.transform.position) < 10 && !isFarAttack)
            {
                tick++;
            }
            if (tick > 80 && !died)
            {
                tick = 0;
                StartCoroutine(controller.Damage(20));
            }
        }
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;
        bool isRaycast = Physics.Raycast(ray, out hit, 50);
        if (isFarAttack && !died)
        {
            if (isRaycast)
            {
                if (hit.transform.gameObject == controller.gameObject)
                    tick += 0.8f;
            }
            else
            {
                tick = 0;
            }
            if (tick > 80 && !died)
            {
                tick = 0;
                StartCoroutine(controller.Damage(20));
            }

        }
        if (isProjectionAttack && !died && isRaycast)
        {
            tick += 0.6f;
            if (tick > 80)
            {
                tick = 0;
                GameObject Proj = Instantiate(projection.gameObject, transform.position + transform.forward / 2, Quaternion.identity);
                Proj.SetActive(true);
                Projection compo = Proj.GetComponent<Projection>();
                compo.dir = transform.forward;
            }
        }
    }
}
