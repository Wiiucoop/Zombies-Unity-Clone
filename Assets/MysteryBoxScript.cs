using UnityEngine;
using System.Collections;

public class MysteryBoxScript : MonoBehaviour {
	Animator controller;
	Animation animate;
	public bool openBox = false, boxIsOpen, canTakeWeapon, triggerWeapon;
	
	public GameObject[] guns;
	public int[] gunIndex;
	public int mysteryBoxPrice = 10;//
	public bool showMysteryBoxGUI = false;//
	public GUISkin mySkin;//
	public AudioClip boxMusic;
	int weaponIndex;//
	
	
	public int selectedWeapon = 0;
	public float timer;
	public int counter, counterCompare;
	public Transform gunPosition;
	
	// Use this for initialization
	void Start () {
		controller = GetComponentsInChildren<Animator>()[0];
		animate = GetComponentsInChildren<Animation>()[0];
		
	}
	
	// Update is called once per frame
	void FixedUpdate () 
	{
		if(openBox)
		{
			canTakeWeapon = false;
			openBox = false;
			triggerWeapon = true;
			OpenMysteryBox();
			
		}
		
		else if((controller.GetCurrentAnimatorStateInfo(0).IsName("LidOpen")) || animate.IsPlaying("liftAnim"))
		{
			timer += Time.deltaTime;
			if(timer < 4.0f && counter < counterCompare)
			{
				counter++;
				
			}
			else if (counter == counterCompare)
			{
				counter = 0;
				RandomizeWeapon();
				counterCompare++;
			}
			else if (triggerWeapon)
			{
				canTakeWeapon = true;
				triggerWeapon = false;
			}
			guns[selectedWeapon].transform.position = gunPosition.transform.position;
		}
		else if(boxIsOpen)
		{
			CloseLid();
			counter = 0;
			counterCompare = 0;
			timer = 0;
			if(!animate.IsPlaying("liftAnim") && !animate.IsPlaying("LidClose"))
				boxIsOpen = false;
			
		}
		
	}
	
	public void OpenMysteryBox()
	{
		OpenLid ();
		RunGunMovement();
		GetComponent<AudioSource>().clip = boxMusic;
		GetComponent<AudioSource>().Play ();
		boxIsOpen = true;
	}
	
	void OpenLid()
	{
		controller.Play("LidOpen");
	}
	
	void CloseLid()
	{
		controller.Play("LidClose");
		//boxIsClosing = true;
	}
	
	void RunGunMovement()
	{
		animate.Play ();
	}
	void RandomizeWeapon()
	{
		
		int rand = Random.Range(0, guns.Length);
		while(rand == selectedWeapon)
		{
			rand = Random.Range(0, guns.Length);
		}
		selectedWeapon = rand;
		
		
		for(int i = 0; i < guns.Length; i++)
		{
			if(i != selectedWeapon)
				guns[i].SetActive(false);
		}
		guns[selectedWeapon].SetActive(true);
		guns[selectedWeapon].transform.position = gunPosition.transform.position;
	}
	
	void OnGUI()
	{
		GUI.skin = mySkin;
		GUIStyle style1 = mySkin.customStyles[0];
		if (showMysteryBoxGUI)
		{
			GUI.Label(new Rect(Screen.width - (Screen.width / 1.7f), Screen.height - (Screen.height / 1.4f), 800, 100), "Press key << E >> to open box  $" + mysteryBoxPrice, style1);
		}
		if (canTakeWeapon)
		{
			GUI.Label(new Rect(Screen.width - (Screen.width / 1.7f), Screen.height - (Screen.height / 1.4f), 800, 100), "Press key << E >> to take weapon", style1);
		}
		
	}
	
	void OnTriggerStay(Collider other) {
		if (other.tag == "Player")
		{
			if (!boxIsOpen)
			{
				showMysteryBoxGUI = true;
			}
			else
				showMysteryBoxGUI = false;
			
			if (Input.GetKeyDown("e") && GameManagement.playerCash >= mysteryBoxPrice && !boxIsOpen && !openBox)
			{
				GameManagement.playerCash-= mysteryBoxPrice;
				openBox = true;
			}
			
			if(canTakeWeapon && Input.GetKeyDown("e"))
			{
				WeaponManager manager = FindObjectOfType<WeaponManager>();
				
				manager.DeselectWeapon();
				manager.weaponsInUse[manager.weaponToSelect] = manager.weaponsInGame[gunIndex[selectedWeapon]];
				canTakeWeapon = false;
				/*
				if (setElement == 8)
				{
					Pickup pickupGOW1 = hit.transform.GetComponent<Pickup>();
					addStickGrenades(pickupGOW1.amount);
				}
				*/
				for(int i = 0; i < guns.Length; i++)
				{
					guns[i].SetActive(false);
				}
				CloseLid();
				
			}
		}
	}
	void OnTriggerExit(Collider other) {
		if (other.tag == "Player")
		{
			showMysteryBoxGUI = false;
			canTakeWeapon = false;
		}
	}
}

