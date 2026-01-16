using I2.Loc;
using UnityEngine;

public class AbirPuertaEntrada : MonoBehaviour
{
	private GameController gc;

	private InventoryController iv;

	private Transition tr;

	private TextController hintcontroller;

	public tk2dSprite puerta;

	public tk2dSprite puertaOscura;

	public AudioClip[] audios = new AudioClip[0];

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
		if (iv.items[iv.CurrentSelected].name == "Llave_entrada_mansion_inventario" && iv.activateHighLight && !gc.puertaEntradaMansion)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.puertaEntradaMansion = true;
			gc.SaveGameStatus();
			puerta.GetComponent<AudioSource>().clip = audios[0];
			puerta.GetComponent<AudioSource>().Play();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name != "Llave_entrada_mansion_inventario" && iv.activateHighLight && !gc.puertaEntradaMansion)
		{
			GuiaController.ShowRamonHint();
		}
		else if (gc.puertaEntradaMansion)
		{
			tr.sceneToChange = "Recibidor";
			tr.fadedNow = true;
		}
		else
		{
			puerta.GetComponent<AudioSource>().clip = audios[1];
			puerta.GetComponent<AudioSource>().Play();
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("cerradaconllave"));
		}
	}

	private void Alphas()
	{
		if (gc.puertaEntradaMansion)
		{
			if (gc.palancaUsada)
			{
				puertaOscura.color = Color.clear;
			}
			else
			{
				puertaOscura.color = Color.white;
			}
			puerta.color = Color.white;
		}
		else
		{
			puerta.color = Color.clear;
		}
	}
}
