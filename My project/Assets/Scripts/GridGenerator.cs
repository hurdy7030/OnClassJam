using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public GameObject[] blockPrefabs;

    public int rows = 3;
    public int columns = 3;
    public float spacing = 2f;

    void Start()
    {
        GenerateGrid();
    }

    void GenerateGrid()
    {
        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                int Index = Random.Range(0, blockPrefabs.Length);
                
                Vector3 position = new Vector3(x*spacing, y*spacing, 0);
            }
            
            Instantiate(blockPrefabs[Index],transform.position + position)
        }
    }
}
