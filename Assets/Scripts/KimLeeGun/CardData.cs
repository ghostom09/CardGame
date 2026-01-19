using UnityEngine;

// 에디터 메뉴에서 바로 카드를 생성할 수 있게 합니다.
[CreateAssetMenu(fileName = "New Card", menuName = "Card System/Card")]
public class CardData : ScriptableObject
{
    public string cardName;      // 카드 이름
    public int power;            // 공격력/수치
    public Sprite cardImage;     // 카드 일러스트

    // 열거형(Enum)을 사용하여 속성을 정의합니다.
    public enum ElementType { Fire, Water, Earth, Air, Light }
    public ElementType element;
}