using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ObjectOptions : MonoBehaviour
{
    private int BoltReamoved = 0;
    private int SetScrewRemoved = 0;
    public bool IsSwitchOn = false;
    [SerializeField] private XRGrabInteractable[] xg;
    [SerializeField] private ConvSwitch cSwitch;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void RemoveSetScrew()
    {
        SetScrewRemoved++;
    }

    public void RemoveBolt()
    {
        BoltReamoved++;
        Debug.Log("Bolt Removed: " + BoltReamoved);
        if (BoltReamoved >= 2)
        {
            EnableGrab("Grease Nipple");
            print("Housing Grab Enabled");
        }
    }

    public void EnableGrab(string name)
    {
        foreach (XRGrabInteractable grab in xg)
        {
            if (grab.name == name)
            {
                grab.interactionLayers = LayerMask.GetMask("Default");
            }
        }
    }
}
