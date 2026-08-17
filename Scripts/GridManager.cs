using UnityEngine;
public class GridManager : MonoBehaviour
{

    [SerializeField] private int g_width, g_height;
    [SerializeField] private Tile grid;
    [SerializeField] private Transform _cam;

    private void Start()
    {
        GenerateGrid();
    }
    private void GenerateGrid()
    {
        for (int i = 0; i < g_width; i++)
        {
            for (int j = 0; j < g_height; j++)
            {
                var spawnedTile = Instantiate(grid, new Vector3(i, j), Quaternion.identity);
                spawnedTile.name = $"Tile {i}, {j}";
                var isOffset = (i % 2 == 0 && j % 2 != 0) || (i % 2 != 0 && j % 2 == 0);
                spawnedTile.Init(isOffset);
            }
        }

        _cam.transform.position = new Vector3((float)g_width / 2 - 0.5f, (float)g_height / 2 - 0.5f, -10f);
    }

}
