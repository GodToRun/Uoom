using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum Gun
{
    MK28, PISTOL30
}
public class Controller : MonoBehaviour
{
    public Gun currentGun = Gun.MK28;
    Rigidbody rb;
    private float y;
    Vector3 rotateValue;
    public float moveSpeed = 5.0f;
    double si = 0;
    public GameObject gunOffset;
    public Texture gun;
    public Texture gun_shot;
    public Texture gun_pistol;
    public Texture gun_pistol_shot;
    public UnityEngine.UI.RawImage gunImg;
    public UnityEngine.UI.Image ammoBar;
    public UnityEngine.UI.Image healthBar;
    public UnityEngine.UI.Image damagedPanel;
    public int ammo = 40;
    public int hp = 100;
    // Start is called before the first frame update
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        rb = GetComponent<Rigidbody>();
    }
    public IEnumerator Damage(int damage)
    {
        hp -= damage;
        damagedPanel.color = new Color(1, 0, 0, 0.8f);
        for (int i = 0; i < 80; i++)
        {
            damagedPanel.color -= new Color(0, 0, 0, 0.012f);
            yield return new WaitForSeconds(0.015f);
        }
        damagedPanel.color = new Color(0, 0, 0, 0);

    }
    public Texture getGunTexture()
    {
        if (currentGun == Gun.MK28)
        {
            return gun;
        }
        else if (currentGun == Gun.PISTOL30)
        {
            return gun_pistol;
        }
        return null;
    }
    Texture getGunShotTexture()
    {
        if (currentGun == Gun.MK28)
        {
            return gun_shot;
        }
        else if (currentGun == Gun.PISTOL30)
        {
            return gun_pistol_shot;
        }
        return null;
    }
    IEnumerator bang()
    {
        gunImg.texture = getGunShotTexture();
        gunOffset.transform.Translate(0, 40, 0);
        for (int i = 0; i < 4; i++)
        {
            yield return new WaitForSeconds(0.05f);
            gunOffset.transform.Translate(0, -10, 0);
        }
        gunImg.texture = getGunTexture();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Stair"))
        {
            transform.Translate(0, collision.transform.localScale.y * 2, 0);
        }
    }
    private void FixedUpdate()
    {
        if (Input.anyKey)
        {
            Camera.main.transform.localPosition = new Vector3(0, Mathf.Sin((float)si * Mathf.Deg2Rad) / 3, 0);
            gunImg.transform.localPosition = new Vector3(Mathf.Sin((float)si / 2 * Mathf.Deg2Rad) * 15, Mathf.Sin((float)si * Mathf.Deg2Rad) * 5, 0);
            si += 10.6;
        }
        else
        {
            si /= 10.1f;
            Camera.main.transform.localPosition /= 1.004f;
            gunImg.transform.localPosition /= 1.005f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        ammoBar.fillAmount = (float)ammo / 40f;
        healthBar.fillAmount = (float)hp / 100f;
        y = Input.GetAxis("Mouse X");
        rotateValue = new Vector3(0, y * -1, 0);
        transform.eulerAngles = transform.eulerAngles - rotateValue;
            
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Input.GetMouseButtonDown(0) && ammo > 0)
        {
            ammo--;
            StartCoroutine(bang());
        }
        if (Physics.Raycast(ray, out hit, 100))
        {
            Monster mon = hit.transform.GetComponent<Monster>();
            if (mon)
            {
                if (Input.GetMouseButtonDown(0) && ammo > 0)
                {
                    int hpval = 110 - (int)Vector3.Distance(transform.position, hit.transform.position);
                    hit.transform.GetComponent<Monster>().hp -= hpval;
                    if (hit.transform.GetComponent<Monster>().hp > 0)
                    {
                        StartCoroutine(hit.transform.GetComponent<Monster>().getDamage());
                    }
                }
                
            }
            
        }
        if (Input.anyKey)
        {
            if (Input.GetKey(KeyCode.W))
            {
                //rb.AddForce(transform.forward * moveSpeed * Time.deltaTime, ForceMode.Impulse);
                rb.velocity += transform.forward * moveSpeed * Time.deltaTime * 6f;
            }
            if (Input.GetKey(KeyCode.S))
            {
                rb.velocity += -transform.forward * moveSpeed * Time.deltaTime * 6f;
            }
            if (Input.GetKey(KeyCode.A))
            {
                rb.velocity += -transform.right * moveSpeed * Time.deltaTime * 6f;
            }
            if (Input.GetKey(KeyCode.D))
            {
                rb.velocity += transform.right * moveSpeed * Time.deltaTime * 6f;
            }
            
        }
        
    }
}
