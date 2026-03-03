using System.Collections.Generic;
using UnityEngine;

public class PipeCtl : MonoBehaviour
{
    public Transform pipeGroup;
    public bool isFilled = false;

    public GameObject emptyPipe;
    public GameObject filledPipe;

    [SerializeField] private Transform[] checkPoints;

    private void Start()
    {
        pipeGroup = transform.Find("PipeGroup");
        emptyPipe = pipeGroup.Find("EmptyPipe").gameObject;
        filledPipe = pipeGroup.Find("FilledPipe").gameObject;

        filledPipe.SetActive(false);
        emptyPipe.SetActive(true);
    }
    public void FirtConnect()
    {
        isFilled = true;
        GameManager.Instance.pipeConected.Add(this);
        SetFilledVisual();
        CheckConnect();
    }
    public void CheckConnect()
    {
        
        foreach (Transform point in checkPoints)
        {
            Collider[] hits = Physics.OverlapSphere(point.position, 0.5f);
            foreach (Collider hit in hits)
            {
                PipeCtl otherPipe = hit.GetComponentInParent<PipeCtl>();
                
                if (otherPipe != null && !otherPipe.isFilled&& otherPipe !=this)
                {
                    if (!CheckInList(otherPipe))
                    {
                        GameManager.Instance.pipeConected.Add(otherPipe);
                        otherPipe.isFilled = true;
                        otherPipe.SetFilledVisual();
                        otherPipe.CheckConnect();
                    }
                   
                }
            }
        }
    }
    bool CheckInList(PipeCtl otherPipe)
    {
        foreach (PipeCtl child in GameManager.Instance.pipeConected)
        {
            if (child == otherPipe) return true;

        }
        return false;
    }
    public void SetFilledVisual()
    {
        emptyPipe.SetActive(false);
        filledPipe.SetActive(true);
    }
}