using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class LaunchSys : MonoBehaviour

{

    public enum BallType
    {
        BallA,
        BallB,
        BallC,
        BallD
    };
    public GameObject PrefabA;
    public GameObject PrefabB;
    public GameObject PrefabC;
    public GameObject PrefabD;
    //private GameManager  gameManager;


   
    
    void Start()
    {
        
        
 
            
            SpawnRandomBall();
        

        //gameManager = FindObjectOfType<GameManager>();
       
    }

    
 public void SpawnRandomBall()
    {
        BallType randomType = (BallType)Random.Range(0, 4);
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
        else if (randomType == BallType.BallD)
        {
            selectedPrefab = PrefabD;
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
