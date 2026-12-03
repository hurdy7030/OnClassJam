using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public GameObject[] blockPrefabs;

    public int rows = 3;
    public int columns = 3;
    public float spacing = 2f;
    public float adjustment = 2f;
    void Start()
    {
        GenerateGrid();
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
