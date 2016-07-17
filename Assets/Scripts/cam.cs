using UnityEngine;
using System.Collections;

public class cam : MonoBehaviour {

	private	Transform	Player;
	private	float		x, y;

	[Header("Settings")]
	public	Transform	leftLimit;
	public	Transform	rightLimit;
	public	bool		followY;
	public	float		changeX, changeY;

	void Start () {
		Player = GameObject.Find ("Player").transform;
	}
	
	void Update () {
		x = Player.position.x;
		y = Player.position.y;

		if (followY)
		{
			y = Player.position.y;
		}
	}

	void LateUpdate() {
		if (x > leftLimit.position.x && x < rightLimit.position.x)
		{
			transform.position = new Vector3 (x, y, transform.position.z);

			if (followY)
			{
				transform.position = new Vector3 (x + changeX, y + changeY, transform.position.z);
			}
		}
		else
		{
			x = Player.position.x;
			y = Player.position.z;
			transform.position = new Vector3 (transform.position.x , transform.position.y, transform.position.z);
		}
	}
}
