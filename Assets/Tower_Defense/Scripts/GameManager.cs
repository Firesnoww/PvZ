using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public List<Plantas> plantasAUsar;

    public Transform deck;
    public GameObject prefabCarta;

    public Text txtSoles;

    int soles = 200;
    int plantaAUsar = 0;

    void Start()
    {
        ActualizarSoles(0);

        for (int i = 0; i < plantasAUsar.Count; i++)
        {
            GameObject go = Instantiate(prefabCarta, deck);
            go.transform.localScale = Vector3.one;

            Image img = go.GetComponent<Image>();
            if (img != null)
                img.sprite = plantasAUsar[i].cartaAsignada;

            Button bot = go.GetComponent<Button>();
            if (bot != null)
            {
                bot.onClick.RemoveAllListeners();
                int indice = i;
                bot.onClick.AddListener(() => { plantaAUsar = indice; });
            }
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray r = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(r.origin, r.direction);

            if (hit.collider != null)
            {
                if (hit.collider.CompareTag("Cuadricula"))
                {
                    CrearPlanta(plantaAUsar, hit.collider.transform);
                }
                else if (hit.collider.CompareTag("Sol"))
                {
                    ActualizarSoles(50);
                    Destroy(hit.collider.gameObject);
                }
            }
        }
    }

    void CrearPlanta(int numero, Transform t)
    {
        if (numero < 0 || numero >= plantasAUsar.Count)
            return;

        if (plantasAUsar[numero].precioSoles > soles)
            return;

        if (t.childCount != 0)
            return;

        GameObject g = Instantiate(plantasAUsar[numero].gameObject, t.position, Quaternion.identity);
        g.transform.SetParent(t);

        ActualizarSoles(-plantasAUsar[numero].precioSoles);
    }

    public void ActualizarSoles(int cantidad)
    {
        soles += cantidad;

        if (txtSoles != null)
            txtSoles.text = soles.ToString();
    }
}