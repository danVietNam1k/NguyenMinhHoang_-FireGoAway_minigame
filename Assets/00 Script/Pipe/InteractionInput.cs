using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionInput : MonoBehaviour, IInteractable
{
    [SerializeField] float rotateSpeed = 1f;
    private bool isRotating = false;
    private Transform pipeGroup;
    // Start is called before the first frame update
    void Start()
    {
        pipeGroup = this.transform.Find("PipeGroup");
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Interact()
    {  
        if (isRotating || GameManager.Instance.hasGameFinished) return;
        SoundManager.Instance.ClickSound();
        StartCoroutine(RotateSmooth());
    }
    IEnumerator RotateSmooth()
    {

        isRotating = true;

        Quaternion startRot = pipeGroup.rotation;
        Quaternion targetRot = startRot * Quaternion.Euler(0, 90, 0);

        while (Quaternion.Angle(pipeGroup.rotation, targetRot) > 0.1f)
        {
            Quaternion newRot = Quaternion.RotateTowards(
                pipeGroup.rotation,
                targetRot,
                rotateSpeed * 360f * Time.deltaTime
            );
            pipeGroup.rotation = newRot;

            yield return null;
        }
        pipeGroup.rotation = targetRot;
        DataManager.Instance.MinurCurrenR();
        GameManager.Instance.ReListCheck();
        isRotating = false;
    }
}
