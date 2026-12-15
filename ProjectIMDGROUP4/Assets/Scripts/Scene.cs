using UnityEngine;
using UnityEngine.Rendering;

public class Scene : MonoBehaviour
{
    public GameObject[] itemsInScene;
    public GameObject sceneItemsContainer;
    public GameObject sceneGO;
    public VolumeProfile vp;
    public Material skybox;
    public AudioClip ambience;
    public float volume;
    public bool doesTeleport;
    public Vector3 teleportPos;

    public void EnableScene()
    {
        Debug.Log($"Enabled item {gameObject.name}");
        foreach (GameObject item in itemsInScene)
        {
            item.SetActive(true);
        }

        sceneGO.SetActive(true);
    }

    public void DisableScene()
    {
        Debug.Log($"Disabled item {gameObject.name}");
        foreach (GameObject item in itemsInScene)
        {
            item.SetActive(false);
        }

        sceneGO.SetActive(false);
    }
}
