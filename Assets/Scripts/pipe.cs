using UnityEngine;
using System.Collections;

public class pipe : MonoBehaviour {

	private	Player			Player;
	private	Collider2D		colPipe;
	public	BoxCollider2D	useCollider, useCollider2;

	void Start () {
		colPipe = GetComponent<BoxCollider2D> ();
		Player = FindObjectOfType (typeof(Player)) as Player;
	}

	void OnCollisionStay2D(Collision2D col) {
		if (col.gameObject.tag == "Player") {
			if(Player.downGrade  == true) {
				Player.pipeTravel = true;
				colPipe.enabled = false;
				useCollider2.enabled = false;
				useCollider.enabled = false;
				Player.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "segundoPlano";
				soundController.playSound (soundFX.PIPETRAVEL);
				Invoke ("nextScene", 5);
			}
		}
	}

	void OnCollisionExit2D(Collision2D col) {
		Player.pipeTravel = false;
	}

	void nextScene() {
		Application.LoadLevel ("game2");
	}
}
