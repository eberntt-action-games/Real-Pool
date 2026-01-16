using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class OpenDoorController : MonoBehaviour
{
	public string Clave;

	private TextController HintController;

	public bool puertaAbierta;

	private InventoryController iv;

	private Transition tr;

	public string scene;

	public AudioClip[] audios = new AudioClip[0];

	public string TextoCosasCerradas;

	public tk2dSprite puerta;

	public bool SoyUnapuerta;

	private GameController gc;

	private void Awake()
	{
		if (HintController == null)
		{
			HintController = GameObject.FindGameObjectWithTag("Pergamino").GetComponent<TextController>();
		}
		iv = InventoryController._instance;
		if (tr == null)
		{
			tr = GameObject.FindGameObjectWithTag("Fader").GetComponent<Transition>();
		}
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
	}

	private void Start()
	{
		AlphaPuertas();
	}

	public void FuncionAbrir(tk2dUIItem source)
	{
		if (iv.items[iv.CurrentSelected].name == Clave && iv.activateHighLight && !puertaAbierta)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			puertaAbierta = true;
			if (SoyUnapuerta)
			{
				AlphaPuertas();
			}
			GetComponent<AudioSource>().clip = audios[0];
			GetComponent<AudioSource>().Play();
		}
		else if (iv.items[iv.CurrentSelected].name != Clave && iv.activateHighLight && !puertaAbierta)
		{
			switch (Random.Range(0, 2))
			{
			case 0:
				HintController.ShowHints("Objeto erroneo prueba con otro");
				break;
			case 1:
				HintController.ShowHints("Este objeto no sirve");
				break;
			case 2:
				HintController.ShowHints("¿Quizas si tuviera otro objeto?");
				break;
			}
		}
		else if (puertaAbierta)
		{
			tr.sceneToChange = scene;
			tr.fadedNow = true;
		}
		else
		{
			HintController.ShowHints(TextoCosasCerradas);
			GetComponent<AudioSource>().clip = audios[1];
			GetComponent<AudioSource>().Play();
		}
	}

	public void AlphaPuertas()
	{
		if (puertaAbierta)
		{
			puerta.color = Color.white;
		}
		else
		{
			puerta.color = Color.clear;
		}
	}
}
