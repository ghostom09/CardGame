using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int me;
    public int you;

    public static GameManager instance
    {
        get
        {
            if (null == instance)
            {
                return null;
            }
            return instance;
        }
    }
    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else Destroy(gameObject);
    }

    public void Win(bool Iam)
    {
        if (Iam)
        {
            me++;
            if (me == 3)
            {
                Debug.Log("Iam Win!");
                Time.timeScale = 0;
            }
        }
        else
        {
            you++;
            if (you == 3)
            {
                Debug.Log("You Win!");
                Time.timeScale = 0;
            }
        }
    }

    public void same()
    {
        
    }
    
    
}
