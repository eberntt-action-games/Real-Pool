using UnityEngine;

public class ControlReloj : MonoBehaviour
{
	private TextController hintController;

	private GameController gc;

	private InventoryController iv;

	public tk2dSprite cajon;

	public tk2dSprite manivela;

	public tk2dSprite minutos;

	public tk2dSprite horas;

	public tk2dSprite segundos;

	public int h;

	public int m;

	public int s;

	public CircleCollider2D h1;

	public CircleCollider2D m1;

	public CircleCollider2D s1;

	private void Start()
	{
		iv = InventoryController._instance;
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
		if (hintController == null)
		{
			hintController = GameObject.FindGameObjectWithTag("Pergamino").GetComponent<TextController>();
		}
		Alphas();
	}

	private void ControlPuzle(tk2dUIItem source)
	{
		if (!gc.PuzleReloj)
		{
			if (source.name == "Horas")
			{
				h = (h + 1) % 12;
				horas.transform.localEulerAngles = new Vector3(0f, 0f, horas.transform.localEulerAngles.z - 30f);
			}
			if (source.name == "Minutos")
			{
				m = (m + 1) % 12;
				minutos.transform.localEulerAngles = new Vector3(0f, 0f, minutos.transform.localEulerAngles.z - 30f);
			}
			if (source.name == "Segundos")
			{
				s = (s + 1) % 12;
				segundos.transform.localEulerAngles = new Vector3(0f, 0f, segundos.transform.localEulerAngles.z - 30f);
			}
			CheckSolution();
		}
	}

	private void CheckSolution()
	{
		if (h == 11 && m == 4 && s == 8 && gc.pista6)
		{
			gc.PuzleReloj = true;
			GetComponent<AudioSource>().Play();
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void CogerManivela()
	{
		if (!gc.manivela && gc.PuzleReloj)
		{
			iv.AddItems(manivela.gameObject);
			manivela.GetComponent<AudioSource>().Play();
			gc.manivela = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void Alphas()
	{
		if (gc.PuzleReloj)
		{
			horas.transform.localEulerAngles = new Vector3(0f, 0f, 30f);
			minutos.transform.localEulerAngles = new Vector3(0f, 0f, -60f);
			segundos.transform.localEulerAngles = new Vector3(0f, 0f, 150f);
			h1.enabled = false;
			m1.enabled = false;
			s1.enabled = false;
			cajon.color = Color.white;
			if (!gc.manivela)
			{
				manivela.GetComponent<BoxCollider2D>().enabled = true;
				manivela.color = Color.white;
			}
			else
			{
				manivela.color = Color.clear;
			}
		}
		else
		{
			manivela.GetComponent<BoxCollider2D>().enabled = false;
			cajon.color = Color.clear;
			manivela.color = Color.clear;
			h1.enabled = true;
			m1.enabled = true;
			s1.enabled = true;
		}
	}
}
