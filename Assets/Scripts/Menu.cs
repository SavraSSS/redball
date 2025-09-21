using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] private GameObject _menu;
    [SerializeField] private GameObject _settings;
    [SerializeField] private GameObject _infoPanel;
    [SerializeField] private GameObject _levels;

    private int flag;
    private void Start()
    {
        flag = 0;
    }
    public void OpenLevels()
    {
        flag = 2;
        _menu.SetActive(false);
        _levels.SetActive(true);
    }
    public void OpenInfo()
    {
        flag = 3;
        _menu.SetActive(false);
        _infoPanel.SetActive(true);
    }
    public void OpenSettings()
    {
        flag = 1;
        _menu.SetActive(false);
        _settings.SetActive(true);
    }
    public void OpenMenu()
    {
        if (flag == 1) _settings.SetActive(false);
        else if (flag == 2) _levels.SetActive(false);
        else if (flag == 3) _infoPanel.SetActive(false);
        _menu.SetActive(true);
        flag = 0;
    }
    public void RunLevel(int level)
    {
        SceneManager.LoadScene(level);
    }
    public void Exit()
    {
        Application.Quit();
    }
}
