using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;

    public int level;
    public int rotationLimit;
    public int curentRot =0;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else { Instance = this; }
    }
    // Start is called before the first frame update
    void Start()
    {
        curentRot = rotationLimit;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void MinurCurrenR()
    {
        curentRot--;
        if(curentRot<=0 ) {
            GameManager.Instance.Loss();
        }
        else
        {
            GameManager.Instance.menu.UpdateTxt();
        }
    }
}
