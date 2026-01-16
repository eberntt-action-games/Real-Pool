using I2.Loc;
using UnityEngine;

public class ControlCajaHerramientas : MonoBehaviour
{
	private GameController gc;

	private InventoryController iv;

	private Transition tr;

	private TextController hintcontroller;

	public tk2dSprite candado;

	public tk2dSprite navaja;

	public tk2dSprite puerta;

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

	private void CogerNavaja()
	{
		if (iv.items[iv.CurrentSelected].name == "llave_caja_herramientas_inventario" && iv.activateHighLight && !gc.llaveHerramientasUsadas)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.llaveHerramientasUsadas = true;
			GetComponent<AudioSource>().Play();
			gc.SaveGameStatus();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name != "llave_caja_herramientas_inventario" && iv.activateHighLight && !gc.llaveHerramientasUsadas)
		{
			GuiaController.ShowRamonHint();
		}
		else if (gc.llaveHerramientasUsadas)
		{
			if (!gc.navaja)
			{
				iv.AddItems(navaja.gameObject);
				navaja.GetComponent<AudioSource>().Play();
				gc.navaja = true;
				gc.SaveGameStatus();
				Alphas();
			}
		}
		else
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("cajaherramientascerrada"));
		}
	}

	private void Alphas()
	{
		if (gc.llaveHerramientasUsadas)
		{
			puerta.color = Color.white;
			if (gc.navaja)
			{
				navaja.color = Color.clear;
			}
			else
			{
				navaja.color = Color.white;
			}
			candado.SetSprite("candado abierto");
		}
		else
		{
			puerta.color = Color.clear;
			navaja.color = Color.clear;
			candado.SetSprite("candado cerrado");
		}
	}
}
