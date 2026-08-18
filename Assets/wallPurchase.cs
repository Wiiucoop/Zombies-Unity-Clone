using UnityEngine;
using System.Collections;


public class wallPurchase : MonoBehaviour {

	public int gunPrices;
	public GameObject guns;
	purchaseItem item;
	// Use this for initialization
	void Awake () {
		item.New (gunPrices, guns);
	}

	void OnTriggerStay(Collider other) {
		if (other.gameObject.tag == "Player")
		{
			if (Input.GetKeyDown("e"))
			{
				
				other.SendMessage("PurchaseGun", item, SendMessageOptions.RequireReceiver);
			}
			
		}
		
	}
}

public class purchaseItem {
	public int gunPrice = 0;
	public GameObject gun;

	public void New(int p, GameObject g)
	{
		gunPrice = p;
		gun = g;
	}
}
