using I2.Loc;
using UnityEngine;

public class ControlDorm1 : MonoBehaviour
{
	private GameController gc;

	private InventoryController iv;

	private TextController hintcontroller;

	private Transition tr;

	public GameObject cambiarescena;

	public tk2dSprite cajon;

	public tk2dSprite ganzua;

	public tk2dSprite cajafuerteabierta;

	public tk2dSprite medallonamarillo;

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
		if (!gc.Guide3)
		{
			GuiaController.ShowGuide(LocalizationManager.GetTermTranslation("Guide5"));
		}
	}

	private void CogerGanzua()
	{
		if (!gc.cajondorm1)
		{
			gc.cajondorm1 = true;
			cajon.GetComponent<AudioSource>().Play();
			gc.SaveGameStatus();
			Alphas();
		}
		else if (!gc.ganzua)
		{
			iv.AddItems(ganzua.gameObject);
			ganzua.GetComponent<AudioSource>().Play();
			gc.ganzua = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void CogerMedallon()
	{
		if (!gc.medallonamarillo && gc.cajafuerte)
		{
			iv.AddItems(medallonamarillo.gameObject);
			medallonamarillo.GetComponent<AudioSource>().Play();
			gc.medallonamarillo = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void Alphas()
	{
		if (gc.cajafuerte)
		{
			cajafuerteabierta.color = Color.white;
			if (!gc.medallonamarillo)
			{
				medallonamarillo.color = Color.white;
			}
			else
			{
				medallonamarillo.color = Color.clear;
			}
			cambiarescena.SetActive(false);
		}
		else
		{
			cambiarescena.SetActive(true);
			cajafuerteabierta.color = Color.clear;
			medallonamarillo.color = Color.clear;
		}
		if (gc.cajondorm1)
		{
			cajon.color = Color.white;
			if (!gc.ganzua)
			{
				ganzua.color = Color.white;
			}
			else
			{
				ganzua.color = Color.clear;
			}
		}
		else
		{
			cajon.color = Color.clear;
			ganzua.color = Color.clear;
		}
	}
}
