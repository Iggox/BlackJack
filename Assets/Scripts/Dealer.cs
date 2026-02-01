using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Dealer
{
    public static GameObject puntuacionDealer;
    public static int puntuaciónCartasDealer;
    private static int auxiliar;
    public static List<GameObject> manoDealer = new List<GameObject>();

    public static void Coger_carta(GameObject carta)
    {
        manoDealer.Add(carta);
        Puntuar();
    }

    public static void Puntuar()
    {
        auxiliar = 0;
        foreach (GameObject item in manoDealer)
        {
            int valor = item.GetComponent<cardDataManager>().Carta.puntuación;
            auxiliar += valor;
        }
        puntuaciónCartasDealer = auxiliar;
    }

    public static void Muestra_marcador()
    {
        puntuacionDealer.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = puntuaciónCartasDealer.ToString();
    }

    public static void cartasMano()
    {
        foreach (GameObject carta in manoDealer)
        {
            carta.GetComponent<cardDataManager>().Carta.mostrar_info();
        }

    }
}
