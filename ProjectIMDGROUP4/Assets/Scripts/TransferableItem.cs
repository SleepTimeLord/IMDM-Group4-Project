using UnityEngine;

public class TransferableItem : MonoBehaviour
{
    [SerializeField]
    private Scene orginalScene;
    [SerializeField]
    private Vector3 ogPos;
    [SerializeField]
    private Quaternion ogRot;
    [SerializeField]
    private Rigidbody rb;

    void Awake()
    {
        ogPos = transform.position;
        ogRot = transform.rotation;
        transform.SetPositionAndRotation(ogPos, ogRot);
        rb.constraints = RigidbodyConstraints.FreezeAll;

        if (rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Container"))
        {
            GameManager.Instance.ObtainItem(this.gameObject);
        }
    }

    /// <summary>
    /// whenever enabled resets to original transform if in its home scene
    /// </summary>
    void OnEnable()
    {
        if (orginalScene == AIOManager.Instance.currentScene)
        {
            transform.SetPositionAndRotation(ogPos, ogRot);
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }
        else
        {
            rb.constraints = RigidbodyConstraints.None;
        }
    }

    /// <summary>
    /// gets called in XRGrabInteractable in Select Entered
    /// </summary>
    public void OnPickup()
    {
        // unfreeze physics when grabbed so XRGrabInteractable can move it freely
        rb.constraints = RigidbodyConstraints.None;
        AIOManager.Instance.PickupTranferableItem(this.gameObject);
    }

    /// <summary>
    /// gets called in XRGrabInteractable in Select Exited
    /// </summary>
    public void OnDrop()
    {
        AIOManager.Instance.DropTranferableItem(this.gameObject);
    }
}