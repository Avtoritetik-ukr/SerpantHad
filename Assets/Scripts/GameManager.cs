using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Економіка")]
    public int dataPoints = 0;
    public TextMeshProUGUI dataText;

    [Header("Інтерфейс Рейдів")]
    public TextMeshProUGUI raidStatusText;
    public GameObject raidMenuPanel;
    public Button btnEasy;
    public Button btnMedium;
    public Button btnHard;

    [Header("Камери утримання")]
    public List<GameObject> emptyRooms = new List<GameObject>();
    public List<GameObject> unlockedSCPs = new List<GameObject>();

    [Header("Помічники")]
    public TextMeshProUGUI assistantText;
    private GameObject currentAssistant = null;
    private int assistantIndex = -1;

    [Header("Сейв")]
    public SaveGame saveGame;
    private bool isRaidingOrCD = false;

    [Header("Візуалізація 079")]
    public GameObject popUpText079;
    private GameObject obj079 = null;

    [Header("Візуалізація Рейдів")]
    public Slider raidProgressBar;
    public TextMeshProUGUI raidResultPopupText;

    public void RegisterEmptyRoom(GameObject scpToHold)
    {
        emptyRooms.Add(scpToHold);
        if (saveGame != null) saveGame.Save();
    }

    public void RegisterUnlockedSCP(GameObject scp)
    {
        if (scp.name.Contains("079"))
        {
            StartPassiveIncome079(scp);
        }
        else
        {
            unlockedSCPs.Add(scp);
        }
        if (saveGame != null) saveGame.Save();
    }

    public void StartPassiveIncome079(GameObject scp)
    {
        obj079 = scp;
        StartCoroutine(PassiveIncome079());
    }

    void Start()
    {
        Application.runInBackground = true;

        if (saveGame != null) saveGame.Load();

        UpdateUI();
        if (raidStatusText != null) raidStatusText.text = "До рейду готові";
        if (assistantText != null) assistantText.text = "Помічник: Ніхто";

        if (raidProgressBar != null) raidProgressBar.gameObject.SetActive(false);

        if (raidResultPopupText != null) raidResultPopupText.gameObject.SetActive(false);
    }

    public void UpdateUI()
    {
        dataText.text = "$: " + dataPoints.ToString();
    }

    IEnumerator PassiveIncome079()
    {
        while (true)
        {
            float randomWait = Random.Range(15f, 25f);
            yield return new WaitForSeconds(randomWait);

            int lvl = obj079 != null ? PlayerPrefs.GetInt("SCP_Level_" + obj079.name, 0) : 0;
            int income = 10 + (lvl * 15);

            dataPoints += income;
            UpdateUI();
            if (saveGame != null) saveGame.Save();

            if (popUpText079 != null) StartCoroutine(ShowPopUp079(income));
        }
    }

    IEnumerator ShowPopUp079(int amount)
    {
        TextMeshPro tmp = popUpText079.GetComponent<TextMeshPro>();
        if (tmp != null) tmp.text = $"+${amount}";

        popUpText079.SetActive(true);
        yield return new WaitForSeconds(2f);
        popUpText079.SetActive(false);
    }

    public void CycleAssistant()
    {
        if (unlockedSCPs.Count == 0)
        {
            assistantText.text = "Немає доступних SCP";
            return;
        }

        assistantIndex++;
        if (assistantIndex >= unlockedSCPs.Count)
        {
            assistantIndex = -1;
            currentAssistant = null;
            assistantText.text = "Помічник: Ніхто";
        }
        else
        {
            currentAssistant = unlockedSCPs[assistantIndex];
            assistantText.text = "Помічник: " + currentAssistant.name;
        }
    }

    public void StartEasyRaid() { StartCoroutine(RaidProcess(10, 20, 0, 0, 5)); }
    public void StartMediumRaid() { StartCoroutine(RaidProcess(30, 50, 30, 30, 10)); }
    public void StartHardRaid() { StartCoroutine(RaidProcess(60, 150, 70, 55, 20)); }

    IEnumerator RaidProcess(int duration, int reward, int scpChance, int failChance, int cooldown)
    {
        if (isRaidingOrCD) yield break;
        isRaidingOrCD = true;
        SetButtonsInteractable(false);

        if (raidMenuPanel != null) raidMenuPanel.SetActive(false);

        int actualDuration = duration;
        int actualReward = reward;
        int actualScpChance = scpChance;
        int actualFailChance = failChance;

        if (currentAssistant != null)
        {
            string scpName = currentAssistant.name;
            int lvl = PlayerPrefs.GetInt("SCP_Level_" + scpName, 0);

            if (scpName.Contains("173")) actualDuration = Mathf.Max(1, duration - 5 - (lvl * 2));
            if (scpName.Contains("096")) actualFailChance = Mathf.Max(0, failChance - 20 - (lvl * 5));
            if (scpName.Contains("049")) actualScpChance += 25 + (lvl * 10);
        }

        if (raidProgressBar != null)
        {
            raidProgressBar.gameObject.SetActive(true);
            raidProgressBar.maxValue = actualDuration;
            raidProgressBar.value = actualDuration;
        }

        for (int i = actualDuration; i > 0; i--)
        {
            raidStatusText.text = $"Рейд триває: {i} сек";
            if (raidProgressBar != null) raidProgressBar.value = i;
            yield return new WaitForSeconds(1f);
        }

        if (raidProgressBar != null) raidProgressBar.gameObject.SetActive(false);

        string finalMessage = "";
        int randomValue = Random.Range(1, 101);

        if (randomValue <= actualFailChance)
        {
            finalMessage = "Рейд провалено!";
        }
        else
        {
            dataPoints += actualReward;
            UpdateUI();
            finalMessage = $"Рейд успішний!\nЗароблено ${actualReward}";

            int scpRoll = Random.Range(1, 101);
            if (scpRoll <= actualScpChance)
            {
                if (emptyRooms.Count > 0)
                {
                    int randomIndex = Random.Range(0, emptyRooms.Count);
                    GameObject capturedSCP = emptyRooms[randomIndex];

                    capturedSCP.SetActive(true);
                    RegisterUnlockedSCP(capturedSCP);

                    emptyRooms.RemoveAt(randomIndex);
                    finalMessage += $"\nЗахоплено {capturedSCP.name}!";
                }
                else
                {
                    finalMessage += "\n(Немає вільних камер для об'єкта!)";
                }
            }
            if (saveGame != null) saveGame.Save();
        }

        raidStatusText.text = "Рейд завершено!";

        // ПОКАЗУЄМО РЕЗУЛЬТАТ НА ЕКРАНІ
        if (raidResultPopupText != null)
        {
            raidResultPopupText.text = finalMessage;
            raidResultPopupText.gameObject.SetActive(true);
        }

        // Чекаємо 3 секунди
        yield return new WaitForSeconds(3f);

        // ХОВАЄМО ПОПАП
        if (raidResultPopupText != null) raidResultPopupText.gameObject.SetActive(false);

        // Починається кулдаун
        for (int i = cooldown; i > 0; i--)
        {
            raidStatusText.text = $"КД рейду: {i} сек";
            yield return new WaitForSeconds(1f);
        }

        raidStatusText.text = "До рейду готові";
        SetButtonsInteractable(true);
        isRaidingOrCD = false;
    }

    void SetButtonsInteractable(bool state)
    {
        btnEasy.interactable = state;
        btnMedium.interactable = state;
        btnHard.interactable = state;
    }
}