using UnityEngine;

[CreateAssetMenu(fileName = "ColorData",menuName = "Case/ColorData")]
public class ColorData : ScriptableObject
{
    public int _colorID; 
    public Sprite _defaultIcon;
    public Sprite _iconA;
    public Sprite _iconB;
    public Sprite _iconC;
}
