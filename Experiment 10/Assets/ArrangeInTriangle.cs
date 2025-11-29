using UnityEngine;

public class ArrangeInTriangle : MonoBehaviour
{
    public GameObject ballPrefab;
    public int numberOfRows = 5;
    public float spacing = 1.5f;
    public Vector3 startPosition = new Vector3(0f, 0.5f, 2f);

    void Start()
    {
        for (int i = 1; i <= numberOfRows; i++)
        {
            float rowStartX = startPosition.x - (i - 1) * spacing / 2.0f;
            
            for (int j = 0; j < i; j++)
            {
                Vector3 spawnPosition = new Vector3(
                    rowStartX + j * spacing,
                    startPosition.y,
                    startPosition.z + i * spacing
                );

                // Instantiate the ball and make it a child of this object.
                Instantiate(ballPrefab, spawnPosition, Quaternion.identity, this.transform);
            }
        }
    }
}