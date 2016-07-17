using UnityEngine;
using System.Collections;

public class interactionBlock : MonoBehaviour {

	public	GameObject	activeBlock, inactiveBlock, prefabRed, prefabGreen;
	public	Transform	spawn;
	private	bool		action;
	public	bool		active, inactive;
	private	Player		Player;

	void Start () {
		Player = FindObjectOfType (typeof(Player)) as Player;
		activeBlock.SetActive (true);
		inactiveBlock.SetActive (false);
		active = true;
	}
	public void interacao () {
		if (!action) {
			activeBlock.SetActive (false);
			inactiveBlock.SetActive (true);
			if (Player.Tall == false) {
				GameObject tempPrefab1 = Instantiate (prefabRed) as GameObject;
				tempPrefab1.transform.position = spawn.position;
				tempPrefab1.GetComponent<Rigidbody2D> ().AddForce (new Vector2 (50, 150));

			} else if(Player.Tall == true ) {
				GameObject tempPrefab2 = Instantiate (prefabGreen) as GameObject;
				tempPrefab2.transform.position = spawn.position;
				tempPrefab2.GetComponent<Rigidbody2D> ().AddForce (new Vector2 (50, 150));
			}
			action = true;
			active = false;
			inactive = true;

			if (inactive == true && active == false) {
				soundController.playSound (soundFX.NONEBLOCK);
			}
		}
	}
}