using UnityEngine;

public class ControlTapa : MonoBehaviour
{
	private Transition tr;

	private GameController gc;

	public tk2dSprite tapa;

	private void Start()
	{
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
		if (tr == null)
		{
			tr = GameObject.FindGameObjectWithTag("Fader").GetComponent<Transition>();
		}
		Alphas();
	}

	private void AbrirTapa()
	{
		if (!gc.tapaWcAbierta)
		{
			gc.tapaWcAbierta = true;
			GetComponent<AudioSource>().Play();
			gc.SaveGameStatus();
			Alphas();
		}
		else
		{
			tr.sceneToChange = "SubPantallaTapaVater";
			tr.fadedNow = true;
		}
	}

	private void Alphas()
	{
		if (gc.tapaWcAbierta)
		{
			tapa.color = Color.white;
		}
		else
		{
			tapa.color = Color.clear;
		}
	}
}
