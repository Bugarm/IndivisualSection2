using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRSimpleInteractable), typeof(Rigidbody))]
public class BoltScrew : MonoBehaviour
{
    [SerializeField, Min(0.1f)] float seconds = 1.2f;
    [SerializeField, Min(1)] int turns = 3;
    [SerializeField, Min(0.01f)] float travel = 0.1f;
    [SerializeField]private ObjectOptions objectOptions;

    public bool Removed { get; private set; }
    Rigidbody body;
    Vector3 start;
    Quaternion rotation;
    float progress;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        start = transform.localPosition;
        rotation = transform.localRotation;
    }


    private void OnTriggerStay(Collider other)
    {
        if(!other.CompareTag("Drill") || Removed) return;

        // Local forward points out of the cover, through the screw head.
        progress = Mathf.MoveTowards(progress, 1f, Time.deltaTime / seconds);
        transform.localPosition = start + rotation * -Vector3.right * (travel * progress);
        transform.localRotation = rotation * Quaternion.AngleAxis(-360f * turns * progress, Vector3.right);
        if (progress < 1f) return;

        Removed = true;
        body.isKinematic = false;
        body.useGravity = true;
        body.AddForce(transform.forward * 0.35f, ForceMode.VelocityChange);
        objectOptions.RemoveBolt();
    }
}
