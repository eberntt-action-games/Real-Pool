using UnityEngine;

public class CogerTroncos : MonoBehaviour
{
	private GameController gc;

	private InventoryController iv;

	private TextController hintcontroller;

	public tk2dSprite tronco;

	public tk2dSprite martillo;

	public tk2dSprite nevera;

	private void Start()
	{
		iv = InventoryController._instance;
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
		if (hintcontroller == null)
		{
			hintcontroller = GameObject.FindGameObjectWithTag("Pergamino").GetComponent<TextController>();
		}
		Alphas();
	}

	private void CogerLlaveBuzon()
	{
		if (!gc.troncos)
		{
			iv.AddItems(tronco.gameObject);
			tronco.GetComponent<AudioSource>().Play();
			gc.troncos = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void CogerMartillo()
	{
		if (gc.puertaNevera && !gc.martillo)
		{
			iv.AddItems(martillo.gameObject);
			martillo.GetComponent<AudioSource>().Play();
			gc.martillo = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void AbrirNevera()
	{
		if (!gc.puertaNevera)
		{
			gc.puertaNevera = true;
			nevera.GetComponent<AudioSource>().Play();
			Alphas();
			gc.SaveGameStatus();
		}
	}

	private void Alphas()
	{
		if (gc.troncos)
		{
			tronco.color = Color.clear;
		}
		else
		{
			tronco.color = Color.white;
		}
		if (gc.puertaNevera)
		{
			nevera.color = Color.white;
			nevera.GetComponent<BoxCollider2D>().enabled = false;
			if (gc.martillo)
			{
				martillo.color = Color.clear;
			}
			else
			{
				martillo.color = Color.white;
			}
		}
		else
		{
			nevera.GetComponent<BoxCollider2D>().enabled = true;
			martillo.color = Color.clear;
			nevera.color = Color.clear;
		}
	}
}
