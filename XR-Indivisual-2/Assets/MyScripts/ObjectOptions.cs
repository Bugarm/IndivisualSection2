using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ObjectOptions : MonoBehaviour
{
    private int BoltReamoved = 0;
    private int BoltTensionRemoved = 0;
    private int IsRingsRemoved = 0;

    public int NextStep = 0;
    public int NextStepReplacement = 0;

    private bool IsSetScrewRemoved = false;
    private bool IsHousingRemoved = false;
    public bool IsSwitchOn = false;

    private bool IsHousingReplaced = false;
    private int IsBoltsReplaced = 0;

    public bool AllowReplacement = false;
    [SerializeField] private XRGrabInteractable[] xg;
    [SerializeField] private ConvSwitch cSwitch;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(CheckSteps());
    }

    IEnumerator CheckSteps()
    {
        while (true)
        {
            CheckNextStep();
            ReplacementStep();
            yield return new WaitForSeconds(2f);
        }
    }

    void CheckNextStep()
    {
        NextStep = 0;

        if (!IsSwitchOn) NextStep++;
        if (BoltTensionRemoved >= 2) NextStep++;
        if (BoltReamoved >= 2) NextStep++;
        if (IsSetScrewRemoved) NextStep++;
        if (IsHousingRemoved) NextStep++;
        if (IsRingsRemoved >= 2) NextStep++;

        AllowReplacement = NextStep == 6;

        if (AllowReplacement)
            print("All Parts Removed");
    }

    void ReplacementStep()
    {
        if (AllowReplacement)
        {
            NextStepReplacement = 0;
            if (IsHousingReplaced) NextStepReplacement++;
            if (IsBoltsReplaced >= 2) NextStepReplacement++;
            if(IsSwitchOn) NextStepReplacement++;

            if (NextStepReplacement >= 3)
                print("All Parts Replaced");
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
