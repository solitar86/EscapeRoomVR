using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class key : MonoBehaviour
{
    private bool _hasBeenPickedUpOnce = false;
    void Start()
    {
        GetComponent<XRGrabInteractable>().lastSelectExited.AddListener(OnFirstPlacedDown);
    }

    private void OnFirstPlacedDown(SelectExitEventArgs arg0)
    {
        GetComponent<XRGrabInteractable>().lastSelectExited.RemoveListener(OnFirstPlacedDown);
        GetComponent<Rigidbody>().useGravity = true;
    }
}
