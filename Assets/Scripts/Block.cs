using UnityEngine;

public class Block : MonoBehaviour
{
    public int x, y;
    public ColorData colorData;
    public SpriteRenderer spriteRenderer;
    
    public void SetData(int x, int y, ColorData color)
    {
        this.x = x;
        this.y = y;
        this.colorData = color;
        UpdateVisualIcon(1); // burada ilk başta ikon tek olduğu için group count'u 1 verdim.
    }

    public void UpdateVisualIcon(int groupCount, int A=4, int B=7, int C=9)
    {
        if (groupCount>C)
        {
            spriteRenderer.sprite = colorData._iconC;
        }
        else if (groupCount > B)
        {
            spriteRenderer.sprite = colorData._iconB;
        }
        else if (groupCount > A)
        {
            spriteRenderer.sprite = colorData._iconA;
        }
        else
        {
            spriteRenderer.sprite = colorData._defaultIcon;
        } 
        // bu fonksiyonda ki kodların açıklaması:
        // Eğer aynı renkte ki blokların grubu c den büyükse ikon c'yi, b den büyükse ikon b'yi,
        // a dan büyükse ikon a'yı kullansın, eğer hepsinden küçük ise default ikonu kullanıcak.
    }
}
