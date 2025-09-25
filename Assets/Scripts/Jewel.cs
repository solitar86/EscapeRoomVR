using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Jewel : MonoBehaviour
{
    private void Awake()
    {
        //GetComponent<Rigidbody>().useGravity = false;
    }
    private bool _hasBeenPickedUpOnce = false;
    void Start()
    {
        GetComponent<XRGrabInteractable>().lastSelectExited.AddListener(OnFirstPlacedDown);
    }

    private void OnFirstPlacedDown(SelectExitEventArgs arg0)
    {
        GetComponent<XRGrabInteractable>().lastSelectExited.RemoveListener(OnFirstPlacedDown);
        GetComponent<Rigidbody>().useGravity = true;
        Debug.Log("Jewel released");
    }




}
