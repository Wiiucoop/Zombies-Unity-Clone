using UnityEngine;
using System.Collections;

public class KraftAKickMachine : MonoBehaviour {
	bool showPerkMachineGUI = false;
	public int kraftAKickPrice;
	public GUISkin mySkin;
	public AudioClip vendingSound;
	public GameObject[] runningObjects;
	public ParticleSystem smoke;
	bool inUse = false;
	float timer = 0f;
	
	// Use this for initialization
	void Start () {
		SetEffects (false);

	}
	
	// Update is called once per frame
	void FixedUpdate () {
		if(inUse && timer < 3)
		{
			timer+= Time.deltaTime;
			if(timer >3)
			{
				inUse = false;
				timer = 0f;
				SetEffects (false);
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
			          "Press key << E >> to upgrade weapon  $" + kraftAKickPrice, style1);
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
			
			if(Input.GetKeyDown ("e") && GameManagement.playerCash >= kraftAKickPrice && showPerkMachineGUI && !inUse)
			{
				GameManagement.playerCash -= kraftAKickPrice;
				inUse = true;
				SetEffects(true);

				
				GetComponent<AudioSource>().PlayOneShot(vendingSound, 1.0f / GetComponent<AudioSource>().volume);
				
				//other.SendMessage("GivePlayerPerk", "jug");
			}
		}
	}

	void SetEffects(bool set)
	{
		foreach(GameObject gObject in runningObjects)
		{
			gObject.SetActive(set);

		}
	}
}
