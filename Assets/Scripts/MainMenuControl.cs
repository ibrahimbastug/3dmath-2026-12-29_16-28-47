using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuControl : MonoBehaviour
{
    public PlayerData playerData; // Unity Editor'da atayabileceğiniz ScriptableObject

    public void StartButtonClick()
    {
		playerData.ResetData();
        SceneManager.LoadScene("game");
    }

    public void ExitButtonClick()
    {
		playerData.ResetData();
        Application.Quit();
		
    }
}
