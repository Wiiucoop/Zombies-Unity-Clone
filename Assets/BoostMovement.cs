using UnityEngine;
using System.Collections;

public class BoostMovement : MonoBehaviour {
	public float speed = 6;
	public float jumpSpeed = 8;
	public float gravity = 20;
	public float boostForce = 8;
	public float groundDashForce = 8;
	public float airDashForce = 16;
	public float mass = 1;
	public float dashTimer = 0;
	public float dashDelay = 1f;

	public bool isGrounded = true;
	public bool usedBoost = false;

	private Vector3 impact = Vector3.zero;
	private Vector3 moveDirection = Vector3.zero;

	CharacterController controller;


	// Use this for initialization
	void Start () {
		controller = GetComponent <CharacterController> ();
		Cursor.lockState = CursorLockMode.Locked;
    	Cursor.visible = false;
	}
	
	// Update is called once per frame
	void Update () 
	{ 
		//update collision flags to determine if the controller is touching the ground
		//CollisionFlags flags = controller.Move (moveDirection * Time.deltaTime);
		isGrounded = (/*flags &*/ CollisionFlags.CollidedBelow) != 0;

		if(isGrounded)
		{
			//can only move control direction while on ground
			//moveDirection = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
			//moveDirection = transform.TransformDirection(moveDirection);
			//moveDirection *= speed;

			//if (Input.GetKeyDown ("space")) 
			//{
				//moveDirection.y = jumpSpeed;
			//}
			//boost can be used once per jump, resets on ground
			usedBoost = false;
		}
		else if(!isGrounded)
		{
			if(Input.GetKeyDown ("space") && !usedBoost)
			{
				Boost (); 
			}
		}

		//wait for player to press left shift to dash, can be done in air or on ground
		if(Input.GetKeyDown("left shift") && dashTimer <= 0)
		{
			Dash ();
		}
		//apply impact force on the controller
		if (impact.magnitude > 0.2F) 
		{
			controller.Move(impact * Time.deltaTime);
		}

		// consumes the impact energy each cycle
		impact = Vector3.Lerp(impact, Vector3.zero, 5 * Time.deltaTime);

		// Apply gravity
		//moveDirection.y -= gravity * Time.deltaTime;

		//cool off timer for dash
		if(dashTimer > 0)
			dashTimer -= Time.deltaTime;

	}
	void Dash()
	{
		//dash can always be used in the air, but only sideways and backwards when on the ground
		if(!isGrounded || (isGrounded && (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D))))
		{
			moveDirection = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
			moveDirection = transform.TransformDirection(moveDirection);
			AddImpact(new Vector3 (moveDirection.x,0,moveDirection.z), isGrounded ? groundDashForce : airDashForce);
			dashTimer = dashDelay;
		}
	}

	void Boost()
	{
		usedBoost = true;
		moveDirection.y = boostForce;
	}

	void Awake ()
	{
		CharacterController controller = GetComponent<CharacterController>();
		if(!controller)
			gameObject.AddComponent <CharacterController>();
	}

	public void AddImpact(Vector3 dir, float force)
	{
		dir.Normalize();
		if (dir.y < 0) 
			dir.y = -dir.y; // reflect down force on the ground
		impact += dir.normalized * force / mass;
	}

}





