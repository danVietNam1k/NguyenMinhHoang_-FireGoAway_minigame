using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckWater : MonoBehaviour
{
    private House house;
    private PipeCtl pipe;
    void Start()
    {
        house = GetComponentInParent<House>();
    }
    private void Update()
    {
        if(pipe != null && pipe.isFilled && house.isOnFire)
        {
            house.isOnFire = false;
            house.StateVision();
        }
        if(pipe == null || !pipe.isFilled)
        {
            house.isOnFire = true;
            house.StateVision();

        }
    }
    private void OnTriggerEnter(Collider other)
    {
        pipe = other.GetComponentInParent<PipeCtl>();

    }
    private void OnTriggerExit(Collider other)
    {
        if(other.GetComponentInParent<PipeCtl>() == pipe)
        {
            pipe = null;    
        }
        

    }
}
