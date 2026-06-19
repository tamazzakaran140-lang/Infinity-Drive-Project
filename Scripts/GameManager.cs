using UnityEngine;
using UnityEngine.UI; 
using TMPro;       
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("Настройки времени")]
    public float timeToFinish = 60f; // 1 минута на заезд
    private float currentTime;
    private bool isRacing = false;

    [Header("UI Элементы")]
    public TMP_Text timerText;     
    public TMP_Text countdownText; 
    public GameObject gameOverPanel;
    public GameObject victoryPanel;

    private GameObject playerCar;

    void Start()
    {
        currentTime = timeToFinish;
        gameOverPanel.SetActive(false);
        if(victoryPanel) victoryPanel.SetActive(false);
        
        StartCoroutine(StartCountdown());
    }

    IEnumerator StartCountdown()
    {
        yield return new WaitForSeconds(0.1f); 
        playerCar = GameObject.FindGameObjectWithTag("Player");

        SetCarControl(false);

        float count = 3f;
        while (count > 0)
        {
            countdownText.text = count.ToString("0");
            yield return new WaitForSeconds(1f);
            count--;
        }

        countdownText.text = "GO!";
        yield return new WaitForSeconds(1f);
        countdownText.gameObject.SetActive(false);

        
        SetCarControl(true);
        isRacing = true;
    }

    void Update()
    {
        if (isRacing)
        {
            currentTime -= Time.deltaTime;
            UpdateTimerUI();

            if (currentTime <= 0)
            {
                EndGame(false); 
            }
        }
    }

    void UpdateTimerUI()
    {
       
        int minutes = Mathf.FloorToInt(currentTime / 60F);
        int seconds = Mathf.FloorToInt(currentTime % 60F);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        
        if (currentTime <= 10f) timerText.color = Color.red;
    }

    void SetCarControl(bool state)
    {
        if (playerCar != null)
        {
           
            var controller = playerCar.GetComponent<CarController>(); 
            if (controller != null) controller.enabled = state;

            
            if (state == false)
            {
                var rb = playerCar.GetComponent<Rigidbody>();
                if (rb) rb.linearVelocity = Vector3.zero;
            }
        }
    }

    public void EndGame(bool win)
    {
        isRacing = false;
        Time.timeScale = 0f;

        if (win)
        {
            if(victoryPanel) victoryPanel.SetActive(true);
            else Debug.Log("Победа!");
        }
        else
        {
            gameOverPanel.SetActive(true);
        }
    }

    
    public void Restart() { Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
    public void ExitToMenu() { Time.timeScale = 1f; SceneManager.LoadScene("MainMenu"); }
}