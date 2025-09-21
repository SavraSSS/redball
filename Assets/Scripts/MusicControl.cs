using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MusicControl : MonoBehaviour
{
    [SerializeField] private GameObject _camera;

    private void Update()
    {
        _camera.GetComponent<AudioSource>().volume = GetComponent<Scrollbar>().value * 0.6f;
    }
}
