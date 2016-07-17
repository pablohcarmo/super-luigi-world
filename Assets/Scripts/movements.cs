using UnityEngine;
using System.Collections;

public class movements : MonoBehaviour {

	private	Animator	anime;
	public	float		speed;
	private	Rigidbody2D	objectRB;
	public	bool		doFlip, hit;

	void Start () {
		anime = GetComponent<Animator> ();
		objectRB = GetComponent<Rigidbody2D> ();
	}

	void FixedUpdate () {
		if (gameController.currentState == gameState.PLAY) {
			anime.speed = 1;
			if(!hit) {
				objectRB.velocity = new Vector2 (speed, objectRB.velocity.y);
			}
		} else if(gameController.currentState == gameState.WAIT) {
			anime.speed = 0;
		}
	}

	void OnTriggerEnter2D(Collider2D col) {
		if (col.tag != "Player" && col.tag != "Coin") {
			speed *= - 1;
			if (doFlip) {
				Flip ();
			}
		}
	}

	void Flip() {
		Vector3 theScale = transform.localScale;
		theScale.x *= -1;
		transform.localScale = theScale;	
	}
}