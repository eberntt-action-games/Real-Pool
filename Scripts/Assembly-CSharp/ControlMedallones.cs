using I2.Loc;
using UnityEngine;

public class ControlMedallones : MonoBehaviour
{
	public tk2dSprite medallonverde;

	public tk2dSprite medallonrojo;

	public tk2dSprite medallonazul;

	public tk2dSprite medallonamarillo;

	private GameController gc;

	private InventoryController iv;

	private TextController hintcontroller;

	private Transition tr;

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
		if (tr == null)
		{
			tr = GameObject.FindGameObjectWithTag("Fader").GetComponent<Transition>();
		}
		Alphas();
	}

	private void MedallonRojo()
	{
		if (iv.items[iv.CurrentSelected].name == "Medallion_rojo_inventario" && iv.activateHighLight && !gc.medallonrojousado)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.medallonrojousado = true;
			gc.SaveGameStatus();
			GetComponent<AudioSource>().Play();
			iv.SaveInventory();
			Alphas();
			CheckSolution();
		}
		else if (iv.items[iv.CurrentSelected].name != "Medallion_rojo_inventario" && iv.activateHighLight && !gc.medallonrojousado)
		{
			GuiaController.ShowRamonHint();
		}
		else if (!gc.medallonrojousado)
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("medallon"));
		}
	}

	private void MedallonVerde()
	{
		if (iv.items[iv.CurrentSelected].name == "Medallon_verde_inventario" && iv.activateHighLight && !gc.medallonVerdeUsado)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.medallonVerdeUsado = true;
			gc.SaveGameStatus();
			GetComponent<AudioSource>().Play();
			iv.SaveInventory();
			Alphas();
			CheckSolution();
		}
		else if (iv.items[iv.CurrentSelected].name != "Medallon_verde_inventario" && iv.activateHighLight && !gc.medallonVerdeUsado)
		{
			GuiaController.ShowRamonHint();
		}
		else if (!gc.medallonVerdeUsado)
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("medallon"));
		}
	}

	private void MedallonAzul()
	{
		if (iv.items[iv.CurrentSelected].name == "Medallon_azul_inventario" && iv.activateHighLight && !gc.medallonazulusado)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.medallonazulusado = true;
			gc.SaveGameStatus();
			GetComponent<AudioSource>().Play();
			iv.SaveInventory();
			Alphas();
			CheckSolution();
		}
		else if (iv.items[iv.CurrentSelected].name != "Medallon_azul_inventario" && iv.activateHighLight && !gc.medallonazulusado)
		{
			GuiaController.ShowRamonHint();
		}
		else if (!gc.medallonazulusado)
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("medallon"));
		}
	}

	private void MedallonAmarillo()
	{
		if (iv.items[iv.CurrentSelected].name == "Medallon_amarillo_inventario" && iv.activateHighLight && !gc.medallonamarillousado)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.medallonamarillousado = true;
			gc.SaveGameStatus();
			GetComponent<AudioSource>().Play();
			iv.SaveInventory();
			Alphas();
			CheckSolution();
		}
		else if (iv.items[iv.CurrentSelected].name != "Medallon_amarillo_inventario" && iv.activateHighLight && !gc.medallonamarillousado)
		{
			GuiaController.ShowRamonHint();
		}
		else if (!gc.medallonamarillousado)
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("medallon"));
		}
	}

	private void CheckSolution()
	{
		if (gc.medallonamarillousado && gc.medallonazulusado && gc.medallonrojousado && gc.medallonVerdeUsado)
		{
			pista.cogerPista7();
			gc.puertaPintura = true;
			medallonrojo.GetComponent<AudioSource>().Play();
			gc.SaveGameStatus();
			medallonamarillo.GetComponent<AudioSource>().Play();
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("heoidoalgo"));
		}
	}

	private void Alphas()
	{
		if (gc.medallonrojousado)
		{
			medallonrojo.color = Color.white;
		}
		else
		{
			medallonrojo.color = Color.clear;
		}
		if (gc.medallonVerdeUsado)
		{
			medallonverde.color = Color.white;
		}
		else
		{
			medallonverde.color = Color.clear;
		}
		if (gc.medallonazulusado)
		{
			medallonazul.color = Color.white;
		}
		else
		{
			medallonazul.color = Color.clear;
		}
		if (gc.medallonamarillousado)
		{
			medallonamarillo.color = Color.white;
		}
		else
		{
			medallonamarillo.color = Color.clear;
		}
	}
}
