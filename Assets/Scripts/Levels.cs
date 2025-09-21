using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Levels : MonoBehaviour
{
    private bool _isOpen;
    [SerializeField] private GameObject _panel;
    // Start is called before the first frame update
    void Start()
    {
        _isOpen = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OpenPanel(_panel);
        }
    }
    public void RestartLevel()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void CloseLevel()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(0);
    }
    public void OpenPanel(GameObject panel)
    {
        Cursor.lockState = _isOpen ? Cursor.lockState = CursorLockMode.Locked : CursorLockMode.None;
        panel.SetActive(!_isOpen);
        _isOpen = !_isOpen;
        Time.timeScale = _isOpen ? 0.0f : 1.0f;
    }
}
