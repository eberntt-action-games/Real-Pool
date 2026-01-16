using System.Collections;
using DG.Tweening;
using UnityEngine;

public class ControlPuzleTV : MonoBehaviour
{
	private Transition tr;

	private GameController gc;

	public Transform p1;

	public Transform p2;

	public Transform p3;

	public Transform p4;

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
		if (tr == null)
		{
			tr = GameObject.FindGameObjectWithTag("Fader").GetComponent<Transition>();
		}
	}

	private void ControlPuzle(tk2dUIItem source)
	{
		if (gc.puzleDorm3)
		{
			return;
		}
		if (source.name == "b1")
		{
			s1 = (s1 + 1) % 5;
			if (s1 == 0)
			{
				p1.DOMoveX(-136f, 0f);
			}
			else if (s1 == 1)
			{
				p1.DOMoveX(-15f, 0f);
			}
			else if (s1 == 2)
			{
				p1.DOMoveX(107f, 0f);
			}
			else if (s1 == 3)
			{
				p1.DOMoveX(230f, 0f);
			}
			else if (s1 == 4)
			{
				p1.DOMoveX(350f, 0f);
			}
		}
		else if (source.name == "b2")
		{
			s2 = (s2 + 1) % 5;
			if (s2 == 0)
			{
				p2.DOMoveX(-136f, 0f);
			}
			else if (s2 == 1)
			{
				p2.DOMoveX(-15f, 0f);
			}
			else if (s2 == 2)
			{
				p2.DOMoveX(107f, 0f);
			}
			else if (s2 == 3)
			{
				p2.DOMoveX(230f, 0f);
			}
			else if (s2 == 4)
			{
				p2.DOMoveX(350f, 0f);
			}
		}
		else if (source.name == "b3")
		{
			s3 = (s3 + 1) % 5;
			if (s3 == 0)
			{
				p3.DOMoveX(-136f, 0f);
			}
			else if (s3 == 1)
			{
				p3.DOMoveX(-15f, 0f);
			}
			else if (s3 == 2)
			{
				p3.DOMoveX(107f, 0f);
			}
			else if (s3 == 3)
			{
				p3.DOMoveX(230f, 0f);
			}
			else if (s3 == 4)
			{
				p3.DOMoveX(350f, 0f);
			}
		}
		else if (source.name == "b4")
		{
			s4 = (s4 + 1) % 5;
			if (s4 == 0)
			{
				p4.DOMoveX(-136f, 0f);
			}
			else if (s4 == 1)
			{
				p4.DOMoveX(-15f, 0f);
			}
			else if (s4 == 2)
			{
				p4.DOMoveX(107f, 0f);
			}
			else if (s4 == 3)
			{
				p4.DOMoveX(230f, 0f);
			}
			else if (s4 == 4)
			{
				p4.DOMoveX(350f, 0f);
			}
		}
		StartCoroutine(CheckSolution());
	}

	private IEnumerator CheckSolution()
	{
		if (gc.pista4 && s1 == 1 && s2 == 3 && s3 == 0 && s4 == 2)
		{
			gc.puzleDorm3 = true;
			gc.SaveGameStatus();
			GetComponent<AudioSource>().Play();
			yield return new WaitForSeconds(0.5f);
			tr.sceneToChange = "Dormitorio3";
			tr.fadedNow = true;
		}
	}
}
