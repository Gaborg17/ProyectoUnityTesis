using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerUIManager : MonoBehaviour
{
    [Header("PlayerHealth")]
    [SerializeField] private Slider healthBar;


    [Header("Allies")]
    [SerializeField] private Image[] ally;
    [SerializeField] private Sprite locked;
    [SerializeField] private Sprite Death;
    [SerializeField] private Sprite empty;


    [Header("GameOver")]
    [SerializeField] private GameObject GameOverPanel;
    [SerializeField] private GameObject GameCompletedPanel;

    
    private void Start()
    {
        GameManager.Instance.UpdatePlayerHealth += HealthUpdate;
        GameManager.Instance.Allies += AlliesUpdate;
        GameManager.Instance.GameOver += GameOver;
        GameManager.Instance.OnEndgame += OnGameCompleted;
        GameManager.Instance.TripulationLimit += AlliesUpdate;


        AlliesUpdate();
    }
    private void OnEnable()
    {
        if(GameManager.Instance != null)
        {
            GameManager.Instance.UpdatePlayerHealth += HealthUpdate;
            GameManager.Instance.Allies += AlliesUpdate;
            GameManager.Instance.GameOver += GameOver;
            GameManager.Instance.OnEndgame += OnGameCompleted;
            GameManager.Instance.TripulationLimit += AlliesUpdate;



        }
    }
    private void OnDisable()
    {
        GameManager.Instance.UpdatePlayerHealth -= HealthUpdate;
        GameManager.Instance.Allies -= AlliesUpdate;
        GameManager.Instance.GameOver -= GameOver;
        GameManager.Instance.OnEndgame -= OnGameCompleted;
        GameManager.Instance.TripulationLimit -= AlliesUpdate;

    }

    private void OnDestroy()
    {
        GameManager.Instance.UpdatePlayerHealth -= HealthUpdate;
        GameManager.Instance.Allies -= AlliesUpdate;
        GameManager.Instance.GameOver -= GameOver;
        GameManager.Instance.OnEndgame -= OnGameCompleted;
        GameManager.Instance.TripulationLimit -= AlliesUpdate;


    }




    private void HealthUpdate(int newHealth)
    {
        healthBar.value = newHealth;
    }


    private void AlliesUpdate()
    {
        for(int i = 0; i < 4; i++)
        {
            if (GameManager.Instance.allies[i] != null)
            {
                ally[i].sprite = GameManager.Instance.allies[i].ally_Icon;
            }
            else if(GameManager.Instance.maxAllies > i)
            {
                ally[i].sprite = empty;
            }
            else
            {
                ally[i].sprite = locked;
            }
        }
    }

    public void GameOver()
    {
        GameOverPanel.SetActive(true);
    }

    public void OnGameCompleted()
    {
        GameCompletedPanel.SetActive(true);
    }

    public void ExitToMenu()
    {
        SceneManager.LoadScene("MapaIslas");
    }
}
