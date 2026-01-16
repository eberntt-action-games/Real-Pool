using I2.Loc;
using UnityEngine;

public class ControlCajon : MonoBehaviour
{
	private Transition tr;

	private GameController gc;

	public tk2dSprite llave;

	public tk2dSprite cajon;

	private InventoryController iv;

	private TextController hintcontroller;

	private void Start()
	{
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
		iv = InventoryController._instance;
		if (tr == null)
		{
			tr = GameObject.FindGameObjectWithTag("Fader").GetComponent<Transition>();
		}
		if (hintcontroller == null)
		{
			hintcontroller = GameObject.FindGameObjectWithTag("Pergamino").GetComponent<TextController>();
		}
		Alphas();
	}

	private void CogerLlaveAseo()
	{
		if (iv.items[iv.CurrentSelected].name == "manivela_aseo_esclavos_inventario" && iv.activateHighLight && !gc.manivelausada)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.manivelausada = true;
			cajon.GetComponent<AudioSource>().Play();
			gc.SaveGameStatus();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name != "manivela_aseo_esclavos_inventario" && iv.activateHighLight && !gc.manivelausada)
		{
			GuiaController.ShowRamonHint();
		}
		else if (gc.manivelausada)
		{
			if (!gc.llaveCocina)
			{
				iv.AddItems(llave.gameObject);
				llave.GetComponent<AudioSource>().Play();
				gc.llaveCocina = true;
				gc.SaveGameStatus();
				Alphas();
			}
		}
		else
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("faltamanivela"));
		}
	}

	private void Alphas()
	{
		if (gc.manivelausada)
		{
			cajon.color = Color.white;
			if (gc.llaveCocina)
			{
				llave.color = Color.clear;
			}
			else
			{
				llave.color = Color.white;
			}
		}
		else
		{
			cajon.color = Color.clear;
			llave.color = Color.clear;
		}
	}
}
