using I2.Loc;
using UnityEngine;

public class ControlRecibidorExclavos : MonoBehaviour
{
	public tk2dSprite puertaAseo;

	public tk2dSprite puertaDormitorio1;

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
		if (!gc.Guide2)
		{
			GuiaController.ShowGuide(LocalizationManager.GetTermTranslation("Guide2"));
		}
		Alphas();
	}

	private void AbrirAseoExclavos()
	{
		if (!gc.puertaAseoExclavos)
		{
			gc.puertaAseoExclavos = true;
			GetComponent<AudioSource>().clip = audios[0];
			GetComponent<AudioSource>().Play();
			Alphas();
			gc.SaveGameStatus();
		}
		else
		{
			tr.sceneToChange = "AseoExclavos";
			tr.fadedNow = true;
		}
	}

	public void AbrirDormitorioIzq()
	{
		if (iv.items[iv.CurrentSelected].name == "Llave_habitacion_exclavos_inventario" && iv.activateHighLight && !gc.puertaDormIzqExclavos)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.puertaDormIzqExclavos = true;
			gc.SaveGameStatus();
			GetComponent<AudioSource>().clip = audios[0];
			GetComponent<AudioSource>().Play();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name != "Llave_habitacion_exclavos_inventario" && iv.activateHighLight && !gc.puertaDormIzqExclavos)
		{
			GuiaController.ShowRamonHint();
		}
		else if (gc.puertaDormIzqExclavos)
		{
			tr.sceneToChange = "DormIzqExclavos";
			tr.fadedNow = true;
		}
		else
		{
			GetComponent<AudioSource>().clip = audios[1];
			GetComponent<AudioSource>().Play();
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("cerradaconllave"));
		}
	}

	public void AbrirDormitorioDcha()
	{
		if (iv.items[iv.CurrentSelected].name == "Ganzua_inventario" && iv.activateHighLight && !gc.puertaDormDchaExclavos)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.puertaDormDchaExclavos = true;
			gc.SaveGameStatus();
			GetComponent<AudioSource>().clip = audios[0];
			GetComponent<AudioSource>().Play();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name != "Ganzua_inventario" && iv.activateHighLight && !gc.puertaDormDchaExclavos)
		{
			GuiaController.ShowRamonHint();
		}
		else if (gc.puertaDormDchaExclavos)
		{
			tr.sceneToChange = "DormDchaExclavos";
			tr.fadedNow = true;
		}
		else
		{
			GetComponent<AudioSource>().clip = audios[1];
			GetComponent<AudioSource>().Play();
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("puertaganzua"));
		}
	}

	private void Alphas()
	{
		if (gc.puertaAseoExclavos)
		{
			puertaAseo.color = Color.white;
		}
		else
		{
			puertaAseo.color = Color.clear;
		}
		if (gc.puertaDormDchaExclavos)
		{
			puertaDormitorio2.color = Color.white;
		}
		else
		{
			puertaDormitorio2.color = Color.clear;
		}
		if (gc.puertaDormIzqExclavos)
		{
			puertaDormitorio1.color = Color.white;
		}
		else
		{
			puertaDormitorio1.color = Color.clear;
		}
	}
}
