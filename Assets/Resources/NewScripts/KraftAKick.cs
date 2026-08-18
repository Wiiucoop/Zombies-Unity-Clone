using UnityEngine;
using System.Collections;

public class KraftAKick : MonoBehaviour {
	bool showPerkMachineGUI = false;
	public int KraftAKickPrice;
	public GameObject[] effectObjects;
	public GUISkin mySkin;
	public AudioClip vendingSound, dingSound;
	bool inUse = false;
	float timer = 0f;
	
	Animator controller;
	Animation animate;
	WeaponManager weaponManagerRef;
	public Transform weaponPosition;
	Rigidbody gun;
	bool dingSoundActive = false;
	
	// Use this for initialization
	void Start () {
		TriggerEffects (false);
		
		controller = GetComponentsInChildren<Animator>()[0];
		animate = GetComponentInChildren<Animation>();
		weaponManagerRef = GameObject.FindWithTag ("Player").GetComponentsInChildren<WeaponManager> ()[0];
		
		
	}
	
	// Update is called once per frame
	void FixedUpdate () {
		if(inUse)
		{
			timer+= Time.deltaTime;
			
			if(timer >2 && !dingSoundActive)
			{
				GetComponent<AudioSource>().PlayOneShot(dingSound, 1.0f / GetComponent<AudioSource>().volume);
				dingSoundActive = true;
			}
			else if(timer > 3 && !controller.GetBool("GunUpgraded"))
			{
				TriggerEffects (false);
				controller.SetBool("GunUpgraded",true);
				
				gun.gameObject.SetActive(true);
				//inUse = false;
				//timer = 0f;
			}
			else if(timer <16)
			{
				gun.transform.position = weaponPosition.position;
			}
			else if (timer > 18)
			{
				inUse = false;
				timer = 0f;
				controller.SetBool("GunUpgraded",false);
				
				if(gun != null)
					Destroy(gun);
				dingSoundActive = false;
				GetComponent<AudioSource>().Stop();
			}
			
		}
	}
	
	void OnGUI()
	{
		GUI.skin = mySkin;
		GUIStyle style1 = mySkin.customStyles[0];
		if (showPerkMachineGUI)
		{
			GUI.Label(new Rect(Screen.width - (Screen.width / 1.7f), 
			                   Screen.height - (Screen.height / 1.4f), 800, 100), 
			          "Press key << E >> to upgrade weapon  $" + KraftAKickPrice, style1);
		}
		
	}
	
	void OnTriggerStay(Collider other)
	{
		if(other.tag == "Player")
		{
			if(!inUse)
				showPerkMachineGUI = true;
			else
				showPerkMachineGUI = false;
			
			if(Input.GetKeyDown ("e") && GameManagement.playerCash >= KraftAKickPrice && showPerkMachineGUI && !inUse)
			{
				TriggerEffects (true);
				GameManagement.playerCash -= KraftAKickPrice;
				inUse = true;
				
				GetComponent<AudioSource>().PlayOneShot(vendingSound, 1.0f / GetComponent<AudioSource>().volume);
				
				gun = weaponManagerRef.PutWeaponInKAK(weaponPosition);
				gun.gameObject.SetActive(false);
				
				
			}
		}
	}
	
	void TriggerEffects(bool set)
	{
		foreach(GameObject effects in effectObjects)
		{
			effects.SetActive(set);
		}
	}
}

