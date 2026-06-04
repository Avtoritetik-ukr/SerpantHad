using UnityEngine;
using System.Collections.Generic;
public class SaveGame : MonoBehaviour 
{
    [Header("Посилання на об'єкти для збереження")]
    public GameManager gameManager;
    [Header("SCP для збереження")]
    public List<GameObject> allSCPsInGame = new List<GameObject>();
    
    public void Save()
    {
        if (gameManager == null) return;
        PlayerPrefs.SetInt("DataPoints", gameManager.dataPoints);
        foreach (GameObject scp in allSCPsInGame) 
        {
            if (scp != null) PlayerPrefs.SetInt("SCP_State_" + scp.name, 0);
        }
        foreach (GameObject scp in gameManager.emptyRooms)
        {
            if (scp != null) PlayerPrefs.SetInt("SCP_State_" + scp.name, 1);
        }
        foreach (GameObject scp in allSCPsInGame)
        {
            if (scp != null && scp.activeSelf)
            {
                PlayerPrefs.SetInt("SCP_State_" + scp.name, 2);
            }
        }
        PlayerPrefs.Save();
    }
    public void Load()
    {
        if (gameManager == null || !PlayerPrefs.HasKey("DataPoints")) return;
        gameManager.dataPoints = PlayerPrefs.GetInt("DataPoints", 0);
        gameManager.UpdateUI();

        gameManager.emptyRooms.Clear();
        gameManager.unlockedSCPs.Clear();

        foreach (GameObject scp in allSCPsInGame)
        {
            if (scp == null) continue;
            int state = PlayerPrefs.GetInt("SCP_State_" + scp.name, 0);
            if (state == 1)
            {
                gameManager.emptyRooms.Add(scp);
            }
            else if (state == 2)
            {
                scp.SetActive(true);
                if (scp.name.Contains("079"))
                {
                    gameManager.StartPassiveIncome079(scp);
                }
                else
                {
                    gameManager.unlockedSCPs.Add(scp);
                }
            }
        }
    }
    void OnApplicationQuit()
    {
        Save();
    }
}
