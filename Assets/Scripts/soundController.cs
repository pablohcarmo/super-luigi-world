using UnityEngine;
using System.Collections;

	public enum soundFX{
		JUMP, POWERDOWN, POWERUP, DIALOGUE, MUSHROOM, NONEBLOCK, PAUSEGAME, KICK, ONE_UP, DEATH, COIN, PIPETRAVEL, SWIM,
	}

public class soundController : MonoBehaviour {

	public  AudioClip Jump, PowerDown, PowerUp, Dialogue, Mushroom, NoneBlock, PauseGame, Kick, One_Up, Death, Coin, PipeTravel, Swim;
	public	AudioSource audio;

	public static soundController instance;

	void Start () {
		audio = GetComponent<AudioSource> ();
		instance = this;
	}

	public static void playSound(soundFX currentSound)
	{
		switch (currentSound) {
		case soundFX.POWERDOWN:
			instance.audio.PlayOneShot (instance.PowerDown);
			break;

		case soundFX.POWERUP:
			instance.audio.PlayOneShot (instance.PowerUp);
			break;

		case soundFX.JUMP:
			instance.audio.PlayOneShot (instance.Jump);
			break;

		case soundFX.DIALOGUE:
			instance.audio.PlayOneShot(instance.Dialogue);
			break;

		case soundFX.MUSHROOM:
			instance.audio.PlayOneShot (instance.Mushroom);
			break;

		case soundFX.NONEBLOCK:
			instance.audio.PlayOneShot (instance.NoneBlock);
			break;
		
		case soundFX.PAUSEGAME:
			instance.audio.PlayOneShot (instance.PauseGame);
			break;

		case soundFX.KICK:
			instance.audio.PlayOneShot (instance.Kick);
			break;

		case soundFX.ONE_UP:
			instance.audio.PlayOneShot (instance.One_Up);
			break;

		case soundFX.DEATH:
			instance.audio.PlayOneShot (instance.Death);
			break;

		case soundFX.COIN:
			instance.audio.PlayOneShot (instance.Coin);
			break;

		case soundFX.PIPETRAVEL:
			instance.audio.PlayOneShot (instance.PipeTravel);
			break;

		case soundFX.SWIM:
			instance.audio.PlayOneShot (instance.Swim);
			break;
		}
	}
}
