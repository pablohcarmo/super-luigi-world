using UnityEngine;
using System.Collections;

public class mainScreen : MonoBehaviour {

	void Update () {
		if (Input.GetKeyDown (KeyCode.P))
		{
			Application.LoadLevel("game");
		}
	}
}
