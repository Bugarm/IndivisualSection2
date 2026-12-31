using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRSimpleInteractable), typeof(Rigidbody))]
public class BoltScrew : MonoBehaviour, IXRSelectFilter
{
    [SerializeField] bool IsBearingTension = false;
    [SerializeField, Min(0.1f)] float seconds = 1.2f;
    [SerializeField, Min(1)] int turns = 3;
    [SerializeField, Min(0.01f)] float travel = 0.1f;
    [SerializeField]private ObjectOptions objectOptions;
    enum VrotationAxis { fwrd, right }
    [SerializeField] private VrotationAxis Vrotation = new VrotationAxis();

    public bool canProcess => isActiveAndEnabled;
    public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable) => false;

    Rigidbody body;
    Vector3 start;
    Quaternion rotation;
    float progress;
    XRSimpleInteractable touch;
    bool isTrig;
    bool BoltAttached = true;

    Coroutine animCoroutine;
    void Awake()
    {
        touch = GetComponent<XRSimpleInteractable>();
    }

    private void Start()
    {
        body = GetComponent<Rigidbody>();
        start = transform.localPosition;
        rotation = transform.localRotation;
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
            //print("Touch detected");
            if (!isTrig && animCoroutine == null) return;
            animCoroutine = StartCoroutine(PlayAnim(BoltAttached ? 1f : 0f));
        }
    }

    IEnumerator PlayAnim(float targetProgress)
    {
        Vector3 Vrotations = Vrotation == VrotationAxis.fwrd ? -Vector3.forward : Vector3.right;

        while (!Mathf.Approximately(progress, targetProgress))
        {
            progress = Mathf.MoveTowards(progress, targetProgress, Time.deltaTime / seconds);
            transform.localPosition = start + rotation * -Vrotations * (travel * progress);
            transform.localRotation = rotation * Quaternion.AngleAxis(-360f * turns * progress, Vrotations);
            yield return null;
        }
        yield return new WaitForFixedUpdate();
        if (IsBearingTension)
        {
            BoltAttached = !BoltAttached;
        }
        else
        {
            body.isKinematic = false;
            body.useGravity = true;
            body.AddForce(transform.forward * 0.35f, ForceMode.VelocityChange);
            BoltAttached = false;
        }
        
        objectOptions.RemoveBolt(IsBearingTension, BoltAttached ? -1 : 1);

        animCoroutine = null;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Drill"))
        {
            isTrig = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Drill"))
        {
            isTrig = false;
        }
    }

}
