using UnityEngine;

public class ControlHabitacion : MonoBehaviour
{
	private Transition tr;

	private GameController gc;

	private InventoryController iv;

	private TextController hintcontroller;

	public tk2dSprite tapa;

	public tk2dSprite puzle;

	public tk2dSprite pata;

	public tk2dSprite caja;

	private void Start()
	{
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
		iv = InventoryController._instance;
		if (tr == null)
		{
			tr = GameObject.FindGameObjectWithTag("Fader").GetComponent<Transition>();
		}
		if (hintcontroller == null)
		{
			hintcontroller = GameObject.FindGameObjectWithTag("Pergamino").GetComponent<TextController>();
		}
		Alphas();
	}

	private void CogerPataCabra()
	{
		if (gc.puzleExclavos && !gc.patacabra)
		{
			iv.AddItems(pata.gameObject);
			pata.GetComponent<AudioSource>().Play();
			gc.patacabra = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	public void ChangeScene()
	{
		if (!gc.puzleExclavos)
		{
			tr.sceneToChange = "SubPuzleExclavos";
			tr.fadedNow = true;
		}
	}

	private void Alphas()
	{
		if (gc.llaveHerramientasUsadas)
		{
			caja.color = Color.white;
		}
		else
		{
			caja.color = Color.clear;
		}
		if (gc.puzleExclavos)
		{
			tapa.color = Color.white;
			puzle.color = Color.white;
			if (gc.patacabra)
			{
				pata.color = Color.clear;
			}
			else
			{
				pata.color = Color.white;
			}
		}
		else
		{
			tapa.color = Color.clear;
			pata.color = Color.clear;
			puzle.color = Color.clear;
		}
	}
}
