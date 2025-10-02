using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Mushroom : MonoBehaviour
{
    private void Awake()
    {
        //GetComponent<Rigidbody>().useGravity = false;
    }
    private bool _hasBeenPickedUp = false;

    private void Update()
    {
        if (_hasBeenPickedUp) { return; }
        transform.rotation *= Quaternion.Euler(transform.rotation.x, 10 * Time.deltaTime, transform.rotation.z);
    }
    void Start()
    {
        GetComponent<XRGrabInteractable>().lastSelectExited.AddListener(OnFirstPlacedDown);
        GetComponent<XRGrabInteractable>().firstSelectEntered.AddListener(OnFirstPickedUp);
        FindFirstObjectByType<DistanceChecker>().Init(transform);
    }

    private void OnFirstPickedUp(SelectEnterEventArgs arg0)
    {
        GetComponent<XRGrabInteractable>().firstSelectEntered.RemoveListener(OnFirstPickedUp);
        _hasBeenPickedUp = true;
    }

    private void OnFirstPlacedDown(SelectExitEventArgs arg0)
    {
        GetComponent<XRGrabInteractable>().lastSelectExited.RemoveListener(OnFirstPlacedDown);
        GetComponent<Rigidbody>().useGravity = true;
    }
}
