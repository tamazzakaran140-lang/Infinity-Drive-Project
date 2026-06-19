using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement; 

public class CarSelector : MonoBehaviour
{
    public Image carImage;
    public TMP_Text carNameText;

    public Sprite[] carSprites;
    public string[] carNames;

    private int currentIndex = 0;

    void Start()
    {
        UpdateCar();
    }

    
    public void NextCar() { currentIndex++; if(currentIndex >= carSprites.Length) currentIndex = 0; UpdateCar(); }
    public void PreviousCar() { currentIndex--; if(currentIndex < 0) currentIndex = carSprites.Length - 1; UpdateCar(); }

    void UpdateCar()
    {
        carImage.sprite = carSprites[currentIndex];
        carNameText.text = carNames[currentIndex];
    }


    public void StartRace()
    {
      
        PlayerPrefs.SetInt("SelectedCarID", currentIndex);
        PlayerPrefs.Save();

     
        SceneManager.LoadScene("Road"); 
    }
}