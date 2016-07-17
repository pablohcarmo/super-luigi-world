using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public enum gameState{
	WAIT, PLAY,
}
public class gameController : MonoBehaviour {
	public	static	gameState	currentState;
	public			gameState	selectState;
	//public			bool		pauseGame = false;

	[Header("Timer")]
	public			bool		timer;
	public			float		timeLeft;
	public			Text		timeText;

	void Start () {
		currentState = gameState.PLAY;
		timeText.text = "";
	}

	void Update() {
		selectState = currentState;
		if(currentState == gameState.PLAY) {
			/*if(pauseGame == false && Input.GetKeyDown (KeyCode.P)) {
				pauseGame = true;
				currentState = gameState.WAIT;
				soundController.playSound (soundFX.PAUSEGAME);
			}*/

			if (timer) {
				timer = true;
				timeLeft -= Time.deltaTime;
				timeText.text = Mathf.RoundToInt(timeLeft).ToString(); 
					if (timeLeft < 0) {
						Application.LoadLevel ("gameOver");
					}
			}
		} else if (currentState == gameState.WAIT) {
			timer = false;

			/*if(pauseGame == true && Input.GetKeyDown (KeyCode.P)) {
				currentState = gameState.PLAY;
				pauseGame = false;
			}*/
		}
	}
}