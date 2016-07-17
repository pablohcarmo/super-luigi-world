using UnityEngine;
using System.Collections;

public class gameOver : MonoBehaviour {

	void Update ()
	{
		if (Input.GetKeyDown (KeyCode.C))
		{
			Application.LoadLevel("mainScreen");
		}
		if (Input.GetKeyDown (KeyCode.R))
		{
			Application.LoadLevel("game");
		}	
	}
}