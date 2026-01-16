using I2.Loc;
using TMPro;
using UnityEngine;

public class ControlCarta : MonoBehaviour
{
	private GameController gc;

	private InventoryController iv;

	private Transition tr;

	private TextController hintcontroller;

	public tk2dSprite carta1;

	public tk2dSprite carta2;

	public tk2dSprite carta3;

	public GameObject idiomas;

	public GameObject boton;

	public TextMeshPro text;

	private bool abrir;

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
		CheckSolution();
	}

	private void AbrirCarta()
	{
		if (!LocalizationManager.CurrentLanguage.Contains("English"))
		{
			abrir = !abrir;
			if (abrir)
			{
				idiomas.SetActive(true);
				text.text = LocalizationManager.GetTermTranslation("Atras");
			}
			else
			{
				idiomas.SetActive(false);
				text.text = LocalizationManager.GetTermTranslation("leer");
			}
		}
	}

	private void UsarCarta1()
	{
		if (iv.items[iv.CurrentSelected].name == "trozo_carta_1_inventario" && iv.activateHighLight && !gc.papel1Usado)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.papel1Usado = true;
			gc.SaveGameStatus();
			CheckSolution();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name != "trozo_carta_1_inventario" && iv.activateHighLight && !gc.papel1Usado)
		{
			GuiaController.ShowRamonHint();
		}
		else if (!gc.papel1Usado)
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("unmural"));
		}
	}

	private void UsarCarta2()
	{
		if (iv.items[iv.CurrentSelected].name == "trozo_carta_2_inventario" && iv.activateHighLight && !gc.papel2Usado)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.papel2Usado = true;
			gc.SaveGameStatus();
			CheckSolution();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name != "trozo_carta_2_inventario" && iv.activateHighLight && !gc.papel2Usado)
		{
			GuiaController.ShowRamonHint();
		}
		else if (!gc.papel2Usado)
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("unmural"));
		}
	}

	private void UsarCarta3()
	{
		if (iv.items[iv.CurrentSelected].name == "trozo_carta_3_inventario" && iv.activateHighLight && !gc.papel3Usado)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.papel3Usado = true;
			gc.SaveGameStatus();
			CheckSolution();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name == "trozo_carta_2_inventario" && iv.activateHighLight && !gc.papel2Usado)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.papel2Usado = true;
			gc.SaveGameStatus();
			CheckSolution();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name == "trozo_carta_1_inventario" && iv.activateHighLight && !gc.papel1Usado)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.papel1Usado = true;
			gc.SaveGameStatus();
			CheckSolution();
			iv.SaveInventory();
			Alphas();
		}
		else if (!gc.papel1Usado || !gc.papel2Usado || !gc.papel3Usado)
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("unmural"));
		}
	}

	private void Alphas()
	{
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

	private void CheckSolution()
	{
		if (gc.papel1Usado && gc.papel2Usado && gc.papel3Usado && !LocalizationManager.CurrentLanguage.Contains("English"))
		{
			boton.SetActive(true);
		}
	}
}
