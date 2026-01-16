using System.Collections;
using UnityEngine;

public class ControlPuzlePiano : MonoBehaviour
{
	private GameController gc;

	private InventoryController iv;

	private TextController hintcontroller;

	private Transition tr;

	public tk2dSprite luzroja;

	public tk2dSprite luzverde;

	public int needBox;

	public int b1;

	public int b2;

	public int b3;

	public int b4;

	public bool puedo;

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

	private void ControlPuzle(tk2dUIItem source)
	{
		if (!puedo && !gc.puzlepiano)
		{
			if (needBox == 0)
			{
				b1 = int.Parse(source.name);
			}
			else if (needBox == 1)
			{
				b2 = int.Parse(source.name);
			}
			else if (needBox == 2)
			{
				b3 = int.Parse(source.name);
			}
			else if (needBox == 3)
			{
				b4 = int.Parse(source.name);
			}
			needBox++;
			StartCoroutine(CheckSolution());
		}
		source.GetComponent<AudioSource>().Play();
	}

	private IEnumerator luzrojaeffect()
	{
		luzroja.color = Color.white;
		yield return new WaitForSeconds(1f);
		luzroja.color = Color.clear;
	}

	private IEnumerator CheckSolution()
	{
		if (needBox < 4)
		{
			yield break;
		}
		if (b1 == 7 && b2 == 2 && b3 == 10 && b4 == 11)
		{
			if (gc.pista2)
			{
				yield return new WaitForSeconds(0.3f);
				luzverde.color = Color.white;
				gc.puzlepiano = true;
				gc.SaveGameStatus();
				GetComponent<AudioSource>().Play();
				yield return new WaitForSeconds(1f);
				tr.sceneToChange = "Buhardilla";
				tr.fadedNow = true;
				luzverde.color = Color.clear;
				needBox = 0;
				puedo = false;
			}
			else
			{
				puedo = true;
				luzroja.color = Color.white;
				yield return new WaitForSeconds(1f);
				needBox = 0;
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
			puedo = false;
			luzroja.color = Color.clear;
		}
	}

	private void Alphas()
	{
		if (gc.puzlepiano)
		{
			luzverde.color = Color.white;
			luzroja.color = Color.clear;
		}
		else
		{
			luzverde.color = Color.clear;
			luzroja.color = Color.clear;
		}
	}
}
