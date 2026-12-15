using UnityEngine;
using UnityEngine.Rendering;

public class AIOManager : MonoBehaviour {
	public static AIOManager Instance { get; private set; }
	public Camera camera;
	public Volume globalVolume;
	public GameObject[] itemList;
	[Header("Main Scene")]
	public Scene mainScene;

	public Scene currentScene;
	public AudioSource ambiencePlayer;
	public GameObject player;
	public Vector3 posBeforeTp;

	private int changeFOV = 0;
	private float fov;

	// 0 = nothing held
	// 1 = whatever
	// 2 = whatever
	// 3 = whatever
	//public static int currentlyHeld = 0;

    private void Awake() 
    {
        if (Instance != null && Instance != this) 
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

	void Start() {
		itemList = GameObject.FindGameObjectsWithTag("Interactable");
		currentScene = mainScene;

		fov = camera.fieldOfView;
	}

	/// <summary>
	/// basically change to this specific items scene and do whatever is done when pickup item
	/// makes it so we can just change this one script and I dont have to keep copy and pasting
	/// this is called in the transferable item XRGrabInteractable
	/// </summary>
	public void Pickup(Scene scene, GameObject itemGrabbing, VolumeProfile vp, Material skybox, AudioClip audio)
	{
		// hides the rest of the items except for the chosen item
		foreach(GameObject item in itemList)
		{
			if (item == itemGrabbing) continue;
			item.SetActive(false);
		}
		posBeforeTp = player.transform.position;

		// change to scene connected to the item player is grabbing
		SceneTransition(vp, scene, skybox, audio);
	}

	/// <summary>
	/// make it soe that its not a parent of anything so when you drop
	/// the teleportation item the tranferable item doesnt disappear as well
	/// this is called in the transferable item XRGrabInteractable
	/// </summary>
	/// <param name="itemGrabbing"></param>
	public void PickupTranferableItem(GameObject itemGrabbing)
	{

		itemGrabbing.transform.SetParent(null);
	}

	public void DropTranferableItem(GameObject itemGrabbing)
	{
		// set the transferable item that you are dropping to the curr scenes
		// list of objects so it can diappear with that scene
		itemGrabbing.transform.SetParent(currentScene.sceneItemsContainer.transform);
	}

	/// <summary>
	/// when drop item go back to the main scene and do whatever. Gets called in 
	/// TeleportationItem.cs 
	/// </summary>
	public void Drop(GameObject itemDropping, Vector3 ogPos, Quaternion ogRot)
	{
		// put item back in its og pos and rot
		itemDropping.transform.localPosition = ogPos;
		itemDropping.transform.localRotation = ogRot;

		// change scene to mainscene 
		SceneTransition(mainScene.vp, mainScene, mainScene.skybox, mainScene.ambience);
		player.transform.position = posBeforeTp;

		// set active every item
		foreach(GameObject item in itemList)
		{
			if (item.activeSelf) continue;
			item.SetActive(true);
		}
	}

	/// <summary>
	/// transition to chosen scene
	/// </summary>
	private void SceneTransition(VolumeProfile vp, Scene newScene, Material skybox, AudioClip ambience)
	{
		// trigger audio reset
		AudioPlayer.Instance.ResetTimer();

		// transition animation or something
		TimeTravelTransition();

		// stop any audio from audioplayer
		AudioPlayer.Instance.StopSound();

		Scene oldScene = currentScene;
		// change cur scene to newScene
		currentScene = newScene;
		currentScene.EnableScene();
		oldScene.DisableScene();
		
		if (currentScene.doesTeleport)
		{
			player.transform.position = currentScene.teleportPos;
		}

		// change vp for scene
		globalVolume.sharedProfile = vp;

		// change skybox of the camera if there is a skybox
		RenderSettings.skybox = skybox;

		// change the ambience 
        ambiencePlayer.clip = ambience;
        ambiencePlayer.Play();
		ambiencePlayer.volume = Mathf.Clamp01(newScene.volume);
	}

	/// <summary>
	/// is basically the transition when you travel to different scenes
	/// TODO: implement this
	/// </summary>
	private void TimeTravelTransition()
	{
		changeFOV = 1;
		// add transition distrotion or something. maybe use gobal volume for this
		// idk its up to who wants to do this

		// audio when transition idk 
		return;	
	}

	// Update is called once per frame
	void Update() {
		// TODO: maybe change idk though i think its designers choice
		// transition method idk what we wanna do its like a 
		// design thing tbh
		if (changeFOV > 0) {
			changeFOV++;
			if (changeFOV > 500) {
				changeFOV = 0;
				camera.fieldOfView = fov;
			} else {
				camera.fieldOfView += 0.1f;
			}
		}
	}
}