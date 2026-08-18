using UnityEngine;
using System.Collections;

public class Juggernog : MonoBehaviour {
	bool showPerkMachineGUI = false;
	public int jugPerkPrice;
	public GUISkin mySkin;
	public AudioClip vendingSound;

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void OnGUI()
	{
		GUI.skin = mySkin;
		GUIStyle style1 = mySkin.customStyles[0];
		if (showPerkMachineGUI)
		{
			GUI.Label(new Rect(Screen.width - (Screen.width / 1.7f), Screen.height - (Screen.height / 1.4f), 800, 100), "Press key << E >> to buy soda  $" + jugPerkPrice, style1);
		}
		
	}
	/*
	void OnTriggerStay(Collider other) {
		if (other.tag == "Player")
		{
			if (!GameManagement.player1HasJug)
			{
				showPerkMachineGUI = true;
			}
			else
				showPerkMachineGUI = false;
			
			if (Input.GetKeyDown("e") && GameManagement.playerCash >= jugPerkPrice && showPerkMachineGUI)
			{
				GameManagement.playerCash-= jugPerkPrice;
				GameManagement.player1HasJug = true;
				if(other.tag == "Player")
					other.SendMessage("GivePlayerPerk","jug");

				GetComponent<AudioSource>().PlayOneShot(vendingSound, 1.0f / GetComponent<AudioSource>().volume);

			}
		}
	}*/
}
