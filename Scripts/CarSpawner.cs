using UnityEngine;

public class CarSpawner : MonoBehaviour
{
    [Header("Список 3D моделей машин")]
    public GameObject[] carPrefabs; 

    [Header("Точка появления машины")]
    public Transform spawnPoint;

    void Awake()
    {
       
        int selectedID = PlayerPrefs.GetInt("SelectedCarID", 0);

      
        if (selectedID >= 0 && selectedID < carPrefabs.Length)
        {
           
            GameObject playerCar = Instantiate(carPrefabs[selectedID], spawnPoint.position, spawnPoint.rotation);
            
           
            SetupCamera(playerCar);
        }
        else
        {
            Debug.LogError("Ошибка: Выбранный ID машины не найден в списке префабов!");
        }
    }

    void SetupCamera(GameObject car)
    {
        
        var camScript = Camera.main.GetComponent<CameraFollow>();
        
        if (camScript != null) 
        {
         
            camScript.target = car.transform;
    
            camScript.carRb = car.GetComponent<Rigidbody>(); 
            
            Debug.Log("Камера успешно привязана к машине!");
        }
        else
        {
            Debug.LogError("Скрипт CameraFollow не найден на Main Camera!");
        }
    }
}