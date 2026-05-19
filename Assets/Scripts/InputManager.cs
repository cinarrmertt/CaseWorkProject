using System;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public GridManager gridManager;
    [SerializeField] private LayerMask blockLayer;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0)) 
        {
            Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition); //attığımız ray'in pozisyonunu aldık
            RaycastHit2D hit = Physics2D.Raycast(pos, Vector2.zero,0,blockLayer);
            if (hit.collider != null)
            {
                gridManager.OnBlockTap(hit.collider.GetComponent<Block>());
            }
        }
    }
}
