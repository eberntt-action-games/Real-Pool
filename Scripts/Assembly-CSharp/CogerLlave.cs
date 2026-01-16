using UnityEngine;

public class CogerLlave : MonoBehaviour
{
	private GameController gc;

	private InventoryController iv;

	private TextController hintcontroller;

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
		Alphas();
	}

	private void CogerLlaveBuzon()
	{
		if (!gc.llaveEntradaMansion)
		{
			iv.AddItems(llave.gameObject);
			llave.GetComponent<AudioSource>().Play();
			gc.llaveEntradaMansion = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void Alphas()
	{
		if (gc.llaveEntradaMansion)
		{
			llave.color = Color.clear;
		}
		else
		{
			llave.color = Color.white;
		}
	}
}
