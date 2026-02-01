using System;
using System.Collections.Generic;
using DG.Tweening;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.UI;
using static cardData;
using static Jugador;
using static Dealer;
using UnityEngine.Rendering;
using System.Collections;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;
using System.Linq;
using TMPro;

public class GameManager : MonoBehaviour
{
    public List<Sprite> barjaSprites = new List<Sprite>();
    List<cardData> baraja = new List<cardData>();
    List<Carta> cartas = new List<Carta>();

    public Sprite barjaSpriteReverso;
    public int num_jugadores;
    public cardData cartaDatos;

    public GameObject prefab;
    public GameObject clon;
    private GameObject Carta;

    public GameObject hit;
    public GameObject stand;
    public GameObject reiniciar;


    private int tamañoMaximoCarta;
    public SplineContainer SplineJugador;
    public SplineContainer SplineDealer;
    private Transform spawnPoint;

    Dealer dealer;
    Jugador playerName;
    bool turnoDealer = false;
    bool runUpdate = true;
    bool finPartida = false;

    public GameObject panelResultado;
    public TMP_Text resultado;

    private void Awake()
    {
        panelResultado.SetActive(false);
        playerName = new Jugador();
        dealer = new Dealer();
        tamañoMaximoCarta = 10;
        spawnPoint = prefab.transform;
        cartaDatos = cardData.CreateInstance("cardData") as cardData;
        clon = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
        hit.GetComponent<Button>().onClick.AddListener(delegate { Repartir_Carta(playerName, SplineJugador); });
        stand.GetComponent<Button>().onClick.AddListener(TurnoDealer);
        Jugador.puntuacionJugador = GameObject.Find("PuntuaciónJugador");
        Dealer.puntuacionDealer = GameObject.Find("PuntuaciónDealer");
    }

    //establecer puntuación de AS, J, Q y K a 10
    public static int calcularPuntuación(int num)
    {
        if (num == 1)
        {
            return 11;
        }
        else if (num == 11 || num == 12 || num == 13)
        {
            return 10;

        }
        else
        {
            return num;
        }
    }

    //establecer el palo
    public static string EstablecerPalo(int num)
    {
        if (num == 0)
        {
            return "Tréboles";
        }
        else if (num == 1)
        {
            return "Diamantes";
        }
        else if (num == 2)
        {
            return "Corazones";
        }
        else if (num == 3)
        {
            return "Picas";
        }
        else
        {
            return null;
        }
    }

    public void CrearDatosCartas(cardData datosCarta)
    {
        for (int i = 0; i < 4; i++)
        {
            for (int j = 1; j < 14; j++)
            {
                datosCarta = CreateInstance(EstablecerPalo(i), j, calcularPuntuación(j));
                baraja.Add(datosCarta);
            }
        }
    }

    public void EstablecerAnversoYReverso()
    {
        for (int i = 0; i < baraja.Count; i++)
        {
            baraja[i].anverso = barjaSprites[i];
            baraja[i].reverso = barjaSpriteReverso;
        }
    }

    public void EstablecerNombre()
    {
        foreach (cardData item in baraja)
        {
            if (item.número == 1)
            {
                item.nombre = "AS de " + item.palo;

            }
            else if (item.número == 11)
            {
                item.nombre = "Sota de " + item.palo;

            }
            else if (item.número == 12)
            {
                item.nombre = "Reina de " + item.palo;

            }
            else if (item.número == 13)
            {
                item.nombre = "Rey de " + item.palo;
            } else
            {
                item.nombre = item.número + " de " + item.palo;
            }
        }
    }

    public void Inicializar_baraja(cardData datosCarta)
    {
        CrearDatosCartas(datosCarta);
        EstablecerAnversoYReverso();
        EstablecerNombre();
        foreach (cardData dataCartas in baraja)
        {
            Carta carta = new Carta(dataCartas); //metodo para crear objetos de c#
            cartas.Add(carta);
        }
    }

    public void CrearCartaAleatoria(int num)
    {
        Carta.GetComponent<cardDataManager>().Carta = cartas[num];
        Carta.GetComponent<SpriteRenderer>().sprite = cartas[num].anverso;
    }

    private void ActualizarPosicionCarta(List<GameObject> manoParticipante, SplineContainer PosicionMano)
    {
        if(manoParticipante.Count == 0) return;
        float espacioCartas = 1f / tamañoMaximoCarta;
        float posicionPrimeraCarta = 0.5f - (manoParticipante.Count - 1) * espacioCartas / 2;
        Spline Spline = PosicionMano.Spline;

        for (int i = 0; i < manoParticipante.Count; i++)
        {
            float p = posicionPrimeraCarta + i * espacioCartas;
            Vector3 posicionSpline = Spline.EvaluatePosition(p);
            Vector3 adelante = Spline.EvaluateTangent(p);
            Vector3 arriba = Spline.EvaluateUpVector(p);
            Quaternion rotacion = Quaternion.LookRotation(arriba, Vector3.Cross(arriba,adelante).normalized);
            manoParticipante[i].transform.DOMove(posicionSpline, 0.25f);
            manoParticipante[i].transform.DOLocalRotateQuaternion(rotacion, 0.25f);
            manoParticipante[i].GetComponent<SortingGroup>().sortingOrder = i;
        }
    }

    public void Repartir_Carta(Jugador jugador, SplineContainer contenedor)
    {
        if (Jugador.manoJugador.Count >= tamañoMaximoCarta) return; 
        int aleatorio = UnityEngine.Random.Range(0, cartas.Count);
        Carta = Instantiate(clon, spawnPoint.position, spawnPoint.rotation);
        CrearCartaAleatoria(aleatorio);
        Jugador.Coger_carta(Carta);
        cartas.RemoveAt(aleatorio);
        ActualizarPosicionCarta(Jugador.manoJugador, contenedor);
    }

    public void Repartir_Carta(Dealer dealer, SplineContainer contenedor)
    {
        if (Dealer.manoDealer.Count >= tamañoMaximoCarta) return;
        int aleatorio = UnityEngine.Random.Range(0, cartas.Count);
        Carta = Instantiate(clon, spawnPoint.position, spawnPoint.rotation);
        CrearCartaAleatoria(aleatorio);
        Dealer.Coger_carta(Carta);
        cartas.RemoveAt(aleatorio);
        ActualizarPosicionCarta(Dealer.manoDealer, contenedor);
    }

    public void TurnoDealer()
    {
        turnoDealer = true;
        Dealer.Puntuar();
        Dealer.Muestra_marcador();
        puntuacionDealer.SetActive(true);
    }

    IEnumerator RetrasoReparto()
    {
        yield return new WaitForSeconds(1f);
        while (Dealer.manoDealer.Count < 2)
        {
            for (int i = 0; i < 2; i++)
            {
                Repartir_Carta(playerName, SplineJugador);
                yield return new WaitForSeconds(1f);
                Repartir_Carta(dealer, SplineDealer);
                if (!turnoDealer && Dealer.manoDealer.Count == 2)
                {
                    Dealer.manoDealer[1].GetComponent<SpriteRenderer>().sprite = Dealer.manoDealer[1].GetComponent<cardDataManager>().Carta.reverso;
                }
                yield return new WaitForSeconds(1f);
            }
        }
    }
    public void CambiarValorAS(GameObject carta)
    {
        if (carta.GetComponent<cardDataManager>().Carta.nombre.Substring(0, 2) == "AS")
        {
            carta.GetComponent<cardDataManager>().Carta.puntuación = 1;
        }
    }

    public void ComprobarValorAS()
    {
        if (Jugador.puntuaciónMano > 21)
        {
            foreach (GameObject carta in Jugador.manoJugador)
            {
                CambiarValorAS(carta);
            }
        }
        if (turnoDealer)
        {
            if (Dealer.puntuaciónCartasDealer > 21)
            {
                foreach (GameObject carta in Dealer.manoDealer)
                {
                    CambiarValorAS(carta);
                    Dealer.Puntuar();
                }
            }

        }
    }

    public void ReinicarJuego()
    {
        foreach (GameObject objeto in Jugador.manoJugador.ToList()) //ToList me salvó la vida
        {
            manoJugador.Remove(objeto);
            Destroy(objeto);
        }

        foreach (GameObject objeto in Dealer.manoDealer.ToList())
        {
            manoDealer.Remove(objeto);
            Destroy(objeto);
        }

        Jugador.puntuaciónMano = 0;
        Dealer.puntuaciónCartasDealer = 0;
        turnoDealer = false;
        finPartida = false;

        habilitarInterfaz();
        StartCoroutine(RetrasoReparto());
        StartCoroutine(AccionesDealer());
        Task.Delay(4000);
        runUpdate = true;
    }

    public void habilitarInterfaz()
    {
        reiniciar.SetActive(false);
        panelResultado.SetActive(false);
        hit.SetActive(true);
        stand.SetActive(true);
        puntuacionJugador.SetActive(false);
        puntuacionDealer.SetActive(false);
    }

    public void desabilitarInterfaz()
    {
        hit.SetActive(false);
        stand.SetActive(false);
        puntuacionJugador.SetActive(false);
        puntuacionDealer.SetActive(false);
        StopAllCoroutines();
        runUpdate = false;
        Debug.Log("Interfaz deshabilitada");
        panelResultado.SetActive(true);
        reiniciar.SetActive(true);
    }
    IEnumerator AccionesDealer()
    {
        while (!reiniciar.activeSelf)
        {
            yield return new WaitForSeconds(1); //si saco este simple wait, me crashea el unity entero, qué loco
            if (turnoDealer)
            {
                yield return new WaitForSeconds(1);
                Dealer.Puntuar();
                Dealer.Muestra_marcador();
                if (Dealer.puntuaciónCartasDealer == Jugador.puntuaciónMano)
                {
                    finPartida = true;
                    Debug.Log("Empate");
                    resultado.text = "Empate";
                    desabilitarInterfaz();
                }
                else if (Dealer.puntuaciónCartasDealer <= 21 && Dealer.puntuaciónCartasDealer > Jugador.puntuaciónMano)
                {
                    finPartida = true;
                    desabilitarInterfaz();
                    Debug.Log("Ganó el Dealer");
                    resultado.text = "Perdiste";

                }
                else if (Dealer.puntuaciónCartasDealer > 21)
                {
                    finPartida = true;
                    Debug.Log("Ganó el jugador");
                    resultado.text = "Ganaste";
                    desabilitarInterfaz();
                }
                else if (!finPartida)
                {
                    Repartir_Carta(dealer, SplineDealer);
                    ComprobarValorAS();
                    Dealer.Muestra_marcador();
                }
            }
        }

    }

    void Start()
    {
        reiniciar.SetActive(false);
        Inicializar_baraja(cartaDatos);
        puntuacionDealer.SetActive(false);
        puntuacionJugador.SetActive(false);
        StartCoroutine(RetrasoReparto());
        StartCoroutine(AccionesDealer());
    }

    private void Update()
    {
        if (runUpdate == true)
        {
            if (turnoDealer && Dealer.manoDealer.Count == 2)
            {
                Dealer.manoDealer[1].GetComponent<SpriteRenderer>().sprite = Dealer.manoDealer[1].GetComponent<cardDataManager>().Carta.anverso;
                hit.SetActive(false);
                stand.SetActive(false);
            }


            if (Jugador.manoJugador.Count > 0)
            {
                puntuacionJugador.SetActive(true);
                ComprobarValorAS();
                Jugador.Puntuar();
                Jugador.Muestra_marcador();
                if (Jugador.puntuaciónMano > 21)
                {
                    Debug.Log("Perdiste");
                    resultado.text = "Perdiste";
                    desabilitarInterfaz();
                }
                if (Jugador.manoJugador.Count == 2)
                {
                    if (Jugador.puntuaciónMano == 21)
                    {
                        Debug.Log("BLACKJACK");
                        resultado.text = "BLACKJACK";
                        desabilitarInterfaz();
                    }
                }
            }
            ComprobarValorAS();
        }

    }
}
