using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class House : MonoBehaviour
{
    public bool isOnFire = true;
    [SerializeField] GameObject emptyPipe;
    [SerializeField] GameObject filledPipe;

    public void StateVision()
    {
        emptyPipe.SetActive(isOnFire);
        filledPipe.SetActive(!isOnFire);
    }
}
