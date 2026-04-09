using UnityEngine;

public class Zombie : MonoBehaviour
{
    public int vida = 4;
    public float velocidad = 1f;
    public LayerMask layerPlanta;

    public float cadencia = 1f;
    float cadAux = 0f;

    void Update()
    {
        Debug.DrawRay(transform.position, Vector3.left * 0.5f, Color.red);

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector3.left, 0.5f, layerPlanta);

        if (hit.collider != null)
        {
            cadAux += Time.deltaTime;

            if (cadAux >= cadencia)
            {
                cadAux = 0f;
                hit.collider.SendMessage("Morder");
            }
        }
        else
        {
            cadAux = 0f;
            transform.position += Vector3.left * velocidad * Time.deltaTime;
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Guisante"))
        {
            Guisante g = col.GetComponent<Guisante>();

            if (g != null)
                vida -= g.daño;
            else
                vida--;

            Destroy(col.gameObject);

            if (vida <= 0)
                Destroy(gameObject);
        }

        if (col.CompareTag("FailState"))
        {
            Destroy(gameObject);
            Debug.Log("Has perdido");
        }
    }
}