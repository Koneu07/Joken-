using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public GameObject tilePrefab;
    public int width = 8;
    public int height = 8;

    private Tile[,] tiles;
    private Tile selectedTile;

    void Start()
    {
        GenerateBoard();
    }

    void GenerateBoard()
    {
        tiles = new Tile[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Vector3 pos = new Vector3(x, 0, z);
                // BoardManagerの子オブジェクトとして生成する
                GameObject obj = Instantiate(tilePrefab, pos, Quaternion.identity, transform);
                obj.name = $"Tile_{x}_{z}";

                Tile tile = obj.GetComponent<Tile>();
                // マス目を見やすくするため、チェス盤のように交互の色にする
                Color color = (x + z) % 2 == 0
                    ? new Color(0.85f, 0.85f, 0.85f)
                    : new Color(0.65f, 0.65f, 0.65f);
                tile.Init(x, z, color);

                tiles[x, z] = tile;
            }
        }
    }

    void Update()
    {
        // 左クリックされた瞬間に判定する
        if (Input.GetMouseButtonDown(0))
        {
            HandleClick();
        }
    }

    void HandleClick()
    {
        // カメラからマウスカーソルの位置へ目に見えない光線を飛ばす
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Tile clickedTile = hit.collider.GetComponent<Tile>();
            if (clickedTile != null)
            {
                // 前に選択していたマスがあれば元の色に戻す
                if (selectedTile != null)
                {
                    selectedTile.SetHighlight(false);
                }

                selectedTile = clickedTile;
                selectedTile.SetHighlight(true);
                Debug.Log($"クリックしたマス: ({clickedTile.x}, {clickedTile.z})");
            }
        }
    }
}