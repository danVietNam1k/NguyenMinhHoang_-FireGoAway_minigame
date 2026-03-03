using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hydrat : MonoBehaviour
{
    private PipeCtl pineConected;
    [SerializeField] private Transform coll;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Recheck()
    {
        if (pineConected != null)
        {
            GameManager.Instance.pipeConected.Add(pineConected);
            pineConected.SetFilledVisual();
            pineConected.CheckConnect();
        }

    }
  
    private void OnTriggerEnter(Collider other)
    {
        pineConected = other.transform.GetComponentInParent<PipeCtl>();
        if(pineConected == null ) return;
        pineConected.FirtConnect();
       
    }
    private void OnTriggerExit(Collider other)
    {
        if(other.transform.parent.parent.GetComponent<PipeCtl>() == pineConected)
        pineConected = null;
    }
}
