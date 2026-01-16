using UnityEngine;

public class ControlPintura : MonoBehaviour
{
	private GameController gc;

	private InventoryController iv;

	private TextController hintcontroller;

	private Transition tr;

	public tk2dSprite alicates;

	public tk2dSprite pesa;

	public tk2dSprite cajon;

	public tk2dSprite puzle;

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

	private void CogerAlicates()
	{
		if (gc.puzleCronologico && !gc.alicates)
		{
			iv.AddItems(alicates.gameObject);
			alicates.GetComponent<AudioSource>().Play();
			gc.alicates = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void CogerPesa()
	{
		if (gc.puzleCronologico && !gc.pesa)
		{
			iv.AddItems(pesa.gameObject);
			pesa.GetComponent<AudioSource>().Play();
			gc.pesa = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void IrAPuzle()
	{
		if (!gc.puzleCronologico)
		{
			tr.sceneToChange = "SubCronologico";
			tr.fadedNow = true;
		}
	}

	private void Alphas()
	{
		if (gc.puzleCronologico)
		{
			puzle.SetSprite("Retratos ordenados");
			cajon.color = Color.white;
			if (gc.pesa)
			{
				pesa.color = Color.clear;
			}
			else
			{
				pesa.color = Color.white;
			}
			if (gc.alicates)
			{
				alicates.color = Color.clear;
			}
			else
			{
				alicates.color = Color.white;
			}
		}
		else
		{
			puzle.SetSprite("Retratos desordenados");
			cajon.color = Color.clear;
			pesa.color = Color.clear;
			alicates.color = Color.clear;
		}
	}
}
