using UnityEngine;
using System.Collections;

public class koopa : MonoBehaviour {

	private	gameController	gameController;
	private	float			movimentoX;
	private	Animator		anime;
	private	Rigidbody2D		koopaRB;
	private	string			idMovimento;
	private	float			startTime, JourneyLenght;
	public	bool			facingRight;

	[Header("Positions")]
	public	Transform		objeto;
	public	Transform		posA;
	public	Transform		posB;
	public	float			speed;

	void Start () {
		koopaRB.GetComponent<Rigidbody2D> ();
		anime.GetComponent<Animator> ();
		objeto.position = posA.position;
		gameController = FindObjectOfType (typeof(gameController)) as gameController;
	}

	void Update () {
		if (gameController.currentState == gameState.PLAY) {
			float distancia = (Time.time - startTime) * speed;
			float journey = distancia / JourneyLenght;

			if (movimentoX > 0 && !facingRight) {
				Flip ();
			}
			if (movimentoX < 0 && facingRight) {
				Flip ();
			}

			switch(idMovimento) {
			case "AB":
				objeto.position = Vector3.Lerp (posA.position, posB.position, journey);		 
				if(objeto.position == posB.position) {
					movimentoBtoA();
				}
				break;

			case "BA" :
				objeto.position = Vector3.Lerp (posB.position, posA.position, journey);
				if(objeto.position == posA.position) {
					movimentoAtoB();
				}
				break;
			}
		} else if (gameController.currentState == gameState.WAIT) {
			koopaRB.gravityScale = 0;
			koopaRB.velocity = new Vector2 (0, 0);
			gameController.timer = false;
		}
	}

	void Flip() {
		facingRight = !facingRight;
		Vector3 theScale = transform.localScale;
		theScale.x *= -1;
		transform.localScale = theScale;
	}


	void movimentoAtoB()
	{
		idMovimento = "AB";
		startTime = Time.time;
		JourneyLenght = Vector3.Distance (posA.position, posB.position);
	}
	
	void movimentoBtoA()
	{
		idMovimento = "BA";
		startTime = Time.time;
		JourneyLenght = Vector3.Distance (posB.position, posA.position);
		
	}

}
