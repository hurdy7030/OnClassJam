using System;
using UnityEngine;

public class BlockMerge : MonoBehaviour
{
    public GameObject mergePrefab;
    public float scaleMultiplier = 1.5f;
    private bool isMerging = false;
    public float maxSize;
    public GameObject biggestHat;
    
    void Update()
    {
    }


    void OnCollisionEnter(Collision collision)
    {
        GameObject other = collision.gameObject;

        if (IWantToCompareTag(other))
        {
            IWantToMerge(other);
        }
    }

    bool IWantToCompareTag(GameObject other)
    {
        if (!other.CompareTag(gameObject.tag))
            return false;

        BlockMerge otherBlock = other.GetComponent<BlockMerge>();

        if (otherBlock == null)
            return false;

        if (isMerging || otherBlock.isMerging)
            return false;

        isMerging = true;
        otherBlock.isMerging = true;

        return true;
    }

    void IWantToMerge(GameObject other)
    {
        Vector3 newPosition = (transform.position + other.transform.position) / 2f;

        GameObject newBlock = Instantiate(
            mergePrefab,
            newPosition,
            Quaternion.identity,
            transform.parent
        );

        newBlock.transform.localScale = transform.localScale * scaleMultiplier;

        Destroy(other);
        Destroy(gameObject);
    }
}