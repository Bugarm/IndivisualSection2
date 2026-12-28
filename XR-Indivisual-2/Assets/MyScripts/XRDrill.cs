using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class XRDrill : MonoBehaviour
{
    private XRGrabInteractable xg;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        xg = GetComponent<XRGrabInteractable>();
    }

    public void EnableGrab()
    {
        xg.interactionLayers = LayerMask.GetMask("Default", "Drill");
    }

    public void DisableGrab()
    {
        xg.interactionLayers = LayerMask.GetMask("Default");
    }
}
