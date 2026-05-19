using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{ 
    [Header("References")]
    public GridManager gridManager; 
    
    [Header("UI")]
    public TextMeshProUGUI comboAmountText;
    public GameObject comboBar;

    private void Awake()
    {
        comboBar.SetActive(false);
    }

    private void Update()
    {
        SetComboBar();
    }

    public void SetComboBar()
    {
        comboAmountText.text = gridManager.comboAmount + "X";
    }
}
