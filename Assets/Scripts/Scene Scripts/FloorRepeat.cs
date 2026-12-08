using UnityEngine;

public class FloorRepeat : MonoBehaviour
{
    [Tooltip("The camera or player transform to track")]
    public Transform target;

    [Tooltip("Prefab of a single seamless floor tile")]
    public GameObject tilePrefab;

    [Tooltip("Exact width and height of one tile in Unity world units")]
    public Vector2 tileSize = new Vector2(30f, 16f);

    private Transform[,] tiles = new Transform[3, 3];
    private Vector2Int currentGridCoord;

    void Start()
    {
        if (target == null) target = Camera.main.transform;

        currentGridCoord = GetGridCoord(target.position);

        // Spawn the 3x3 grid around the starting coordinate
        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                Vector2Int coord = currentGridCoord + new Vector2Int(x, y);
                GameObject tile = Instantiate(tilePrefab, CoordToWorld(coord), Quaternion.identity, transform);
                tiles[x + 1, y + 1] = tile.transform;
            }
        }
    }

    void Update()
    {
        Vector2Int newCoord = GetGridCoord(target.position);

        // Reposition tiles only when crossing into a new grid cell
        if (newCoord != currentGridCoord)
        {
            currentGridCoord = newCoord;
            UpdateTilePositions();
        }
    }

    private Vector2Int GetGridCoord(Vector3 worldPos)
    {
        int x = Mathf.RoundToInt(worldPos.x / tileSize.x);
        int y = Mathf.RoundToInt(worldPos.y / tileSize.y);
        return new Vector2Int(x, y);
    }

    private Vector3 CoordToWorld(Vector2Int coord)
    {
        return new Vector3(coord.x * tileSize.x, coord.y * tileSize.y, 0f);
    }

    private void UpdateTilePositions()
    {
        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                Vector2Int coord = currentGridCoord + new Vector2Int(x, y);
                tiles[x + 1, y + 1].position = CoordToWorld(coord);
            }
        }
    }
}
