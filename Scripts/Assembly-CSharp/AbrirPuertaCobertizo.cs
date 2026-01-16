using I2.Loc;
using UnityEngine;

public class AbrirPuertaCobertizo : MonoBehaviour
{
	private GameController gc;

	private InventoryController iv;

	private Transition tr;

	private TextController hintcontroller;

	public tk2dSprite puerta;

	public tk2dSprite palancaSprite;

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
		if (iv.items[iv.CurrentSelected].name == "Cizalla_inventario" && iv.activateHighLight && !gc.puertaCobertizo)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.puertaCobertizo = true;
			gc.SaveGameStatus();
			GetComponent<AudioSource>().clip = audios[0];
			GetComponent<AudioSource>().Play();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name != "Cizalla_inventario" && iv.activateHighLight && !gc.puertaCobertizo)
		{
			GuiaController.ShowRamonHint();
		}
		else if (gc.puertaCobertizo)
		{
			tr.sceneToChange = "Cobertizo";
			tr.fadedNow = true;
		}
		else
		{
			GetComponent<AudioSource>().clip = audios[1];
			GetComponent<AudioSource>().Play();
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("puertacerrada1"));
		}
	}

	private void CogerPalanca()
	{
		if (!gc.palanca)
		{
			iv.AddItems(palancaSprite.gameObject);
			palancaSprite.GetComponent<AudioSource>().Play();
			gc.palanca = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void Alphas()
	{
		if (!gc.palanca)
		{
			palancaSprite.color = Color.white;
		}
		else
		{
			palancaSprite.color = Color.clear;
		}
		if (gc.puertaCobertizo)
		{
			puerta.color = Color.white;
		}
		else
		{
			puerta.color = Color.clear;
		}
	}
}
