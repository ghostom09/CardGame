using System;
using UnityEngine;

public class CardSpawner : MonoBehaviour
{
    public GameObject[] cards = new GameObject[5];
    public Vector3 usePosition;

    public void gameStart(GameObject card, int number)
    {
        // Instantiate()
    }
    
    public void UseCard(Vector3 position)
    {
        usePosition = position;
    }
    
    public void SpawnCard(GameObject card, int number)
    {
        switch (card)
        {
            // case 0:
            //     Instantiate(fire, usePosition, Quaternion.identity);
            //     break;
            // case 1:
            //     Instantiate(Water, usePosition, Quaternion.identity);
            //     break;
            // case 2:
            //     Instantiate(ice, usePosition, Quaternion.identity);
            //     break;
            // case 3:
            //     Instantiate(flower, usePosition, Quaternion.identity);
            //     break;
            // case 4:
            //     Instantiate(wind, usePosition, Quaternion.identity);
            //     break;
        }
    }
}
