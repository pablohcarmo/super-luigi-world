using UnityEngine;
using System.Collections;

public class hit : MonoBehaviour {

	private	movements	movements;
	private	Animator	anime;
	private	bool		HIT;

	void Start () {
		movements = FindObjectOfType (typeof(movements)) as movements;
		anime = GetComponent<Animator> ();
	}
	
	void OnCollisionEnter2D(Collision2D col) {
	if (col.gameObject.tag == "Player") {
			float y = col.transform.position.y;
			if(y > transform.position.y) {
				if(!HIT) {
					HIT = true;
					soundController.playSound (soundFX.KICK);
					col.gameObject.SendMessage("impulse", SendMessageOptions.DontRequireReceiver);
					movements.hit = true;
					anime.SetBool("hit", true);
					Invoke("Destroy", 0.5f);
				}
			} else {
				soundController.playSound (soundFX.POWERDOWN);
				col.gameObject.SendMessage("getDamage", SendMessageOptions.DontRequireReceiver);
			}
		}
	}

	void Destroy(){
		Destroy (this.gameObject);
	}
}