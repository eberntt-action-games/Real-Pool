using UnityEngine;

public class ControlDorm3 : MonoBehaviour
{
	public tk2dSprite cajon;

	public tk2dSprite pomo;

	public tk2dSprite puertaArmario;

	public tk2dSprite cajapuzleArmario;

	private GameController gc;

	private InventoryController iv;

	private TextController hintcontroller;

	private Transition tr;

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

	private void CogerPomo()
	{
		if (!gc.pomo && gc.puzleDorm3)
		{
			iv.AddItems(pomo.gameObject);
			pomo.GetComponent<AudioSource>().Play();
			gc.pomo = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void AbrirArmario()
	{
		if (!gc.puertaArmario)
		{
			gc.puertaArmario = true;
			puertaArmario.GetComponent<AudioSource>().Play();
			Alphas();
			gc.SaveGameStatus();
		}
		else
		{
			tr.sceneToChange = "SubPuzleArmario";
			tr.fadedNow = true;
		}
	}

	private void IrAPuzle()
	{
		if (!gc.puzleDorm3)
		{
			tr.sceneToChange = "SubPuzleDorm3";
			tr.fadedNow = true;
		}
	}

	private void Alphas()
	{
		if (gc.puzleDorm3)
		{
			cajon.color = Color.white;
			if (gc.pomo)
			{
				pomo.color = Color.clear;
			}
			else
			{
				pomo.color = Color.white;
			}
		}
		else
		{
			cajon.color = Color.clear;
			pomo.color = Color.clear;
		}
		if (gc.puertaArmario)
		{
			puertaArmario.color = Color.white;
			cajapuzleArmario.color = Color.white;
		}
		else
		{
			puertaArmario.color = Color.clear;
			cajapuzleArmario.color = Color.clear;
		}
	}
}
