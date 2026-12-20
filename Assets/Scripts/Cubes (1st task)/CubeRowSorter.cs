using UnityEngine;

public class CubeRowSorter : MonoBehaviour
{
    [SerializeField] private GameObject[] _cubes;
    [SerializeField] private float _spacing = 2f;

    private void Start()
    {
        BubbleSortDescending(_cubes);
        PlaceInRow(_cubes);
    }

    private void BubbleSortDescending(GameObject[] array)
    {
        int n = array.Length;
        for (int i = 0; i < n - 1; i++)
        {
            bool swapped = false;
            for (int j = 0; j < n - 1 - i; j++)
            {
                float a = array[j].transform.localScale.x;
                float b = array[j + 1].transform.localScale.x;

                if (a < b)
                {
                    (array[j], array[j + 1]) = (array[j + 1], array[j]);
                    swapped = true;
                }
            }
            if (!swapped) break;
        }
    }

    private void PlaceInRow(GameObject[] sorted)
    {
        float totalWidth = (sorted.Length - 1) * _spacing;
        float startX = -totalWidth * 0.5f;

        for (int i = 0; i < sorted.Length; i++)
        {
            float scale = sorted[i].transform.localScale.x;
            float x = startX + i * _spacing;
            sorted[i].transform.position = new Vector3(x, 0f, 0f);
        }
    }
}
