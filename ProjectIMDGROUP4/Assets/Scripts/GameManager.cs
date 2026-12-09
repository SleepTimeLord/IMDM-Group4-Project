using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public GameObject objOne;
    public GameObject objTwo;
    public GameObject objThree;
    public bool firstItem = false;
    public bool secondItem = false;
    public bool thirdItem = false;

    public AudioClip[] scientistIntro;
    public AudioClip[] finishedGame;

    private void Awake() 
    {
        if (Instance != null && Instance != this) 
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        AudioPlayer.Instance.PlaySound(scientistIntro, AudioPlayer.Instance.ResetTimer);    
    }

    public void ObtainItem(GameObject itemObtained)
    {
        if (objOne == itemObtained)
        {
            firstItem = true;
            Destroy(itemObtained);
        }
        else if (objTwo == itemObtained)
        {
            secondItem = true;
            Destroy(itemObtained);
        }
        else if(objThree == itemObtained)
        {
            thirdItem = true;
            Destroy(itemObtained);
        }
        else
        {
            Debug.Log("That is not an item");
        }
        AudioPlayer.Instance.ResetTimer();
        GameFinished();
    }

    public void GameFinished()
    {
        if (firstItem && secondItem && thirdItem)
        {
            AudioPlayer.Instance.PlaySound(finishedGame);
            Debug.Log("you finished the gj man");
        }
        else
        {
            Debug.Log("you are not finished");
        }
    }
}
