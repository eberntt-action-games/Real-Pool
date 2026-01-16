using UnityEngine;

public class AbrirCasaExclavos : MonoBehaviour
{
	private GameController gc;

	private InventoryController iv;

	private Transition tr;

	private TextController hintcontroller;

	public tk2dSprite puerta;

	private void Start()
	{
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
		iv = InventoryController._instance;
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
		if (hintcontroller == null)
		{
			hintcontroller = GameObject.FindGameObjectWithTag("Pergamino").GetComponent<TextController>();
		}
		if (tr == null)
		{
			tr = GameObject.FindGameObjectWithTag("Fader").GetComponent<Transition>();
		}
		Alphas();
	}

	private void AbriPuerta()
	{
		if (!gc.puertaExclavos)
		{
			gc.puertaExclavos = true;
			GetComponent<AudioSource>().Play();
			Alphas();
			gc.SaveGameStatus();
		}
		else
		{
			tr.sceneToChange = "RecibidorExclavos";
			tr.fadedNow = true;
		}
	}

	private void Alphas()
	{
		if (gc.puertaExclavos)
		{
			puerta.color = Color.white;
		}
		else
		{
			puerta.color = Color.clear;
		}
	}
}
