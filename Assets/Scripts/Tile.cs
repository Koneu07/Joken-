using UnityEngine;

public class Tile : MonoBehaviour
{
    public int x;
    public int z;

    private Renderer tileRenderer;
    private Color baseColor;

    // 盤面生成時に座標と基本色をセットする
    public void Init(int x, int z, Color color)
    {
        this.x = x;
        this.z = z;
        tileRenderer = GetComponent<Renderer>();
        baseColor = color;
        tileRenderer.material.color = baseColor;
    }

    // 選択されたら黄色、解除されたら元の色に戻す
    public void SetHighlight(bool isHighlighted)
    {
        tileRenderer.material.color = isHighlighted ? Color.yellow : baseColor;
    }
}