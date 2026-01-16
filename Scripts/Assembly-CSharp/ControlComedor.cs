using I2.Loc;
using UnityEngine;

public class ControlComedor : MonoBehaviour
{
	public tk2dSprite puertaCocina;

	public tk2dSprite lupa;

	public tk2dSprite aguja;

	public tk2dSprite cajon;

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

	private void AbrirCocina()
	{
		if (iv.items[iv.CurrentSelected].name == "Llave_cocina_inventario" && iv.activateHighLight && !gc.puertaCocina)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.puertaCocina = true;
			gc.SaveGameStatus();
			GetComponent<AudioSource>().clip = audios[0];
			GetComponent<AudioSource>().Play();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name != "Llave_cocina_inventario" && iv.activateHighLight && !gc.puertaCocina)
		{
			GuiaController.ShowRamonHint();
		}
		else if (gc.puertaCocina)
		{
			tr.sceneToChange = "Cocina";
			tr.fadedNow = true;
		}
		else
		{
			GetComponent<AudioSource>().clip = audios[1];
			GetComponent<AudioSource>().Play();
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("accesococina"));
		}
	}

	private void UsarAguja()
	{
		if (iv.items[iv.CurrentSelected].name == "Aguja_gramofono" && iv.activateHighLight && !gc.agujagramofonousada)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.agujagramofonousada = true;
			gc.SaveGameStatus();
			cajon.GetComponent<AudioSource>().Play();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name != "Aguja_gramofono" && iv.activateHighLight && !gc.agujagramofonousada)
		{
			GuiaController.ShowRamonHint();
		}
		else if (!gc.agujagramofonousada)
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("aguja"));
		}
	}

	private void CogerLupa()
	{
		if (!gc.lupa && gc.agujagramofonousada)
		{
			iv.AddItems(lupa.gameObject);
			lupa.GetComponent<AudioSource>().Play();
			gc.lupa = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void Alphas()
	{
		if (gc.puertaCocina)
		{
			puertaCocina.color = Color.white;
		}
		else
		{
			puertaCocina.color = Color.clear;
		}
		if (gc.agujagramofonousada)
		{
			aguja.color = Color.white;
			cajon.color = Color.white;
			aguja.GetComponent<BoxCollider2D>().enabled = false;
			lupa.GetComponent<BoxCollider2D>().enabled = true;
			if (gc.lupa)
			{
				lupa.color = Color.clear;
			}
			else
			{
				lupa.color = Color.white;
			}
		}
		else
		{
			aguja.color = Color.clear;
			cajon.color = Color.clear;
			aguja.GetComponent<BoxCollider2D>().enabled = true;
			lupa.GetComponent<BoxCollider2D>().enabled = false;
			lupa.color = Color.clear;
		}
	}
}
