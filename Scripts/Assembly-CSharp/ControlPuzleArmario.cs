using System.Collections;
using UnityEngine;

public class ControlPuzleArmario : MonoBehaviour
{
	public tk2dSprite puerta;

	public tk2dSprite papel;

	public tk2dSprite llave;

	private GameController gc;

	private InventoryController iv;

	private TextController hintcontroller;

	public tk2dSprite l1;

	public tk2dSprite l2;

	public tk2dSprite l3;

	public tk2dSprite l4;

	public int s1;

	public int s2;

	public int s3;

	public int s4;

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

	private void ControlPuzle(tk2dUIItem source)
	{
		if (gc.puzleArmario)
		{
			return;
		}
		if (source.name == "b1")
		{
			s1 = (s1 + 1) % 4;
			if (s1 == 0)
			{
				l1.SetSprite("Luces verdes");
			}
			else if (s1 == 1)
			{
				l1.SetSprite("Luces rojas");
			}
			else if (s1 == 2)
			{
				l1.SetSprite("Luces amarillas");
			}
			else if (s1 == 3)
			{
				l1.SetSprite("Luces azules");
			}
		}
		else if (source.name == "b2")
		{
			s2 = (s2 + 1) % 4;
			if (s2 == 0)
			{
				l2.SetSprite("Luces verdes");
			}
			else if (s2 == 1)
			{
				l2.SetSprite("Luces rojas");
			}
			else if (s2 == 2)
			{
				l2.SetSprite("Luces amarillas");
			}
			else if (s2 == 3)
			{
				l2.SetSprite("Luces azules");
			}
		}
		else if (source.name == "b3")
		{
			s3 = (s3 + 1) % 4;
			if (s3 == 0)
			{
				l3.SetSprite("Luces verdes");
			}
			else if (s3 == 1)
			{
				l3.SetSprite("Luces rojas");
			}
			else if (s3 == 2)
			{
				l3.SetSprite("Luces amarillas");
			}
			else if (s3 == 3)
			{
				l3.SetSprite("Luces azules");
			}
		}
		else if (source.name == "b4")
		{
			s4 = (s4 + 1) % 4;
			if (s4 == 0)
			{
				l4.SetSprite("Luces verdes");
			}
			else if (s4 == 1)
			{
				l4.SetSprite("Luces rojas");
			}
			else if (s4 == 2)
			{
				l4.SetSprite("Luces amarillas");
			}
			else if (s4 == 3)
			{
				l4.SetSprite("Luces azules");
			}
		}
		StartCoroutine(CheckSolution());
	}

	private IEnumerator CheckSolution()
	{
		if (s1 == 0 && s2 == 1 && s3 == 2 && s4 == 3 && gc.pista7)
		{
			gc.puzleArmario = true;
			GetComponent<AudioSource>().Play();
			gc.SaveGameStatus();
			yield return new WaitForSeconds(0.5f);
			Alphas();
		}
	}

	private void CogerPapel()
	{
		if (gc.puzleArmario && !gc.papel1)
		{
			iv.AddItems(papel.gameObject);
			papel.GetComponent<AudioSource>().Play();
			gc.papel1 = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void CogerLlave()
	{
		if (gc.puzleArmario && !gc.llaveHerramientas)
		{
			iv.AddItems(llave.gameObject);
			llave.GetComponent<AudioSource>().Play();
			gc.llaveHerramientas = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void Alphas()
	{
		if (gc.puzleArmario)
		{
			puerta.color = Color.white;
			if (gc.papel1)
			{
				papel.color = Color.clear;
			}
			else
			{
				papel.color = Color.white;
			}
			if (gc.llaveHerramientas)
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
			puerta.color = Color.clear;
			papel.color = Color.clear;
			llave.color = Color.clear;
		}
		if (gc.puzleArmario)
		{
			l1.SetSprite("Luces verdes");
			l2.SetSprite("Luces rojas");
			l3.SetSprite("Luces amarillas");
			l4.SetSprite("Luces azules");
		}
	}
}
