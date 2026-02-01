using UnityEngine;

public class Carta {

    public string nombre;
    public string palo;
    public int número;
    public int puntuación;
    public Sprite reverso;
    public Sprite anverso;

    private readonly cardData data;

    public Carta (cardData Carddata)
    {
        data = Carddata;
        nombre = data.nombre;
        palo = data.palo;
        número = data.número;
        puntuación = data.puntuación;
        reverso = data.reverso;
        anverso = data.anverso;
    } 

    public void mostrar_info()
    {
        Debug.Log(nombre);
        Debug.Log(palo);
        Debug.Log(número);
        Debug.Log(puntuación);
        Debug.Log(anverso.name);
    }
}
