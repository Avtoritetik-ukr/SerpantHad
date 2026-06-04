using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class RoomUpgrader : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject scpObject;
    public int baseCost = 150;

    public TextMeshProUGUI buttonText;
    void OnEnable()
    {
        UpdateUI();
    }
    public void UpdateUI()
    {
        if (scpObject == null || buttonText == null) return;

        string scpName = scpObject.name;
        int roomState = PlayerPrefs.GetInt("SCP_State_" + scpName, 0);
        if (roomState == 0)
        {
            buttonText.text = "Спершу купіть камеру";
            GetComponent<Button>().interactable = false;
            return;
        }

        int currentLevel = PlayerPrefs.GetInt("SCP_Level_" + scpName, 0);
        int cost = baseCost * (currentLevel + 1);

        buttonText.text = $"Покращити камеру {scpName} (Lvl {currentLevel})\nЦіна: ${cost}";

        GetComponent<Button>().interactable = (gameManager.dataPoints >= cost);
    }
    void Update()
    {
        if (scpObject != null)
        {
            int currentLevel = PlayerPrefs.GetInt("SCP_Level_" + scpObject.name, 0);
            int cost = baseCost * (currentLevel + 1);

            GetComponent<Button>().interactable = (gameManager.dataPoints >= cost);
        }
    }
    public void BuyUpgrade()
    {
        string scpName = scpObject.name;
        int currentLevel = PlayerPrefs.GetInt("SCP_Level_" + scpName, 0);
        int cost = baseCost * (currentLevel + 1);

        if (gameManager.dataPoints >= cost)
        {
            gameManager.dataPoints -= cost;
            PlayerPrefs.SetInt("SCP_Level_" + scpName, currentLevel + 1);
            PlayerPrefs.Save();

            gameManager.UpdateUI();
            if (gameManager.saveGame != null) gameManager.saveGame.Save();

            UpdateUI();
        }
    }
}