using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class LaunchSys : MonoBehaviour

{

    public enum BallType
    {
        BallA,
        BallB,
        BallC
    };
    public GameObject PrefabA;
    public GameObject PrefabB;
    public GameObject PrefabC;
    
    //private GameManager  gameManager;


   
    
    void Start()
    {
        
        
 
            
            SpawnRandomBall();
        

        //gameManager = FindObjectOfType<GameManager>();
       
    }

    
 public void SpawnRandomBall()
    {
        BallType randomType = (BallType)Random.Range(0, 3);
        GameObject selectedPrefab = null;

        if (randomType == BallType.BallA)
        {
            selectedPrefab = PrefabA;
        }
        else if (randomType == BallType.BallB)
        {
            selectedPrefab = PrefabB;
        }
        else if (randomType == BallType.BallC)
        {
            selectedPrefab = PrefabC;
        }

        if (selectedPrefab == null)
        {
            return;
        }
        GameObject ball = Instantiate(selectedPrefab, transform.position, Quaternion.identity);
        BallBehav ballScript = ball.GetComponent<BallBehav>();
        ballScript.launchSys = this;



    }

 

        
 
}
