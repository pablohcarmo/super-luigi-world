using UnityEngine;
using System.Collections;

public class fadeOnGameOver : MonoBehaviour {

	public	GameObject	blackBlock;
	private	Renderer	fadeRenderer;
	public	float		fadeSpeed;

	void Start () {
		fadeRenderer = GetComponent<Renderer> ();
		StartCoroutine ("fadeOut");
	}

	public void doFade()
	{
		StartCoroutine ("fadeOut");
	}

	private IEnumerator fadeOut()
	{
		for (float f = 1f; f>= 0; f-= fadeSpeed)
		{
			Color c = fadeRenderer.material.color;
			c.a = f;
			fadeRenderer.material.color = c;
			yield return null;
		}
		blackBlock.SetActive (false);
	}
}
