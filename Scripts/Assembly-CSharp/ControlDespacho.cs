using I2.Loc;
using UnityEngine;

public class ControlDespacho : MonoBehaviour
{
	public tk2dSprite descocido;

	public tk2dSprite carta1;

	public tk2dSprite carta2;

	public tk2dSprite carta3;

	public tk2dSprite sincarta;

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
		if (!gc.Guide4)
		{
			GuiaController.ShowGuide(LocalizationManager.GetTermTranslation("Guide4"));
		}
	}

	private void UsarNavaja()
	{
		if (iv.items[iv.CurrentSelected].name == "Navaja_inventario" && iv.activateHighLight && !gc.navajausada)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.navajausada = true;
			gc.SaveGameStatus();
			carta1.GetComponent<AudioSource>().Play();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name != "Navaja_inventario" && iv.activateHighLight && !gc.navajausada)
		{
			GuiaController.ShowRamonHint();
		}
		else if (gc.navajausada)
		{
			if (!gc.papel3 && gc.navajausada)
			{
				iv.AddItems(descocido.gameObject);
				descocido.GetComponent<AudioSource>().Play();
				gc.papel3 = true;
				gc.SaveGameStatus();
				Alphas();
			}
		}
		else
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("silloncosido"));
		}
	}

	private void Alphas()
	{
		if (gc.papel1Usado && gc.papel2Usado && gc.papel3Usado)
		{
			GuiaController.ShowGuide(LocalizationManager.GetTermTranslation("Guide3"));
		}
		if (gc.navajausada)
		{
			if (!gc.papel3)
			{
				sincarta.color = Color.clear;
				descocido.color = Color.white;
			}
			else
			{
				sincarta.color = Color.white;
				descocido.color = Color.clear;
			}
		}
		else
		{
			descocido.color = Color.clear;
			sincarta.color = Color.clear;
		}
		if (gc.papel1Usado)
		{
			carta1.color = Color.white;
		}
		else
		{
			carta1.color = Color.clear;
		}
		if (gc.papel2Usado)
		{
			carta2.color = Color.white;
		}
		else
		{
			carta2.color = Color.clear;
		}
		if (gc.papel3Usado)
		{
			carta3.color = Color.white;
		}
		else
		{
			carta3.color = Color.clear;
		}
	}
}
