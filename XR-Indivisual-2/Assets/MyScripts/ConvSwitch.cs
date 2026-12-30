using System;
using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.tvOS;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ConvSwitch : MonoBehaviour, IXRSelectFilter
{
    [SerializeField, Min(0.1f)] float seconds = 1.2f;
    [SerializeField, Min(1)] int turns = 3;
    [SerializeField, Min(0.01f)] float travel = 0.1f;

    [SerializeField] private Material[] lightMat;
    [SerializeField] private GameObject lightObj;

    //ConvBeltMove
    [SerializeField] Material convMaterial;
    // To access settings
    [SerializeField] ObjectOptions oo;

    public bool canProcess => isActiveAndEnabled;
    public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable) => false;

    float rotateTo = 0f;
    float rotateFrom = 0f;
    bool isOn = true;
    Vector3 start;
    Quaternion rotation;
    float progress = 0f;
    XRSimpleInteractable touch;
    int matIndex;
    Coroutine animCoroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        touch = GetComponent<XRSimpleInteractable>();
        rotation = transform.localRotation;
        oo.IsSwitchOn = isOn;
    }

    private void Start()
    {
        matIndex = isOn ? 1 : 0;
        lightObj.GetComponent<Renderer>().material = lightMat[0];
    }

    private void Update()
    {
        // Update the texture offset of the conveyor belt
        if(!isOn) return;

        if (convMaterial.mainTextureOffset.x >= 1)
        {
            convMaterial.mainTextureOffset = new Vector2(0, 0);
        }
        convMaterial.mainTextureOffset += new Vector2(0.001f, 0);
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

    public void ResetSwitch()
    {
        isOn = false;
        progress = 0f;
        transform.localRotation = rotation;
    }

    public void OnTouch(HoverEnterEventArgs args)
    {
        if (args.interactorObject is XRDirectInteractor hand &&
            hand.activateInput.ReadIsPerformed())
        {
            print("Touch detected");
            if(animCoroutine != null)
            {
                return;
            }
            progress = 0f;

            rotateFrom = isOn ? 0f : 120f;
            rotateTo = isOn ? 120f : 0f;

            matIndex = isOn ? 1 : 0;
            lightObj.GetComponent<Renderer>().material = lightMat[matIndex];

            animCoroutine = StartCoroutine(PlayAnim());

        }
    }

    IEnumerator PlayAnim()
    {
        while (progress < 1f)
        {
            progress = Mathf.MoveTowards(progress, 1f, Time.deltaTime / seconds);
            float angle = Mathf.Lerp(rotateFrom, rotateTo, progress);
            transform.localRotation = rotation * Quaternion.AngleAxis(angle, Vector3.forward);
            yield return null;
        }
        isOn = !isOn;
        oo.IsSwitchOn = isOn;
        animCoroutine = null;
    }
}
