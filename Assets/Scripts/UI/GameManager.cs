using UnityEngine;
using TMPro; 

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int enemyKillCount = 0; 
    public TextMeshProUGUI killCountText; 
    private const string KILL_COUNT_KEY = "EnemyKillCount"; 

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject); 
        }

        LoadKillCount();
    }

    public void AddKillCount()
    {
        enemyKillCount++;
        UpdateKillCountUI(); 
        SaveKillCount();
    }

    void LoadKillCount()
    {
        enemyKillCount = PlayerPrefs.GetInt(KILL_COUNT_KEY, 0);
        UpdateKillCountUI(); 
        Debug.Log("킬 수: " + enemyKillCount);
    }

    void SaveKillCount()
    {
        PlayerPrefs.SetInt(KILL_COUNT_KEY, enemyKillCount);
        PlayerPrefs.Save(); 
        Debug.Log("저장된 킬 수: " + enemyKillCount);
    }

    void UpdateKillCountUI()
    {
        if (killCountText != null)
        {
            killCountText.text = "Kill: " + enemyKillCount.ToString();
        }
    }

    
}