using JetBrains.Annotations;
using UnityEngine;

public class Exit : MonoBehaviour
{
    public GameObject character;
    public Vector3 posOfExit;
    public GameObject exitScene;
    public GameObject interactables;
    public GameObject audio;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("touched");
            exitScene.SetActive(true);
            interactables.SetActive(false);
            audio.SetActive(false);
            character.transform.position = posOfExit;
            AIOManager.Instance.currentScene.gameObject.SetActive(false);
        }
    }
}