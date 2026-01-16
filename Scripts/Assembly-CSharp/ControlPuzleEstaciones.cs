using System.Collections;
using UnityEngine;

public class ControlPuzleEstaciones : MonoBehaviour
{
	public tk2dSprite box1;

	public tk2dSprite box2;

	public tk2dSprite box3;

	public tk2dSprite box4;

	public int p1;

	public int p2;

	public int p3;

	public int p4;

	public tk2dSprite bola;

	public tk2dSprite cajon;

	public tk2dSprite aguja;

	private InventoryController iv;

	private Transition tr;

	private GameController gc;

	private void Start()
	{
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
		if (tr == null)
		{
			tr = GameObject.FindGameObjectWithTag("Fader").GetComponent<Transition>();
		}
		iv = InventoryController._instance;
		Alphas();
	}

	private void P1Controller(tk2dUIItem source)
	{
		if (gc.puzleEstacionesResuelto)
		{
			return;
		}
		if (source.name == "S1")
		{
			p1++;
			if (p1 == 4)
			{
				p1 = 0;
			}
		}
		else
		{
			p1--;
			if (p1 == -1)
			{
				p1 = 3;
			}
		}
		StartCoroutine(CheckPuzle());
		ControlSprites1();
	}

	private void P2Controller(tk2dUIItem source)
	{
		if (gc.puzleEstacionesResuelto)
		{
			return;
		}
		if (source.name == "S2")
		{
			p2++;
			if (p2 == 4)
			{
				p2 = 0;
			}
		}
		else
		{
			p2--;
			if (p2 == -1)
			{
				p2 = 3;
			}
		}
		StartCoroutine(CheckPuzle());
		ControlSprites2();
	}

	private void P3Controller(tk2dUIItem source)
	{
		if (gc.puzleEstacionesResuelto)
		{
			return;
		}
		if (source.name == "S3")
		{
			p3++;
			if (p3 == 4)
			{
				p3 = 0;
			}
		}
		else
		{
			p3--;
			if (p3 == -1)
			{
				p3 = 3;
			}
		}
		StartCoroutine(CheckPuzle());
		ControlSprites3();
	}

	private void P4Controller(tk2dUIItem source)
	{
		if (gc.puzleEstacionesResuelto)
		{
			return;
		}
		if (source.name == "S4")
		{
			p4++;
			if (p4 == 4)
			{
				p4 = 0;
			}
		}
		else
		{
			p4--;
			if (p4 == -1)
			{
				p4 = 3;
			}
		}
		StartCoroutine(CheckPuzle());
		ControlSprites4();
	}

	private void ControlSprites1()
	{
		if (p1 == 0)
		{
			box1.SetSprite("primavera");
		}
		else if (p1 == 1)
		{
			box1.SetSprite("otoño");
		}
		else if (p1 == 2)
		{
			box1.SetSprite("verano");
		}
		else if (p1 == 3)
		{
			box1.SetSprite("invierno");
		}
	}

	private void ControlSprites2()
	{
		if (p2 == 0)
		{
			box2.SetSprite("primavera");
		}
		else if (p2 == 1)
		{
			box2.SetSprite("otoño");
		}
		else if (p2 == 2)
		{
			box2.SetSprite("verano");
		}
		else if (p2 == 3)
		{
			box2.SetSprite("invierno");
		}
	}

	private void ControlSprites3()
	{
		if (p3 == 0)
		{
			box3.SetSprite("primavera");
		}
		else if (p3 == 1)
		{
			box3.SetSprite("otoño");
		}
		else if (p3 == 2)
		{
			box3.SetSprite("verano");
		}
		else if (p3 == 3)
		{
			box3.SetSprite("invierno");
		}
	}

	private void ControlSprites4()
	{
		if (p4 == 0)
		{
			box4.SetSprite("primavera");
		}
		else if (p4 == 1)
		{
			box4.SetSprite("otoño");
		}
		else if (p4 == 2)
		{
			box4.SetSprite("verano");
		}
		else if (p4 == 3)
		{
			box4.SetSprite("invierno");
		}
	}

	private IEnumerator CheckPuzle()
	{
		if (p1 == 3 && p2 == 2 && p3 == 0 && p4 == 1)
		{
			yield return new WaitForSeconds(0.1f);
			if (gc.pista1)
			{
				gc.puzleEstacionesResuelto = true;
				GetComponent<AudioSource>().Play();
				gc.SaveGameStatus();
				Alphas();
			}
		}
	}

	private void CogerAguja()
	{
		if (gc.puzleEstacionesResuelto && !gc.agujagramofono)
		{
			iv.AddItems(aguja.gameObject);
			aguja.GetComponent<AudioSource>().Play();
			gc.agujagramofono = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void Alphas()
	{
		if (!gc.puzleEstacionesResuelto)
		{
			cajon.color = Color.clear;
			bola.color = Color.clear;
			aguja.color = Color.clear;
			return;
		}
		box1.SetSprite("invierno");
		box2.SetSprite("verano");
		box3.SetSprite("primavera");
		box4.SetSprite("otoño");
		cajon.color = Color.white;
		bola.color = Color.white;
		if (gc.agujagramofono)
		{
			aguja.color = Color.clear;
		}
		else
		{
			aguja.color = Color.white;
		}
	}
}
