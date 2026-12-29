using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class trigTest : MonoBehaviour, IXRSelectFilter
{
    public bool canProcess => isActiveAndEnabled;
    public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable) => false;

    XRSimpleInteractable touch;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        touch = GetComponent<XRSimpleInteractable>();

    }


    void OnEnable()
    {
        touch.selectFilters.Add(this);
        touch.hoverEntered.AddListener(OnTouch);
    }

    void OnDisable()
    {
        touch.hoverEntered.RemoveListener(OnTouch);
        touch.selectFilters.Remove(this);
    }

    public void OnTouch(HoverEnterEventArgs args)
    {
        if (args.interactorObject is XRDirectInteractor hand &&
            hand.activateInput.ReadIsPerformed())
        {
            print("Touch detected");
        }
    }
}
