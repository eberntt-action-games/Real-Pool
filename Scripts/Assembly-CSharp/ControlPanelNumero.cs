using System.Collections;
using UnityEngine;

public class ControlPanelNumero : MonoBehaviour
{
	private GameController gc;

	private InventoryController iv;

	private TextController hintcontroller;

	public tk2dSprite luzroja;

	public tk2dSprite luzverde;

	public tk2dSprite box1;

	public tk2dSprite box2;

	public tk2dSprite box3;

	public int needBox;

	public int b1;

	public int b2;

	public int b3;

	public bool puedo;

	private Transition tr;

	private void Start()
	{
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

	private void ControlPanel(tk2dUIItem source)
	{
		if (!puedo && !gc.puzlebibliopesa)
		{
			if (needBox == 0)
			{
				box1.color = Color.white;
				box1.SetSprite(source.name);
				b1 = int.Parse(source.name);
			}
			else if (needBox == 1)
			{
				box2.color = Color.white;
				box2.SetSprite(source.name);
				b2 = int.Parse(source.name);
			}
			else if (needBox == 2)
			{
				box3.color = Color.white;
				box3.SetSprite(source.name);
				b3 = int.Parse(source.name);
			}
			needBox++;
			StartCoroutine(CheckSolution());
		}
	}

	private IEnumerator luzrojaeffect()
	{
		luzroja.color = Color.white;
		yield return new WaitForSeconds(1f);
		luzroja.color = Color.clear;
	}

	private IEnumerator CheckSolution()
	{
		if (needBox < 3)
		{
			yield break;
		}
		if (b1 == 2 && b2 == 8 && b3 == 3)
		{
			if (gc.pista8)
			{
				yield return new WaitForSeconds(1f);
				luzverde.color = Color.white;
				gc.puzlebibliopesa = true;
				GetComponent<AudioSource>().Play();
				gc.SaveGameStatus();
				yield return new WaitForSeconds(1f);
				luzverde.color = Color.clear;
				needBox = 0;
				box1.color = Color.clear;
				box2.color = Color.clear;
				box3.color = Color.clear;
				puedo = false;
				tr.sceneToChange = "Biblioteca";
				tr.fadedNow = true;
			}
			else
			{
				puedo = true;
				luzroja.color = Color.white;
				yield return new WaitForSeconds(1f);
				needBox = 0;
				box1.color = Color.clear;
				box2.color = Color.clear;
				box3.color = Color.clear;
				puedo = false;
				luzroja.color = Color.clear;
			}
		}
		else
		{
			puedo = true;
			luzroja.color = Color.white;
			yield return new WaitForSeconds(1f);
			needBox = 0;
			box1.color = Color.clear;
			box2.color = Color.clear;
			box3.color = Color.clear;
			puedo = false;
			luzroja.color = Color.clear;
		}
	}

	private void Alphas()
	{
		if (gc.puzlebibliopesa)
		{
			box1.SetSprite("2");
			box2.SetSprite("8");
			box3.SetSprite("3");
			luzverde.color = Color.white;
		}
		else
		{
			box1.color = Color.clear;
			box2.color = Color.clear;
			box3.color = Color.clear;
			luzverde.color = Color.clear;
			luzroja.color = Color.clear;
		}
	}
}
