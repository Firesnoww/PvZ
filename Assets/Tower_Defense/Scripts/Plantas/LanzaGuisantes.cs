using System.Collections;
using UnityEngine;

public class LanzaGuisantes : MonoBehaviour
{
    public float cadencia = 3f;
    public GameObject guisante;
    public Transform cañon;
    public LayerMask layerZombie;

    IEnumerator Start()
    {
        while (true)
        {
            yield return new WaitForSeconds(cadencia);

            RaycastHit2D hit = Physics2D.Raycast(cañon.position, Vector3.right, 12f, layerZombie);

            if (hit.collider != null)
            {
                GameObject go = Instantiate(guisante, cañon.position, Quaternion.identity);
                Destroy(go, 10f);
            }
        }
    }
}