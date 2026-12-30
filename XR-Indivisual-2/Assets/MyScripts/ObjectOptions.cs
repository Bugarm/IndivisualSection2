using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ObjectOptions : MonoBehaviour
{
    private int BoltReamoved = 0;
    private int BoltTensionRemoved = 0;
    private int IsRingsRemoved = 0;
    private bool IsSetScrewRemoved = false;
    private bool IsHousingRemoved = false;
    private bool IsSwitchOn = false;

    private bool AllowReplacement = false;
    [SerializeField] private XRGrabInteractable[] xg;
    [SerializeField] private ConvSwitch cSwitch;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void CheckNextStep()
    {
        if (IsSwitchOn && BoltTensionRemoved >= 2 && BoltReamoved >= 2 && IsSetScrewRemoved && IsHousingRemoved && IsRingsRemoved >= 2)
        {
            print("All Parts Removed");
            AllowReplacement = true;
        }
        else
        {
            AllowReplacement = false;
        }
    }

    public void RemoveSetScrew()
    {
        IsSetScrewRemoved = true;
    }

    public void RemoveBolt(bool IsTension, int amount)
    {
        if(IsTension)
        {
            BoltTensionRemoved += amount;
        }
        else
        {
            BoltReamoved += amount;
        }

        print($"Bolt Removed: {BoltReamoved}, Bolt Tension Removed: {BoltTensionRemoved}");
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

    public void DisableGrab(string name)
    {
        foreach (XRGrabInteractable grab in xg)
        {
            if (grab.name == name)
            {
                grab.interactionLayers = LayerMask.GetMask("Nothing");
            }
        }
    }
}
