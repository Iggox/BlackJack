using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Jugador
{
    public static GameObject puntuacionJugador;
    public static int puntuaciónMano;
    private static int auxiliar;
    public static List<GameObject> manoJugador = new List<GameObject>();

    public static void Coger_carta(GameObject carta)
    {
        manoJugador.Add(carta);
        Puntuar();
    }

    public static void Puntuar()
    {
        auxiliar = 0;
        foreach (GameObject item in manoJugador)
        {
            int valor = item.GetComponent<cardDataManager>().Carta.puntuación;
            auxiliar += valor;
        }
        puntuaciónMano = auxiliar;
    }

    public static void Muestra_marcador()
    {
        puntuacionJugador.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = puntuaciónMano.ToString();
    }

    public static void cartasMano()
    {
        foreach (GameObject carta in manoJugador)
        {
            carta.GetComponent<cardDataManager>().Carta.mostrar_info();
        }

    }
}
