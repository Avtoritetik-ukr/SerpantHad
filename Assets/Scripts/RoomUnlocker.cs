using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class RoomUnlocker : MonoBehaviour
{
    public int cost = 100;
    public GameObject scpObject;
    public GameManager gameManager;

    [Header("Налаштування кімнати")]
    public bool isInstantUnlock = false;

    [Header("Кнопка прокачки (Сюди перетягнути)")]
    public GameObject upgradeButtonToShow;

    private Button myButton;

    void Start()
    {
        myButton = GetComponent<Button>();
        if (scpObject != null)
        {
            int state = PlayerPrefs.GetInt("SCP_State_" + scpObject.name, 0);
            if (state > 0)
            {
                if (upgradeButtonToShow != null) upgradeButtonToShow.SetActive(true);
                Destroy(gameObject);
            }
            else
            {
                if (upgradeButtonToShow != null) upgradeButtonToShow.SetActive(false);
            }
        }
    }

    public void TryBuyRoom()
    {
        if (gameManager.dataPoints >= cost)
        {
            gameManager.dataPoints -= cost;
            gameManager.UpdateUI();

            if (isInstantUnlock)
            {
                scpObject.SetActive(true);
                gameManager.RegisterUnlockedSCP(scpObject);
            }
            else
            {
                gameManager.RegisterEmptyRoom(scpObject);
            }

            if (gameManager.saveGame != null)
            {
                gameManager.saveGame.Save();
            }

            if (upgradeButtonToShow != null) upgradeButtonToShow.SetActive(true);

            Destroy(gameObject);
        }
        else
        {
            Debug.Log("Недостатньо $!");
        }
    }
}