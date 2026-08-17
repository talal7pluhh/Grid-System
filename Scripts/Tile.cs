using UnityEngine;
using UnityEngine.EventSystems;

public class Tile : MonoBehaviour
{
    [SerializeField] private Color base_color,offset_color;
    [SerializeField] private SpriteRenderer _renderer;
    public void Init(bool isOffset)
    {
        _renderer.color = isOffset ? base_color : offset_color;
    }
}
