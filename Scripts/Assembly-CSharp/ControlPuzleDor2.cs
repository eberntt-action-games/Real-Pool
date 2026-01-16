using System.Collections;
using DG.Tweening;
using UnityEngine;

public class ControlPuzleDor2 : MonoBehaviour
{
	public bool b1;

	public bool b2;

	public bool b3;

	public bool b4;

	public bool b5;

	public bool b6;

	private Transition tr;

	private GameController gc;

	public tk2dSprite on;

	public tk2dSprite luzdeco1;

	public tk2dSprite luzdeco2;

	public tk2dSprite l1;

	public tk2dSprite l2;

	public tk2dSprite l3;

	public tk2dSprite l4;

	public tk2dSprite l5;

	public tk2dSprite l6;

	public tk2dSprite s1;

	public tk2dSprite s2;

	public tk2dSprite s3;

	public tk2dSprite s4;

	public tk2dSprite s5;

	public tk2dSprite s6;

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
		Alphas();
	}

	private void ControlPuzle(tk2dUIItem source)
	{
		if (gc.puzleDormitorio2)
		{
			return;
		}
		if (source.name == "b1")
		{
			b1 = !b1;
			if (b1)
			{
				l1.SetSprite("verde");
				s1.FlipY = false;
				s1.transform.DOMoveY(211f, 0f);
			}
			else
			{
				l1.SetSprite("roja");
				s1.FlipY = true;
				s1.transform.DOMoveY(146f, 0f);
			}
		}
		else if (source.name == "b2")
		{
			b2 = !b2;
			if (b2)
			{
				l2.SetSprite("verde");
				s2.FlipY = false;
				s2.transform.DOMoveY(211f, 0f);
			}
			else
			{
				l2.SetSprite("roja");
				s2.FlipY = true;
				s2.transform.DOMoveY(146f, 0f);
			}
		}
		else if (source.name == "b3")
		{
			b3 = !b3;
			if (b3)
			{
				l3.SetSprite("verde");
				s3.FlipY = false;
				s3.transform.DOMoveY(211f, 0f);
			}
			else
			{
				l3.SetSprite("roja");
				s3.FlipY = true;
				s3.transform.DOMoveY(146f, 0f);
			}
		}
		else if (source.name == "b4")
		{
			b4 = !b4;
			if (b4)
			{
				l4.SetSprite("verde");
				s4.FlipY = false;
				s4.transform.DOMoveY(211f, 0f);
			}
			else
			{
				l4.SetSprite("roja");
				s4.FlipY = true;
				s4.transform.DOMoveY(146f, 0f);
			}
		}
		else if (source.name == "b5")
		{
			b5 = !b5;
			if (b5)
			{
				l5.SetSprite("verde");
				s5.FlipY = false;
				s5.transform.DOMoveY(211f, 0f);
			}
			else
			{
				l5.SetSprite("roja");
				s5.FlipY = true;
				s5.transform.DOMoveY(146f, 0f);
			}
		}
		else if (source.name == "b6")
		{
			b6 = !b6;
			if (b6)
			{
				l6.SetSprite("verde");
				s6.FlipY = false;
				s6.transform.DOMoveY(211f, 0f);
			}
			else
			{
				l6.SetSprite("roja");
				s6.FlipY = true;
				s6.transform.DOMoveY(146f, 0f);
			}
		}
		GetComponent<AudioSource>().Play();
		StartCoroutine(CheckSolution());
	}

	private IEnumerator CheckSolution()
	{
		if (!b1 && !b2 && b3 && !b4 && b5 && b6 && gc.pista5)
		{
			gc.puzleDormitorio2 = true;
			gc.SaveGameStatus();
			l1.GetComponent<AudioSource>().Play();
			Alphas();
			yield return new WaitForSeconds(0.5f);
			tr.sceneToChange = "Dormitorio2";
			tr.fadedNow = true;
		}
	}

	private void Alphas()
	{
		if (gc.puzleDormitorio2)
		{
			on.color = Color.white;
			luzdeco1.color = Color.white;
			luzdeco2.color = Color.white;
		}
		else
		{
			on.color = Color.clear;
			luzdeco1.color = Color.clear;
			luzdeco2.color = Color.clear;
		}
	}
}
