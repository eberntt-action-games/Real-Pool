using UnityEngine;

public class ControlDormitorio2 : MonoBehaviour
{
	public tk2dSprite armario;

	public tk2dSprite cizalla;

	public tk2dSprite puzle;

	private InventoryController iv;

	private Transition tr;

	private GameController gc;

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
		iv = InventoryController._instance;
		Alphas();
	}

	private void IraPuzle()
	{
		if (!gc.puzleDormitorio2)
		{
			tr.sceneToChange = "SubPuzleDor2";
			tr.fadedNow = true;
		}
	}

	private void CogerCizalla()
	{
		if (!gc.cizalla && gc.puzleDormitorio2)
		{
			iv.AddItems(cizalla.gameObject);
			cizalla.GetComponent<AudioSource>().Play();
			gc.cizalla = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void Alphas()
	{
		if (gc.puzleDormitorio2)
		{
			armario.color = Color.white;
			puzle.SetSprite("mini puzle resuelto");
			if (gc.cizalla)
			{
				cizalla.color = Color.clear;
			}
			else
			{
				cizalla.color = Color.white;
			}
		}
		else
		{
			puzle.SetSprite("mini puzle sin resolver");
			armario.color = Color.clear;
			cizalla.color = Color.clear;
		}
	}
}
