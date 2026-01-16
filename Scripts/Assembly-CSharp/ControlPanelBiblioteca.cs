using System.Collections;
using UnityEngine;

public class ControlPanelBiblioteca : MonoBehaviour
{
	private GameController gc;

	private InventoryController iv;

	private TextController hintcontroller;

	public tk2dSprite luzverde;

	public tk2dSprite luzroja;

	public int needBox;

	public int b1;

	public int b2;

	public int b3;

	public int b4;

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
		if (!puedo && !gc.puertaBiblioteca)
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
	}

	private IEnumerator CheckSolution()
	{
		if (needBox < 4)
		{
			yield break;
		}
		if (b1 == 7 && b2 == 0 && b3 == 5 && b4 == 4)
		{
			if (gc.pista3)
			{
				gc.puertaBiblioteca = true;
				gc.SaveGameStatus();
				luzverde.color = Color.white;
				yield return new WaitForSeconds(1f);
				GetComponent<AudioSource>().Play();
				tr.sceneToChange = "Recibidor";
				tr.fadedNow = true;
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
		if (gc.puertaBiblioteca)
		{
			luzverde.color = Color.white;
		}
		else
		{
			luzverde.color = Color.clear;
		}
	}
}
