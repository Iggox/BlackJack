using UnityEngine;
using UnityEngine.EventSystems;

public class cardDataManager : MonoBehaviour
{
    public Carta Carta;


    public void MostrarCarta()
    {
        Carta.mostrar_info();
    }

    //Testeo
    //bool anverso = false;
    //private void OnMouseDown()
    //{
    //    Carta.mostrar_info();
    //    if (anverso == false)
    //    {
    //        GetComponent<SpriteRenderer>().sprite = Carta.anverso;
    //        anverso = true;
    //    }
    //    else if (anverso == true)
    //    {
    //        GetComponent<SpriteRenderer>().sprite = Carta.reverso;
    //        anverso = false;
    //    }
    //}
}
