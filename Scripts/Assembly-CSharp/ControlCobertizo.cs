using I2.Loc;
using UnityEngine;

public class ControlCobertizo : MonoBehaviour
{
	public tk2dSprite troncos;

	public tk2dSprite respiradero;

	public tk2dSprite medallon;

	public tk2dSprite peso;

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

	private void PonerTroncos()
	{
		if (iv.items[iv.CurrentSelected].name == "woods_inventory" && iv.activateHighLight && !gc.troncosusados)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.troncosusados = true;
			gc.SaveGameStatus();
			troncos.GetComponent<AudioSource>().Play();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name != "woods_inventory" && iv.activateHighLight && !gc.troncosusados)
		{
			GuiaController.ShowRamonHint();
		}
		else if (!gc.troncosusados)
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("troncos"));
		}
	}

	private void UsarPataCabra()
	{
		if (gc.troncosusados)
		{
			if (iv.items[iv.CurrentSelected].name == "Pata_cabra_inventario" && iv.activateHighLight && !gc.patacabrausada)
			{
				iv.itemsEncontrados--;
				iv.items.RemoveAt(iv.CurrentSelected);
				iv.CurrentSelected = iv.itemsEncontrados;
				iv.activateHighLight = false;
				iv.Resplandor.enabled = false;
				gc.patacabrausada = true;
				gc.SaveGameStatus();
				respiradero.GetComponent<AudioSource>().Play();
				iv.SaveInventory();
				Alphas();
			}
			else if (iv.items[iv.CurrentSelected].name != "Pata_cabra_inventario" && iv.activateHighLight && !gc.patacabrausada)
			{
				GuiaController.ShowRamonHint();
			}
			else if (!gc.patacabrausada)
			{
				hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("necesitopata"));
			}
		}
		else
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("muyalto"));
		}
	}

	private void CogerMedallon()
	{
		if (!gc.medallonrojo && gc.patacabrausada)
		{
			iv.AddItems(medallon.gameObject);
			medallon.GetComponent<AudioSource>().Play();
			gc.medallonrojo = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void Alphas()
	{
		if (gc.troncosusados)
		{
			troncos.color = Color.white;
		}
		else
		{
			troncos.color = Color.clear;
		}
		if (gc.patacabrausada)
		{
			respiradero.color = Color.white;
			respiradero.GetComponent<BoxCollider2D>().enabled = false;
			if (gc.medallonrojo)
			{
				medallon.color = Color.clear;
			}
			else
			{
				medallon.GetComponent<BoxCollider2D>().enabled = true;
				medallon.color = Color.white;
			}
		}
		else
		{
			medallon.GetComponent<BoxCollider2D>().enabled = false;
			respiradero.GetComponent<BoxCollider2D>().enabled = true;
			respiradero.color = Color.clear;
			medallon.color = Color.clear;
		}
		if (gc.pesausada)
		{
			peso.color = Color.white;
		}
		else
		{
			peso.color = Color.clear;
		}
	}
}
