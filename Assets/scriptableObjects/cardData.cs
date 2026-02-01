using UnityEngine;

[CreateAssetMenu(fileName = "New Card Data", menuName = "Card Data")]
public class cardData : ScriptableObject
{
    public string nombre;
    public string palo;
    public int número;
    public int puntuación;
    public Sprite reverso;
    public Sprite anverso;

    public void setcardData(string palo, int número, int puntuación)
    {
        this.palo = palo;
        this.número = número;
        this.puntuación = puntuación;
    }

    //Constructor casero que devuelve los datos necesarios para crear un objeto cardData
    public static cardData CreateInstance(string palo, int número, int puntuación)
    {
        //si no me equivoco, crea una instancia de cardData, se le establecen los valores de los parametros y los devuelve para que los tome el objeto y se construye
        var data = ScriptableObject.CreateInstance<cardData>();
        data.setcardData(palo, número, puntuación);
        return data;
    }

    public void Mostrar_info()
    {
        Debug.Log(palo);
        Debug.Log(número);
        Debug.Log(puntuación);
        Debug.Log(anverso.name);
    }
}
