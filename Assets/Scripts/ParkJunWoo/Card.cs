using UnityEngine;

public class Card : MonoBehaviour
{
    [SerializeField] private GameObject[] cards;
    private int elemental;
    private int cost;
    
    
    void StartDraw()
    {
        for (int i = 0; i < 5; i++)
        {
            DrawCard();
        }
    }

    public void DrawCard()
    {
        int index = Random.Range(0, cards.Length);
        int index2 = Random.Range(0, 5);
        int index3 = Random.Range(1, 5);
        
        //todo: 넘기기
    }

}
