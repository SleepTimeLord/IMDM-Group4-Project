using UnityEngine;
using UnityEngine.Rendering;

public class TeleportationItem : MonoBehaviour
{

    [SerializeField]
    Scene connectedScene;
    private Vector3 ogPos;
    private Quaternion ogRot;

    void Start()
    {
        // gets initial pos and rot
        ogPos = this.gameObject.transform.position;
        ogRot = this.gameObject.transform.rotation;
    }

    /// <summary>
    /// gets called in XRGrabInteractable in the Select Entered
    /// </summary>
    public void OnPickup()
    {
        AIOManager.Instance.Pickup(connectedScene, this.gameObject, connectedScene.vp, connectedScene.skybox, connectedScene.ambience);
    }

    /// <summary>
    /// gets called in XRGrabInteractable in the Select Exit
    /// </summary>
    public void OnDrop()
    {
        AIOManager.Instance.Drop(this.gameObject, ogPos, ogRot);
    }
}
