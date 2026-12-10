using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public GameObject[] blockPrefabs;

    public int rows = 3;
    public int columns = 3;
    public float spacing = 2f;
    public float adjustment = 2f;
    public float SpaceForce = 5f;
    void Start()
    {
        GenerateGrid();
    }

    void Update()
    {
        Boooom();
    }

    void Boooom()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            string[] tags = { "Cube", "Sphere", "Capsule" ,"Hat"};

            foreach (string tag in tags)
            {
                foreach (GameObject block in GameObject.FindGameObjectsWithTag(tag))
                {
                    Rigidbody rb = block.GetComponent<Rigidbody>();
                    if (rb == null) continue;

                    Vector3[] directions =
                    {
                        Vector3.right, Vector3.left, Vector3.forward, Vector3.back
                    };

                    rb.AddForce(
                        directions[Random.Range(0, directions.Length)] * SpaceForce,
                        ForceMode.Impulse
                    );
                }
            }
        }
    }
    
    void GenerateGrid()
    {
        for (int x = 0; x < columns; x++)
        {
            for (int z = 0; z < rows; z++)
            {
                int Index = Random.Range(0, blockPrefabs.Length);
                
                Vector3 position = new Vector3(x*spacing-adjustment, 1, z*spacing-adjustment);

                Instantiate(blockPrefabs[Index],position,Quaternion.identity, transform);
            }
        }
    }
}
