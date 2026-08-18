using UnityEngine;
using System.Collections;

public class ZombieController : MonoBehaviour {


	Transform player;               // Reference to the player's position.
	public float playerHealth;      // Reference to the player's health.
	float enemyHealth;        // Reference to this enemy's health.
	UnityEngine.AI.NavMeshAgent nav;               // Reference to the nav mesh agent.
	Animator controller;
	
	void Awake ()
	{
		// Set up the references.
		player = GameObject.FindGameObjectWithTag ("Player").transform;
		//playerHealth = player.GetComponent <PlayerHealth> ();
		//enemyHealth = GetComponent <EnemyHealth> ();
		nav = GetComponent <UnityEngine.AI.NavMeshAgent> ();
		controller = GetComponentInParent<Animator> ();
	}
	
	
	void Update ()
	{
		// If the enemy and the player have health left...
		if(playerHealth > 0)
		{
			// ... set the destination of the nav mesh agent to the player.
			nav.SetDestination (player.position);
		}
		// Otherwise...
		else
		{
			// ... disable the nav mesh agent.
			nav.enabled = false;
		}

		controller.SetFloat ("speed", Mathf.Abs (nav.velocity.x) +Mathf.Abs (nav.velocity.z) );
	} 

}