using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public int coinCount = 0;
    public int coinsToWin = 25;

    public TextMeshProUGUI coinText;
    public GameObject panelWin;

    void Start()
    {
        panelWin.SetActive(false);
        UpdateUI();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            coinCount++;
            Destroy(other.gameObject);
            UpdateUI();

            if (coinCount >= coinsToWin)
            {
                WinGame();
            }
        }
    }

    void UpdateUI()
    {
        coinText.text = coinCount.ToString();
    }

    void WinGame()
    {
        panelWin.SetActive(true);

        GetComponent<PlayerMovement>().enabled = false; // pausa el mov del player y camara
        GetComponentInChildren<MouseLook>().enabled = false;
        
        Time.timeScale = 0f; 
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}