using I2.Loc;
using UnityEngine;

public class ControlAseoSup : MonoBehaviour
{
	private GameController gc;

	private InventoryController iv;

	private Transition tr;

	private TextController hintcontroller;

	public tk2dSprite espejo;

	public tk2dSprite escombro;

	public tk2dSprite enlucido;

	public tk2dSprite medallon;

	public tk2dSprite llave;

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

	private void RomperPared()
	{
		if (iv.items[iv.CurrentSelected].name == "martillo_inventario" && iv.activateHighLight && !gc.martilloUsado)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.martilloUsado = true;
			gc.SaveGameStatus();
			GetComponent<AudioSource>().Play();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name != "martillo_inventario" && iv.activateHighLight && !gc.martilloUsado)
		{
			GuiaController.ShowRamonHint();
		}
		else if (!gc.martilloUsado)
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("martillo"));
		}
	}

	private void AbrirEspejo()
	{
		if (!gc.espejo)
		{
			espejo.GetComponent<AudioSource>().Play();
			gc.espejo = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void CogerLlave()
	{
		if (!gc.llaveDorm1Exclavos && gc.espejo)
		{
			iv.AddItems(llave.gameObject);
			llave.GetComponent<AudioSource>().Play();
			gc.llaveDorm1Exclavos = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void CogerMedallonVerde()
	{
		if (!gc.medallonVerde && gc.martilloUsado)
		{
			iv.AddItems(medallon.gameObject);
			medallon.GetComponent<AudioSource>().Play();
			gc.medallonVerde = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void Alphas()
	{
		if (gc.martilloUsado)
		{
			enlucido.color = Color.clear;
			enlucido.GetComponent<BoxCollider2D>().enabled = false;
			medallon.GetComponent<BoxCollider2D>().enabled = true;
			if (!gc.medallonVerde)
			{
				medallon.color = Color.white;
			}
			else
			{
				medallon.color = Color.clear;
			}
			escombro.color = Color.white;
		}
		else
		{
			enlucido.color = Color.white;
			escombro.color = Color.clear;
			medallon.color = Color.clear;
			medallon.GetComponent<BoxCollider2D>().enabled = false;
			enlucido.GetComponent<BoxCollider2D>().enabled = true;
		}
		if (gc.espejo)
		{
			espejo.color = Color.white;
			espejo.GetComponent<BoxCollider2D>().enabled = false;
			if (gc.llaveDorm1Exclavos)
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
			espejo.GetComponent<BoxCollider2D>().enabled = true;
			llave.color = Color.clear;
			espejo.color = Color.clear;
		}
	}
}
