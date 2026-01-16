using I2.Loc;
using UnityEngine;

public class ControlPasilloDerecha : MonoBehaviour
{
	public tk2dSprite puertaDormitorio3;

	public tk2dSprite puertaDormitorio2;

	private GameController gc;

	private InventoryController iv;

	private TextController hintcontroller;

	private Transition tr;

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

	private void AbrirDormitorio2()
	{
		if (!gc.puertaDormitorio2)
		{
			gc.puertaDormitorio2 = true;
			GetComponent<AudioSource>().clip = audios[0];
			GetComponent<AudioSource>().Play();
			Alphas();
			gc.SaveGameStatus();
		}
		else
		{
			tr.sceneToChange = "Dormitorio2";
			tr.fadedNow = true;
		}
	}

	private void AbrirDormitorio3()
	{
		if (iv.items[iv.CurrentSelected].name == "Llave_piano_inventario" && iv.activateHighLight && !gc.puertaDormitorio3)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.puertaDormitorio3 = true;
			gc.SaveGameStatus();
			GetComponent<AudioSource>().clip = audios[0];
			GetComponent<AudioSource>().Play();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name != "Llave_piano_inventario" && iv.activateHighLight && !gc.puertaDormitorio3)
		{
			GuiaController.ShowRamonHint();
		}
		else if (gc.puertaDormitorio3)
		{
			tr.sceneToChange = "Dormitorio3";
			tr.fadedNow = true;
		}
		else
		{
			GetComponent<AudioSource>().clip = audios[1];
			GetComponent<AudioSource>().Play();
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("cerradaconllave"));
		}
	}

	private void Alphas()
	{
		if (gc.puertaDormitorio2)
		{
			puertaDormitorio2.color = Color.white;
		}
		else
		{
			puertaDormitorio2.color = Color.clear;
		}
		if (gc.puertaDormitorio3)
		{
			puertaDormitorio3.color = Color.white;
		}
		else
		{
			puertaDormitorio3.color = Color.clear;
		}
	}
}
