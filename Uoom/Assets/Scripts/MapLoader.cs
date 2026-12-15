using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapLoader : MonoBehaviour
{
    public Texture2D mapTex;
    public Mesh cubeMesh;
    public MeshFilter meshFilter;
    public GameObject mon1;
    public GameObject mon2;
    public GameObject mon3;
    public AmmoItem ammoItem;
    public ArmorItem armorItem;
    // Start is called before the first frame update
    void Start()
    {
        CombineInstance[] combine = new CombineInstance[mapTex.width * mapTex.height];
        int i = 0;
        for (int x = 0; x < mapTex.width; x++)
        {
            for (int y = 0; y < mapTex.height; y++)
            {
                Color col = mapTex.GetPixel(x, y);
                if (col.r == 1.0f &&
                    col.g == 1.0f &&
                    col.b == 1.0f)
                {
                    combine[i].mesh = cubeMesh;
                    combine[i].transform = Matrix4x4.TRS(new Vector3(x * 2, 0, y * 2), Quaternion.identity, new Vector3(2, 4, 2));
                }
                else if (col.r == 1.0f &&
                    col.g == 0.0f &&
                    col.b == 0.0f)
                {
                    GameObject monster = Instantiate(mon1, transform.position + new Vector3(x * 2, -2.1f, y * 2), Quaternion.identity);
                    monster.SetActive(true);

                }
                else if (col.r == 0.0f &&
                    col.g == 1.0f &&
                    col.b == 0.0f)
                {
                    GameObject item = Instantiate(armorItem.gameObject, transform.position + new Vector3(x * 2, -1.5f, y * 2), Quaternion.identity);
                    item.SetActive(true);
                }
                else if (col.r == 1.0f &&
                    col.g == 1.0f &&
                    col.b == 0.0f)
                {
                    GameObject item = Instantiate(ammoItem.gameObject, transform.position + new Vector3(x * 2, -1.5f, y * 2), Quaternion.identity);
                    item.SetActive(true);
                }
                else if (col.r == 0.0f &&
                    col.g == 0.0f &&
                    col.b == 1.0f)
                {
                    GameObject monster = Instantiate(mon3, transform.position + new Vector3(x * 2, -2.1f, y * 2), Quaternion.identity);
                    monster.SetActive(true);
                }
                i++;
            }
        }
        MeshCollider c = gameObject.AddComponent<MeshCollider>();
        meshFilter.mesh = new Mesh();
        meshFilter.mesh.CombineMeshes(combine);
        c.sharedMesh = meshFilter.mesh;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
