using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class BuySkin : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField]
    private Material mat;

    public int skinPrice;
    public string skinName;

    private int coins;

    [SerializeField]
    private Button buyButton;

    [SerializeField]
    private TextMeshProUGUI title;

    [SerializeField]
    private bool unlockedByDeafult;



    void Start()
    {

        if (unlockedByDeafult)
        {
            MarkAsOwned();
            PlayerPrefs.SetInt(skinName, 1);
            PlayerPrefs.Save();
        }
        coins = PlayerPrefs.GetInt("coins");

        if (PlayerPrefs.GetInt(skinName) == 1)
        {
            MarkAsOwned();
        }
        else
        {
            buyButton.GetComponentInChildren<TextMeshProUGUI>().text = "Buy \n" + skinPrice + " coin";
        }



        title.text = skinName;
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerPrefs.GetString("skin") == skinName)
        {
            buyButton.interactable = false;
        } else
        {
            buyButton.interactable = true;
        }
    }

    public void Buy()
    {
        if (PlayerPrefs.GetInt(skinName) == 1)
        {
            PlayerPrefs.SetString("skin", skinName);
            PlayerPrefs.Save();
        }

        if (coins >= skinPrice)
        {
            PlayerPrefs.SetInt(skinName, 1);
            PlayerPrefs.SetInt("coins", coins - skinPrice);
            PlayerPrefs.Save();
            MarkAsOwned();
        }
    }

    public void MarkAsOwned()
    {
        buyButton.GetComponentInChildren<TextMeshProUGUI>().text = "Equip";
    }
}
