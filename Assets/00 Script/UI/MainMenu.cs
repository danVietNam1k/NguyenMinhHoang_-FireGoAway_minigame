using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
   [SerializeField] private GameObject inGameUI;
    [SerializeField] private GameObject levelSelectUI;
 
    void Update()
    {
        
    }
    public void StartBNT()
    {
        inGameUI.SetActive(false);
        levelSelectUI.SetActive(true);
        SoundManager.Instance.ClickSound();
    }
}
