using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private Hydrat hydrat;
    [SerializeField] private House[] houses;
    public List<PipeCtl> pipeConected;
    public bool hasGameFinished;
    private GameObject winUI;
    private GameObject lossUI;
    [SerializeField] public Menu menu;
    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }else { Instance = this; }
    }
    void Start()
    {
        winUI = menu.transform.Find("WinUI").gameObject;
        lossUI=menu.transform.Find("FailUI").gameObject;
    }
  
    // Update is called once per frame
    void Update()
    {
        Touch();
        if(CheckWin() && !hasGameFinished)
        {
            Win();
        }
    }
    void RefreshVision()
    {
        foreach(PipeCtl child in pipeConected)
        {
            if(child.isFilled && child.emptyPipe.activeSelf)
            {
                child.emptyPipe.SetActive(false);
                child.filledPipe.SetActive(true);
            }
        }
    }
    void Touch()
    {
        if (Input.touchCount > 0)
        {
        Touch touch = Input.GetTouch(0);
         if (touch.phase == TouchPhase.Began)
            {
                Ray ray = Camera.main.ScreenPointToRay(touch.position);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit))
                {
                    hit.collider.GetComponent<IInteractable>()?.Interact();
                }
        }
        }
    }
    public void ReListCheck()
    {
        
        foreach (var pipe in pipeConected)
        {
            pipe.emptyPipe.SetActive(true);
            pipe.filledPipe.SetActive(false);
            pipe.isFilled = false;
        }
        pipeConected.Clear();
        hydrat.Recheck();
    }
    bool CheckWin()
    {
        foreach(var house in houses)
        {
            if (house.isOnFire) return false;
        }
        return true;
    }
    void Win()
    {
        hasGameFinished = true;
        winUI.SetActive(true);
    }
    public void Loss()
    {
        hasGameFinished = true;
        lossUI.gameObject.SetActive(true);
    }
   
}
