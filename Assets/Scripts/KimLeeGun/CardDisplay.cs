using UnityEngine;
using UnityEngine.UI;
using TMPro; // TextMeshPro 사용 시

public class CardDisplay : MonoBehaviour
{
    public CardData cardData; // 적용할 데이터 파일

    public TextMeshProUGUI nameText;
    public TextMeshProUGUI powerText;
    public Image cardImage;
    public Image backgroundFrame; // 속성에 따라 배경색을 바꿀 경우

    void Start()
    {
        if (cardData != null)
        {
            ApplyCardData();
        }
    }

    void ApplyCardData()
    {
        nameText.text = cardData.cardName;
        powerText.text = cardData.power.ToString();
        cardImage.sprite = cardData.cardImage;

        // 속성에 따라 색상을 다르게 설정하는 예시
        switch (cardData.element)
        {
            case CardData.ElementType.Fire: backgroundFrame.color = Color.red; break;
            case CardData.ElementType.Water: backgroundFrame.color = Color.blue; break;
            case CardData.ElementType.Earth: backgroundFrame.color = Color.green; break;
            case CardData.ElementType.Air: backgroundFrame.color = Color.gray; break;
            case CardData.ElementType.Light: backgroundFrame.color = Color.yellow; break;
        }
    }
}