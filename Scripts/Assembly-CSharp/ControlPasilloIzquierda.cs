using I2.Loc;
using UnityEngine;

public class ControlPasilloIzquierda : MonoBehaviour
{
	public tk2dSprite puertaAseo;

	public tk2dSprite puertaBuhardilla;

	public tk2dSprite puertaDormitorio1;

	public tk2dSprite compuerta;

	public tk2dSprite papel;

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

	private void AbrirAseo()
	{
		if (iv.items[iv.CurrentSelected].name == "Pomo_puerta_inventario" && iv.activateHighLight && !gc.puertaAseoSup)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.puertaAseoSup = true;
			gc.SaveGameStatus();
			GetComponent<AudioSource>().clip = audios[0];
			GetComponent<AudioSource>().Play();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name != "Pomo_puerta_inventario" && iv.activateHighLight && !gc.puertaAseoSup)
		{
			GuiaController.ShowRamonHint();
		}
		else if (gc.puertaAseoSup)
		{
			tr.sceneToChange = "AseoSup";
			tr.fadedNow = true;
		}
		else
		{
			GetComponent<AudioSource>().clip = audios[1];
			GetComponent<AudioSource>().Play();
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("faltapomo"));
		}
	}

	public void AbrirBuhardilla()
	{
		if (!gc.puertaBuhardilla)
		{
			gc.puertaBuhardilla = true;
			GetComponent<AudioSource>().clip = audios[0];
			GetComponent<AudioSource>().Play();
			Alphas();
			gc.SaveGameStatus();
		}
		else
		{
			tr.sceneToChange = "Buhardilla";
			tr.fadedNow = true;
		}
	}

	private void AbrirDormitorio1()
	{
		if (!gc.puertaDormitorio1)
		{
			tr.sceneToChange = "Subpuertadorm1";
			tr.fadedNow = true;
		}
		else
		{
			tr.sceneToChange = "Dormitorio1";
			tr.fadedNow = true;
		}
	}

	private void AbrirCompuerta()
	{
		if (iv.items[iv.CurrentSelected].name == "Alicates_inventario" && iv.activateHighLight && !gc.alicatesusados)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.alicatesusados = true;
			compuerta.GetComponent<AudioSource>().Play();
			gc.SaveGameStatus();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name != "Alicates_inventario" && iv.activateHighLight && !gc.alicatesusados)
		{
			GuiaController.ShowRamonHint();
		}
		else if (gc.alicatesusados)
		{
			if (!gc.papel2)
			{
				iv.AddItems(papel.gameObject);
				papel.GetComponent<AudioSource>().Play();
				gc.papel2 = true;
				gc.SaveGameStatus();
				Alphas();
			}
		}
		else
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("necesitoalicates"));
		}
	}

	private void Alphas()
	{
		if (gc.puertaAseoSup)
		{
			puertaAseo.color = Color.white;
		}
		else
		{
			puertaAseo.color = Color.clear;
		}
		if (gc.puertaDormitorio1)
		{
			puertaDormitorio1.color = Color.white;
		}
		else
		{
			puertaDormitorio1.color = Color.clear;
		}
		if (gc.puertaBuhardilla)
		{
			puertaBuhardilla.color = Color.white;
		}
		else
		{
			puertaBuhardilla.color = Color.clear;
		}
		if (gc.alicatesusados)
		{
			compuerta.color = Color.white;
			if (gc.papel2)
			{
				papel.color = Color.clear;
			}
			else
			{
				papel.color = Color.white;
			}
		}
		else
		{
			compuerta.color = Color.clear;
			papel.color = Color.clear;
		}
	}
}
