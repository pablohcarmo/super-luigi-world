using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Player : MonoBehaviour {

	private	Animator 		playerAnime;
	private Rigidbody2D		playerRB;
	private	float			movimentoX;
	private float			movimentoY;
	private	gameController	gameController;
	private	soundController	soundController;

	[Header("Settings")]
	public	bool			pipeTravel;
	public	int 			coins;
	public	int				lives;
	public	Text 			coinsText;
	public	Text			livesText;
	public	float			speed;
	public	float			forceJump;
	public	Transform		groundCheck;
	public	LayerMask		whatIsGround;
	private	float			speedX, speedY; //Armazena valor da velocidade X e Y
	private	bool			waitToPlay;
	public	GameObject		interactionObject;

	[Header("Movements")]
	public	bool			swim;
	public	bool			water;
	public	bool			wall;
	public	bool			grounded;
	public	bool			downGrade;
	public	bool			run;
	public	bool			facingRight;
	public	bool			Tall;

	[Header("Dialogues and Texts")]
	public	GameObject		dialogueBlock;
	public	bool			dialogue;
	public	GameObject		textField;
	public	Image		box;

	[Header("Small Colliders")]
	public	GameObject		SColliders;
	public	GameObject		SColliderDownGrade;
	public	GameObject		SColliderStanding;
	public	GameObject		SWallCheckDownGrade;
	public	GameObject		SWallCheck;

	[Header("Tall Colliders")]
	public	GameObject		TColliders;
	public	GameObject		TColliderDownGrade;
	public	GameObject		TColliderStanding;
	public	GameObject		TWallCheckDownGrade;
	public	GameObject		TWallCheck;

	void Start () {
		soundController = FindObjectOfType (typeof(soundController)) as soundController;
		gameController = FindObjectOfType (typeof(gameController)) as gameController;
		livesText.text = "5";
		coinsText.text = "0";
		gameController.timer = true;
		box.gameObject.SetActive (false);
		textField.SetActive (false);
		playerAnime = GetComponent<Animator> ();
		playerRB = GetComponent<Rigidbody2D> ();

		TColliders.SetActive (Tall);
		SColliders.SetActive (!Tall);

		if (water) {
			playerRB.gravityScale = 0.5f;
			forceJump /= 2;
		}

		if (Tall) {
			playerAnime.SetLayerWeight(1,1);
		} else {
			playerAnime.SetLayerWeight(1,0);
		}
	}

	void Update() {
		if (gameController.currentState == gameState.PLAY) {
			livesText.text = lives.ToString ();
			gameController.timer = true;

			//INPUTS
			movimentoX = Input.GetAxis ("Horizontal");
			movimentoY = Input.GetAxisRaw ("Vertical");

			//PARÂMETROS ANIMATOR
			playerAnime.SetBool ("swim", swim);
			playerAnime.SetBool ("water", water);
			playerAnime.SetBool ("lowered", downGrade);
			playerAnime.SetBool ("grounded", grounded);
			playerAnime.SetFloat ("speedY", playerRB.velocity.y);

			//COLISORES GRANDES
			TColliderDownGrade.SetActive (downGrade);
			TColliderStanding.SetActive (!downGrade);
			TWallCheck.SetActive (!downGrade);

			//COLISORES PEQUENOS
			SColliderDownGrade.SetActive (downGrade);
			SWallCheck.SetActive (!downGrade);
			SColliderStanding.SetActive (!downGrade);

			if (movimentoX > 0 && !facingRight) {
				Flip ();
			}
			if (movimentoX < 0 && facingRight) {
				Flip ();
			}
			if (movimentoY < 0) {
				downGrade = true;
			} else {
				downGrade = false;
			}

			if(!water){
				if (movimentoX != 0 && grounded) {
					playerAnime.SetBool ("walk", true);
				} else {
					playerAnime.SetBool ("walk", false);
				}
				if (Input.GetButtonDown ("Jump") && grounded) {
					soundController.playSound (soundFX.JUMP);
					playerRB.AddForce (new Vector2 (0, forceJump));
				}
			//} else if(water && swim) {
			} else {

				playerAnime.SetBool ("swim", true);
				if (Input.GetButtonDown ("Jump")) {
					playerRB.velocity = new Vector2(0,0);
					soundController.playSound (soundFX.SWIM);
					playerRB.AddForce (new Vector2 (0, forceJump));
				}
			}


		} else if (gameController.currentState == gameState.WAIT) {
			playerRB.gravityScale = 0;
			playerRB.velocity = new Vector2 (0, 0);
			gameController.timer = false;

			if (dialogue && Input.GetKeyDown (KeyCode.C)) {
				StartCoroutine ("enabledialogueBox");
			}
		}
	}

	void FixedUpdate() {
		if (gameController.currentState == gameState.PLAY) {
			if(waitToPlay) {
				gameController.timer = true;
				playerRB.gravityScale = 1;
				playerRB.velocity = new Vector2(speedX, speedY);
				waitToPlay = false;
			}
			grounded = Physics2D.OverlapCircle (groundCheck.position, 0.2f, whatIsGround);
			if (!downGrade && !wall) {
				playerRB.velocity = new Vector2 (movimentoX * speed, playerRB.velocity.y);
			}
		}
	}

	void Flip() {
		facingRight = !facingRight;
		Vector3 theScale = transform.localScale;
		theScale.x *= -1;
		transform.localScale = theScale;
	}
	
	void changeHeight() {
		if (Tall) {
			playerAnime.SetLayerWeight(1,1);
		} else {
			playerAnime.SetLayerWeight(1,0);
		}
	}

	public void getDamage() {
		if (!Tall) {
			Application.LoadLevel (Application.loadedLevel);
		} else {
			StartCoroutine("shrink");
		}
	}
	
	public void impulse(){
		playerRB.velocity = new Vector2 (playerRB.velocity.y, 0);
		playerRB.AddForce(new Vector2(0, forceJump));
	}

	void coinsCounter(){
		soundController.playSound (soundFX.COIN);
		coins += 1;
		coinsText.text = coins.ToString ();
	}


	void OnCollisionEnter2D(Collision2D colisor) {
		switch (colisor.gameObject.tag) {
		case "greenCogumelo":
			soundController.playSound (soundFX.ONE_UP);
			Destroy(colisor.gameObject);
			lives += 1;
			break;

		case "cogumelo":
			if (Tall) { //Verifica se o personagem já está grande, se estiver apenas adiciona pontos, se não chama a animação para crescer
				lives += 1;
				Destroy(colisor.gameObject);
				//SOMAR
			} else {
				StartCoroutine (growUp (colisor.gameObject));
			}
			break;
		}
	}

	void OnTriggerEnter2D(Collider2D colisor) {
		switch (colisor.tag) {
		case "death":
			StartCoroutine("Death");
			break;

		case "interacao":
			interactionObject = colisor.gameObject;
			interactionObject.SendMessage("interacao", SendMessageOptions.DontRequireReceiver);
			break;

		case "dialogue":
			soundController.playSound (soundFX.DIALOGUE);
			StartCoroutine("dialogueBox");
			break;
		
		case "Coin":
			coinsCounter ();
			Destroy (colisor.gameObject);
			if(coins == 100) {
				coins = 0;
				coinsText.text = "0";
				lives += 1;
				soundController.playSound(soundFX.ONE_UP);
			}
			break;

		case "water":
			swim = true;
			water = true;
			grounded = false; 
			break;
		}
	}

	void OnTriggerStay2D(Collider2D colisor) {
		if (!colisor.isTrigger && colisor.tag != "cogumelo" && colisor.tag != "greenCogumelo" && colisor.tag != "Coin") {
			wall = true;
		}

		if (colisor.tag == "water") {
			swim = true;
			water = true;
			grounded = false;

		}
	}

	void OnTriggerExit2D(Collider2D colisor) {
		wall = false;
		if (colisor.tag == "water") {
			swim = false;
			water = false;
		}
	}

	IEnumerator Death() {
		soundController.audio.Stop ();
		soundController.playSound (soundFX.DEATH);
		yield return new WaitForSeconds (5f);
		gameController.currentState = gameState.WAIT;
		Application.LoadLevel("gameOver");
	}

	IEnumerator dialogueBox() {
		playerAnime.speed = 0;
		gameController.timer = false;
		gameController.currentState = gameState.WAIT;
		dialogueBlock.GetComponent<BoxCollider2D>().enabled = false;
		dialogue = true;
		textField.SetActive (true);
		box.gameObject.SetActive (true);
		yield return new WaitForSeconds (2f);
	}

	IEnumerator enabledialogueBox() {
		playerAnime.speed = 1;
		textField.SetActive(false);
		box.gameObject.SetActive(false);
		dialogue = false;
		gameController.currentState = gameState.PLAY;
		playerRB.gravityScale = 1;
		yield return new WaitForSeconds (0.3f);
		dialogueBlock.GetComponent<BoxCollider2D>().enabled = true;
		gameController.timer = true;
	}

	IEnumerator growUp(GameObject objeto) {
		playerAnime.speed = 0;
		gameController.timer = false;
		gameController.currentState = gameState.WAIT;
		soundController.playSound (soundFX.POWERUP);
		Tall = true;
		Destroy(objeto);
		speedX = playerRB.velocity.x;
		speedY = playerRB.velocity.y;
		waitToPlay = true;
		playerAnime.SetLayerWeight(1,1);

		for (int i = 1; i <=6; i++) {
			switch(i) {
				case 1:
					playerAnime.SetLayerWeight(1,1);
					break;
				case 2:
					playerAnime.SetLayerWeight(1,0);
					break;
				case 3:
					playerAnime.SetLayerWeight(1,1);
					break;
				case 4:
					playerAnime.SetLayerWeight(1,0);
					break;
				case 5:
					playerAnime.SetLayerWeight(1,1);
					break;
				case 6:
					playerAnime.SetLayerWeight(1,0);
					break;
			}
			yield return new WaitForSeconds (0.2f);
		}
		gameController.currentState = gameState.PLAY;
		playerAnime.SetLayerWeight(1,1);
		SColliders.SetActive (false);
		TColliders.SetActive (true);
		gameController.timer = true;
		playerAnime.speed = 1;
	}

	IEnumerator shrink() {
		speedX = playerRB.velocity.x;
		speedY = playerRB.velocity.y;
		waitToPlay = true;		

		for (int i = 1; i <= 6; i++) {
			switch(i) {
			case 1:
				playerAnime.SetLayerWeight(1,0);
				break;
			case 2:
				playerAnime.SetLayerWeight(1,1);
				break;
			case 3:
				playerAnime.SetLayerWeight(1,0);
				break;
			case 4:
				playerAnime.SetLayerWeight(1,1);
				break;
			case 5:
				playerAnime.SetLayerWeight(1,0);
				break;
			case 6:
				playerAnime.SetLayerWeight(1,1);
				break;
			}
			yield return new WaitForSeconds(0.2f);
		}
		playerAnime.SetLayerWeight (1, 0);
		Tall = false;
		TColliders.SetActive (false);
		SColliders.SetActive (true);
	}
}