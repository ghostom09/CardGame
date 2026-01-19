using System;
using UnityEngine;

public class CardManager : MonoBehaviour
{

    public static CardManager instance{get; private set;}

    void Awake()
    {
        instance = this;
    }

    public void WhoWin(int p1E, int p1C, int p2E, int p2C)
    {

        bool p1Win = false;
        bool p2Win = false;

        switch (p1E)
        {
            case 0: // 불🔥
                if (p2E == 3 || p2E == 2) p1Win = true; // 풀, 얼음 이김
                if (p2E == 1 || p2E == 4) p2Win = true; // 물, 바람 짐
                break;
            case 1: // 물💧
                if (p2E == 0 || p2E == 4) p1Win = true; // 불, 바람 이김
                if (p2E == 3 || p2E == 2) p2Win = true; // 풀, 얼음 짐
                break;
            case 2: // 얼음❄️
                if (p2E == 3 || p2E == 4) p1Win = true; // 풀, 바람 이김
                if (p2E == 0 || p2E == 1) p2Win = true; // 불, 물 짐
                break;
            case 3: // 풀🌿
                if (p2E == 1 || p2E == 4) p1Win = true; // 물, 바람 이김
                if (p2E == 0 || p2E == 2) p2Win = true; // 불, 얼음 짐
                break;
            case 4: // 바람🌪
                if (p2E == 0 || p2E == 2) p1Win = true; // 불, 얼음 이김
                if (p2E == 1 || p2E == 3) p2Win = true; // 물, 풀 짐
                break;
        }

        // 결과 판단
        if (p1E == p2E) // 같은 원소일 때
        {
            if (p1C > p2C)
                p1Win = true;
            else if (p1C < p2C)
                p2Win = true;
            else{}
                //todo: 무승부 함수 만들기
        }
       
    }
}
