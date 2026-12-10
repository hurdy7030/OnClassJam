using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TMP_Text cubeText;
    public TMP_Text sphereText;
    public TMP_Text capsuleText;
    public TMP_Text hatText;
    public TMP_Text scoreText;
    
    public float maxCubeSize;
    public float maxSphereSize;
    public float maxCapsuleSize;
    public float maxHatSize;

    public float score;

    void Update()
    {
        CalculateScore();
        UpdateUI();
    }

    float FindBiggestSize(string targetTag)
    {
        GameObject[] blocks =
            GameObject.FindGameObjectsWithTag(targetTag);

        float maxSize = 0f;

        foreach (GameObject block in blocks)
        {
            float size = block.transform.localScale.x;

            if (size > maxSize)
            {
                maxSize = size;
            }
        }

        return maxSize;
    }

    void CalculateScore()
    {
        maxCubeSize = FindBiggestSize("Cube");
        maxSphereSize = FindBiggestSize("Sphere");
        maxCapsuleSize = FindBiggestSize("Capsule");
        maxHatSize = FindBiggestSize("Hat");

        score = maxCubeSize + maxSphereSize + maxCapsuleSize + maxHatSize;
    }

    void UpdateUI()
    {
        cubeText.text = maxCubeSize.ToString("F1");
        sphereText.text = maxSphereSize.ToString("F1");
        capsuleText.text = maxCapsuleSize.ToString("F1");
        hatText.text = maxHatSize.ToString("F1");

        scoreText.text = score.ToString("F1");
    }
}