using UnityEngine;
using System.Collections;

public class Girasol : MonoBehaviour
{
    public float frecuenciaDeSoles = 5f;
    public GameObject sol;

    IEnumerator Start()
    {
        while (true)
        {
            yield return new WaitForSeconds(frecuenciaDeSoles);

            Vector3 posicion = transform.position
                + Vector3.up * Random.Range(0f, 1f)
                + Vector3.right * Random.Range(-1f, 1f);

            GameObject go = Instantiate(sol, posicion, Quaternion.identity);
            Destroy(go, 10f);
        }
    }
}