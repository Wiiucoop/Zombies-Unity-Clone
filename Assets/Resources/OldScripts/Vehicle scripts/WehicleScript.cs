using UnityEngine;
using System.Collections;

public class WehicleScript : MonoBehaviour
{
    /**
    *  This script must be placed on vehicle model! 
    * Simply create box (turn off renderer and make it as trigger), 
    * after that you must make this box as a child of vehicle (parent)! 
    * Place somewhere on the vehicle model, where you will activate it!
    * Script made by OMA [www.armedunity.com]
    **/
    private GameObject weaponCamera;  			// drag and drop player camera from Hierarchy to Inspector window!
    public GameObject vehicleCam;
    public Transform vehicleCameraTarget;
    public GameObject vehicle;
    private GameObject Player;
    public Transform GetOutPosition;  					// Empty game object, where player will get out of the vehicle
    public string VehicleControllScript = "ScriptName"; 	// Just write script name, which controls vehicle movement (controller script).  
    private bool opened = false;
    private float waitTime = 1; 					// leave it as 1 
    private bool temp = false;
    private GameObject mainCamera;

    void Start()
    {
        vehicleCam.GetComponent<Camera>().enabled = false;
        if (vehicle.GetComponent<CarController>()) vehicle.GetComponent<CarController>().controlsEnabled = false;
        if (vehicle.GetComponent<HelicopterController>()) vehicle.GetComponent<HelicopterController>().controlsEnabled = false;
        vehicleCam.GetComponent<AudioListener>().enabled = false;
    }

    void Update()
    {

        Player = GameObject.FindWithTag("Player");
        mainCamera = GameObject.FindWithTag("MainCamera");
        weaponCamera = GameObject.FindWithTag("WeaponCamera");


        if ((Input.GetKeyDown("e")) && opened && !temp)
        {
            GetOut();
            opened = false;
            temp = false;
        }
    }

    void Action()
    {
        if (!opened && !temp)
        {
            GetIn();
            opened = true;
            temp = true;
            //yield return new WaitForSeconds(waitTime);
            temp = false;
        }
    }
    void GetIn(){
	VehicleCamera changeTarget = vehicleCam.transform.GetComponent<VehicleCamera>();
	changeTarget.target = vehicleCameraTarget;
	//Player.BroadcastMessage("LightOff");
	
	// Disable all script behaviours on Player (Essentially deactivating player control)
	Component[] coms = Player.GetComponentsInChildren<MonoBehaviour>();
	foreach(var b in coms) {
		MonoBehaviour p = b as MonoBehaviour;
		if (p)
			p.enabled = false;
	}
	
	// Disable all renderers
	Renderer[] gos= Player.GetComponentsInChildren<Renderer>();
	foreach( Renderer go in gos){
		go.enabled = false;
    }
	
	// Disable all cameras
	Camera[] cam= Player.GetComponentsInChildren<Camera>();
	foreach( Camera c in cam){
		c.enabled = false;
    }
	
	Player.transform.parent = vehicle.transform;
	Player.transform.position = vehicleCameraTarget.transform.position;
	Player.GetComponent<Rigidbody>().isKinematic = true;
	Player.GetComponent<Collider>().isTrigger = true;
	weaponCamera.GetComponent<Camera>().enabled = false;
	weaponCamera.GetComponent<AudioListener>().enabled = false;
	mainCamera.GetComponent<Camera>().enabled = false;
	vehicleCam.GetComponent<Camera>().enabled = true;
    if (vehicle.GetComponent<CarController>()) vehicle.GetComponent<CarController>().controlsEnabled = true;
    if (vehicle.GetComponent<HelicopterController>()) vehicle.GetComponent<HelicopterController>().controlsEnabled = true;
	vehicleCam.GetComponent<AudioListener>().enabled = true;
}
    void GetOut()
    {

        // Enable all script behaviours on Player (Essentially deactivating player control)
        Component[] coms = Player.GetComponentsInChildren<MonoBehaviour>();
        foreach (var b in coms)
        {
            MonoBehaviour p = b as MonoBehaviour;
            if (p)
                p.enabled = true;
        }

        // Enable all renderers
        Renderer[] gos = Player.GetComponentsInChildren<Renderer>();
        foreach (Renderer go in gos)
        {
            go.enabled = true;
        }

        // Enable all cameras
        Camera[] cam = Player.GetComponentsInChildren<Camera>();
        foreach (Camera c in cam)
        {
            c.enabled = true;
        }

        Player.transform.parent = null;
        Player.GetComponent<Rigidbody>().isKinematic = false;
        Player.GetComponent<Collider>().isTrigger = false;
        Player.transform.position = GetOutPosition.transform.position;
        weaponCamera.GetComponent<Camera>().enabled = true;
        weaponCamera.GetComponent<AudioListener>().enabled = true;
        mainCamera.GetComponent<Camera>().enabled = true;
        vehicleCam.GetComponent<Camera>().enabled = false;
        vehicleCam.GetComponent<AudioListener>().enabled = false;
        if (vehicle.GetComponent<CarController>()) vehicle.GetComponent<CarController>().controlsEnabled = false;
        if (vehicle.GetComponent<HelicopterController>()) vehicle.GetComponent<HelicopterController>().controlsEnabled = false;
    }

}