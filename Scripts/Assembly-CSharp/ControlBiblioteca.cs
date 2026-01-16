using UnityEngine;

public class ControlBiblioteca : MonoBehaviour
{
	public tk2dSprite puertaPintura;

	public tk2dSprite puertaDespacho;

	private GameController gc;

	private InventoryController iv;

	private TextController hintcontroller;

	private Transition tr;

	public AudioClip[] audios = new AudioClip[0];

	public tk2dSprite mverde;

	public tk2dSprite mrojo;

	public tk2dSprite lupamesa;

	public tk2dSprite mazul;

	public tk2dSprite mamarillo;

	public tk2dSprite compuerta;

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

	private void AbrirPintura()
	{
		if (gc.puertaPintura)
		{
			tr.sceneToChange = "Pintura";
			tr.fadedNow = true;
		}
	}

	private void IrPuzlePanel()
	{
		if (!gc.puzlebibliopesa)
		{
			tr.sceneToChange = "Subnumerobiblio";
			tr.fadedNow = true;
		}
		else if (!gc.puertaDespacho)
		{
			tr.sceneToChange = "SubCirculo";
			tr.fadedNow = true;
		}
	}

	private void AbrirDespacho()
	{
		if (gc.puertaDespacho)
		{
			tr.sceneToChange = "Despacho";
			tr.fadedNow = true;
		}
	}

	private void Alphas()
	{
		if (gc.puertaDespacho)
		{
			puertaDespacho.color = Color.white;
		}
		else
		{
			puertaDespacho.color = Color.clear;
		}
		if (gc.puertaPintura)
		{
			puertaPintura.color = Color.white;
		}
		else
		{
			puertaPintura.color = Color.clear;
		}
		if (gc.medallonVerdeUsado)
		{
			mverde.color = Color.white;
		}
		else
		{
			mverde.color = Color.clear;
		}
		if (gc.medallonrojousado)
		{
			mrojo.color = Color.white;
		}
		else
		{
			mrojo.color = Color.clear;
		}
		if (gc.medallonazulusado)
		{
			mazul.color = Color.white;
		}
		else
		{
			mazul.color = Color.clear;
		}
		if (gc.medallonamarillousado)
		{
			mamarillo.color = Color.white;
		}
		else
		{
			mamarillo.color = Color.clear;
		}
		if (gc.lupausada)
		{
			lupamesa.color = Color.white;
		}
		else
		{
			lupamesa.color = Color.clear;
		}
		if (gc.puzlebibliopesa)
		{
			compuerta.color = Color.white;
		}
		else
		{
			compuerta.color = Color.clear;
		}
	}
}
