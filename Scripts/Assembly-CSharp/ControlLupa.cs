using I2.Loc;
using UnityEngine;

public class ControlLupa : MonoBehaviour
{
	public tk2dSprite backgroundLupa;

	private GameController gc;

	private InventoryController iv;

	private TextController hintcontroller;

	public PistaEncontrada pista;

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
		Alphas();
	}

	private void UsarLupa()
	{
		if (iv.items[iv.CurrentSelected].name == "Lupa_inventario" && iv.activateHighLight && !gc.lupausada)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.lupausada = true;
			pista.cogerPista5();
			gc.SaveGameStatus();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name != "Lupa_inventario" && iv.activateHighLight && !gc.lupausada)
		{
			GuiaController.ShowRamonHint();
		}
		else
		{
			Debug.Log("lupaaaa");
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("lupatexto"));
		}
	}

	private void Alphas()
	{
		if (gc.lupausada)
		{
			backgroundLupa.color = Color.white;
		}
		else
		{
			backgroundLupa.color = Color.clear;
		}
	}
}
