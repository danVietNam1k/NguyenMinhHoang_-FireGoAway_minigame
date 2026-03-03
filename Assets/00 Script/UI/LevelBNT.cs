using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelBNT : MonoBehaviour
{
    public int level;
    public void LoadLevel()
    {
        SoundManager.Instance.ClickSound();
        SceneManager.LoadSceneAsync(level);
    }
}
