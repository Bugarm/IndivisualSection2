using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class AutoDisable : MonoBehaviour
{
    private XRGrabInteractable xg;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        xg = GetComponent<XRGrabInteractable>();
        xg.interactionLayers = LayerMask.GetMask("Nothing");
    }

    
}
