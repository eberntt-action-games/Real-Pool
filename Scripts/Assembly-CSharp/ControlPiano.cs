using UnityEngine;

public class ControlPiano : MonoBehaviour
{
	private GameController gc;

	private InventoryController iv;

	private TextController hintcontroller;

	private Transition tr;

	public tk2dSprite cajon;

	public tk2dSprite llave;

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
		if (tr == null)
		{
			tr = GameObject.FindGameObjectWithTag("Fader").GetComponent<Transition>();
		}
		Alphas();
	}

	private void Cogerllave()
	{
		if (gc.puzlepiano && !gc.llavepiano)
		{
			iv.AddItems(llave.gameObject);
			llave.GetComponent<AudioSource>().Play();
			gc.llavepiano = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void Alphas()
	{
		if (gc.puzlepiano)
		{
			cajon.color = Color.white;
			if (gc.llavepiano)
			{
				llave.color = Color.clear;
			}
			else
			{
				llave.color = Color.white;
			}
		}
		else
		{
			llave.color = Color.clear;
			cajon.color = Color.clear;
		}
	}
}
