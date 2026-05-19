using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class GridManager : MonoBehaviour 
{
    [Header("Referances")]
    public UIManager uiManager;
    
    [Header("Board")]
    public int m = 10; // satır
    public int n = 12;  // sütun
    public ColorData[] colors; // blokların hangi renk alacağını toplayan dizi
    
    private Block[,] grid;
    private bool isProcessing; //patlatma sırasındayken hamle yapamamamız için
    private readonly int[] dx = {0, 0, 1, -1}, dy = {1, -1, 0, 0}; //komşuları kontrol eden kordinat
    
    [Header("Combo")]
    public float comboAmount;
    [SerializeField] private float timer;

    [Header("Icon")]
    public int A = 4, B = 7, C = 9;

    void Start()
    {
        grid = new Block[n, m];
        
        InitializeGrid();
        CenterCamera();
    }

    private void Update()
    {
        timer += Time.deltaTime;
        
        if (comboAmount > 0 && timer > 1f)
        {
            comboAmount = 0;
            uiManager.comboBar.SetActive(false);
            uiManager.comboBar.transform.localScale = Vector3.one;
        }
    }

    void CenterCamera()
    {
        Camera.main.transform.position = new Vector3(n / 2f - 0.5f, m / 2f - 0.5f, -10);
        Camera.main.orthographicSize = Mathf.Max(n, m) * 0.7f;
    }

    void InitializeGrid() //blokları dizmek için kullandığımız fonksiyon
    {
        for (int x = 0; x < n; x++) 
        {
            for (int y = 0; y < m; y++) 
            {
                SpawnBlock(x, y);
            }
        }
        UpdateAllIcons();
    }

  
    void SpawnBlock(int x, int y, int startY = -1) 
    {
        var b = BlockPooler.instance.GetBlockFromPool(); 
        
        b.transform.position = new Vector3(x, startY == -1 ? y : startY, 0);
        b.transform.SetParent(transform);
        
        b.SetData(x, y, colors[Random.Range(0, colors.Length)]);
        grid[x, y] = b;
    }

    public void OnBlockTap(Block block)
    {
        if (isProcessing) return;
        var group = FindGroup(block);
        if (group.Count >= 2) StartCoroutine(ProcessMatch(group));
    }
    
    public List<Block> FindGroup(Block start)
    {
        var group = new List<Block>(); //aynı renkteki blokları kontrol edecek
        var queue = new Queue<Block>(); //kontrol edilecekler
        var visited = new HashSet<Block> { start };
        queue.Enqueue(start);

        while (queue.Count > 0)  //incelenecek blok bitene kadar devam et
        {
            var current = queue.Dequeue();
            group.Add(current);
            for (int i = 0; i < 4; i++)  //4 tarafı kontrol ediyoruz
            {
                int nx = current.x + dx[i], 
                    ny = current.y + dy[i];
                if (nx >= 0 && nx < n && ny >= 0 && ny < m && grid[nx, ny]) //nx>=0 etrafında aynı gruptan blok var ve sınırlar içerisinde ise
                {
                    var n = grid[nx, ny];
                    if (!visited.Contains(n) && n.colorData._colorID == start.colorData._colorID) 
                    {
                        visited.Add(n);
                        queue.Enqueue(n);
                    }
                }
            }
        }
        return group;
    }
    
    void UpdateAllIcons() 
    {
        var visited = new HashSet<Block>();
        for (int x = 0; x < n; x++) 
        {
            for (int y = 0; y < m; y++)
            {
                if (!grid[x, y] || visited.Contains(grid[x, y]))
                {
                    continue;
                }

                var g = FindGroup(grid[x, y]);
                foreach (var b in g) 
                {
                    b.UpdateVisualIcon(g.Count, A, B, C); 
                    visited.Add(b);
                }
            }
        }
    }

    IEnumerator ProcessMatch(List<Block> group) //eşleşen blokların patlatılıp yerinin doldurulması
    {
        uiManager.comboBar.SetActive(true);
        
        if (comboAmount == 0)
        {
            timer = 0;
            comboAmount = 1;
        }
        else if (comboAmount > 0 && timer < 1f)
        {
            comboAmount++;
            timer = 0;
            uiManager.comboBar.transform.localScale += Vector3.one * 0.01f;
        }
        
        isProcessing = true;
        foreach (var b in group)
        {
            grid[b.x, b.y] = null; BlockPooler.instance.ReturnBlockToPool(b);
        }
        yield return new WaitForSeconds(0.1f);

        for (int x = 0; x < n; x++) 
        {
            int empty = 0;
            
            for (int y = 0; y < m; y++) 
            {
                if (grid[x, y] == null)
                {
                    empty++;
                }
                else if (empty > 0)
                {
                    var b = grid[x, y];
                    grid[x, y - empty] = b; grid[x, y] = null;
                    b.y -= empty;
                    StartCoroutine(MoveToPos(b.transform, new Vector3(b.x, b.y, 0)));
                }
            }
            
            for (int i = 0; i < empty; i++)
            {
                int targetY = m - empty + i;
                SpawnBlock(x, targetY, m + i); 
                StartCoroutine(MoveToPos(grid[x, targetY].transform, new Vector3(x, targetY, 0)));
            }
        }

        yield return new WaitForSeconds(0.3f);
        UpdateAllIcons();
        
        if (IsDeadlock())
        {
            SmartShuffle();
        }
        isProcessing = false;
    }

    IEnumerator MoveToPos(Transform t, Vector3 target) 
    {
        float time = 0;
        Vector3 start = t.position;
        while (time < 0.2f) 
        { 
            if (!t) yield break;
            t.position = Vector3.Lerp(start, target, time / 0.2f);
            time += Time.deltaTime;
            yield return null;
        }
        t.position = target;
    }

    bool IsDeadlock() 
    {
        for (int x = 0; x < n; x++)
        {
            for (int y = 0; y < m; y++)
            {
                if (grid[x, y] && FindGroup(grid[x, y]).Count >= 2)
                {
                    return false;
                }
            }
        }
        
        return true;
    }

    void SmartShuffle() //oyunun kitlenmesini engelleyen fonksiyon
    {
        var clrList = new List<ColorData>();
        foreach (var b in grid)
        {
            clrList.Add(b.colorData);
        }
        for (int i = 0; i < clrList.Count; i++)
        {
            var temp = clrList[i];
            int r = Random.Range(i, clrList.Count);
            clrList[i] = clrList[r]; clrList[r] = temp;
        }
        
        int idx = 0;
        
        for (int x = 0; x < n; x++)
        {
            for (int y = 0; y < m; y++)
            {
                grid[x, y].SetData(x, y, clrList[idx++]);
            }
        }

        if (IsDeadlock())
        {
            int rx = Random.Range(0, n - 1), ry = Random.Range(0, m);
            grid[rx + 1, ry].SetData(rx + 1, ry, grid[rx, ry].colorData);
        }
        UpdateAllIcons();
    }
}