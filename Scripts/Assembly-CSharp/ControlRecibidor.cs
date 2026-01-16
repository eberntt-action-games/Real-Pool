using I2.Loc;
using UnityEngine;

public class ControlRecibidor : MonoBehaviour
{
	public tk2dSprite puertaAseo;

	public tk2dSprite puertaBiblioteca;

	public tk2dSprite puertaComedor;

	public tk2dSprite pantallaLuz;

	public tk2dSprite tapa;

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

	private void AbrirTapa()
	{
		if (gc.tapaAbierta)
		{
			if (iv.items[iv.CurrentSelected].name == "palanca-inventario" && iv.activateHighLight && !gc.palancaUsada)
			{
				iv.itemsEncontrados--;
				iv.items.RemoveAt(iv.CurrentSelected);
				iv.CurrentSelected = iv.itemsEncontrados;
				iv.activateHighLight = false;
				iv.Resplandor.enabled = false;
				gc.palancaUsada = true;
				gc.SaveGameStatus();
				pantallaLuz.GetComponent<AudioSource>().clip = audios[1];
				pantallaLuz.GetComponent<AudioSource>().Play();
				GuiaController.ShowGuide(LocalizationManager.GetTermTranslation("Guide1"));
				iv.SaveInventory();
				Alphas();
			}
			else if (iv.items[iv.CurrentSelected].name != "palanca-inventario" && iv.activateHighLight && !gc.palancaUsada)
			{
				GuiaController.ShowRamonHint();
			}
			else if (!gc.palancaUsada)
			{
				hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("palanca"));
			}
		}
		if (!gc.tapaAbierta)
		{
			gc.tapaAbierta = true;
			pantallaLuz.GetComponent<AudioSource>().clip = audios[3];
			pantallaLuz.GetComponent<AudioSource>().Play();
			Alphas();
			gc.SaveGameStatus();
		}
	}

	private void AbrirAseo()
	{
		if (gc.palancaUsada)
		{
			if (!gc.puertaAseo)
			{
				gc.puertaAseo = true;
				pantallaLuz.GetComponent<AudioSource>().clip = audios[0];
				pantallaLuz.GetComponent<AudioSource>().Play();
				Alphas();
				gc.SaveGameStatus();
			}
			else
			{
				tr.sceneToChange = "Aseo";
				tr.fadedNow = true;
			}
		}
		else
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("noluz"));
		}
	}

	public void AbrirComedor()
	{
		if (gc.palancaUsada)
		{
			if (!gc.puertaComedor)
			{
				gc.puertaComedor = true;
				pantallaLuz.GetComponent<AudioSource>().clip = audios[0];
				pantallaLuz.GetComponent<AudioSource>().Play();
				Alphas();
				gc.SaveGameStatus();
			}
			else
			{
				tr.sceneToChange = "Comedor";
				tr.fadedNow = true;
			}
		}
		else
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("noluz"));
		}
	}

	private void AbrirBiblioteca()
	{
		if (gc.palancaUsada)
		{
			if (iv.items[iv.CurrentSelected].name == "llave_aula_inventario" && iv.activateHighLight && !gc.puertaBiblioteca)
			{
				iv.itemsEncontrados--;
				iv.items.RemoveAt(iv.CurrentSelected);
				iv.CurrentSelected = iv.itemsEncontrados;
				iv.activateHighLight = false;
				iv.Resplandor.enabled = false;
				gc.puertaBiblioteca = true;
				gc.SaveGameStatus();
				GetComponent<AudioSource>().clip = audios[0];
				GetComponent<AudioSource>().Play();
				iv.SaveInventory();
				Alphas();
			}
			else if (iv.items[iv.CurrentSelected].name != "llave_aula_inventario" && iv.activateHighLight && !gc.puertaBiblioteca)
			{
				GuiaController.ShowRamonHint();
			}
			else if (gc.puertaBiblioteca)
			{
				tr.sceneToChange = "Biblioteca";
				tr.fadedNow = true;
			}
			else
			{
				GetComponent<AudioSource>().clip = audios[2];
				GetComponent<AudioSource>().Play();
				hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("cerradapanel"));
			}
		}
		else
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("noluz"));
		}
	}

	private void Alphas()
	{
		if (gc.palancaUsada)
		{
			pantallaLuz.color = Color.white;
			tapa.SetSprite("Cuadro-electrico-encendido");
		}
		else
		{
			pantallaLuz.color = Color.clear;
		}
		if (gc.tapaAbierta)
		{
			tapa.color = Color.white;
		}
		else
		{
			tapa.color = Color.clear;
		}
		if (gc.puertaAseo)
		{
			puertaAseo.color = Color.white;
		}
		else
		{
			puertaAseo.color = Color.clear;
		}
		if (gc.puertaComedor)
		{
			puertaComedor.color = Color.white;
		}
		else
		{
			puertaComedor.color = Color.clear;
		}
		if (gc.puertaBiblioteca)
		{
			puertaBiblioteca.color = Color.white;
		}
		else
		{
			puertaBiblioteca.color = Color.clear;
		}
	}

	public void IrDerecha()
	{
		if (gc.palancaUsada)
		{
			tr.sceneToChange = "PasilloDerecha";
			tr.fadedNow = true;
		}
		else
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("noluz"));
		}
	}

	public void IrIzquierda()
	{
		if (gc.palancaUsada)
		{
			tr.sceneToChange = "PasilloIzquierda";
			tr.fadedNow = true;
		}
		else
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("noluz"));
		}
	}

	public void IrPuzleComoda()
	{
		if (gc.palancaUsada)
		{
			tr.sceneToChange = "SubPuzleComoda";
			tr.fadedNow = true;
		}
		else
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("noluz"));
		}
	}

	public void IrPuzleCodigos()
	{
		if (gc.palancaUsada)
		{
			tr.sceneToChange = "Subpuzlecodigos";
			tr.fadedNow = true;
		}
		else
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("noluz"));
		}
	}
}
