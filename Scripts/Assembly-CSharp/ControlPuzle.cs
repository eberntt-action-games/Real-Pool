using System.Collections;
using DG.Tweening;
using UnityEngine;

public class ControlPuzle : MonoBehaviour
{
	private Transition tr;

	private GameController gc;

	private InventoryController iv;

	private TextController hintcontroller;

	public GameObject space;

	private bool canMove;

	public bool p1;

	public bool p2;

	public bool p3;

	public bool p4;

	public bool p5;

	public bool p6;

	public bool p7;

	public bool p8;

	public GameObject gp1;

	public GameObject gp2;

	public GameObject gp3;

	public GameObject gp4;

	public GameObject gp5;

	public GameObject gp6;

	public GameObject gp7;

	public GameObject gp8;

	private void Start()
	{
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
		iv = InventoryController._instance;
		if (tr == null)
		{
			tr = GameObject.FindGameObjectWithTag("Fader").GetComponent<Transition>();
		}
		if (hintcontroller == null)
		{
			hintcontroller = GameObject.FindGameObjectWithTag("Pergamino").GetComponent<TextController>();
		}
	}

	public void ControlPieza(tk2dUIItem source)
	{
		float num = Vector3.Distance(space.transform.position, source.transform.position);
		if (num < 320f)
		{
			if (!canMove && !gc.puzleExclavos)
			{
				canMove = true;
				Vector3 position = source.transform.position;
				source.transform.DOMove(space.transform.position, 0.3f).OnComplete(CheckandReset);
				space.transform.position = position;
				StartCoroutine(CheckSolution());
			}
			Debug.Log(source.name + "distance from space: " + num);
		}
		else
		{
			Debug.Log(source.name + "No se puede mover, la distancia es " + num);
		}
	}

	private void CheckandReset()
	{
		canMove = false;
		StartCoroutine(CheckSolution());
	}

	private IEnumerator CheckSolution()
	{
		if (gp1.transform.position.x == 309f && gp1.transform.position.y == 49f)
		{
			p1 = true;
		}
		else
		{
			p1 = false;
		}
		if (gp2.transform.position.x == 3f && gp2.transform.position.y == 355f)
		{
			p2 = true;
		}
		else
		{
			p2 = false;
		}
		if (gp3.transform.position.x == 3f && gp3.transform.position.y <= -262f && gp3.transform.position.y >= -263f)
		{
			p3 = true;
		}
		else
		{
			p3 = false;
		}
		if (gp4.transform.position.x == -304f && gp4.transform.position.y == 49f)
		{
			p4 = true;
		}
		else
		{
			p4 = false;
		}
		if (gp5.transform.position.x == 309f && gp5.transform.position.y == 355f)
		{
			p5 = true;
		}
		else
		{
			p5 = false;
		}
		if (gp6.transform.position.x == -304f && gp6.transform.position.y == 355f)
		{
			p6 = true;
		}
		else
		{
			p6 = false;
		}
		if (gp7.transform.position.x == -304f && gp7.transform.position.y <= -262f && gp7.transform.position.y >= -263f)
		{
			p7 = true;
		}
		else
		{
			p7 = false;
		}
		if (gp8.transform.position.x == 3f && gp8.transform.position.y == 49f)
		{
			p8 = true;
		}
		else
		{
			p8 = false;
		}
		if (p1 && p2 && p3 && p4 && p5 && p6 && p7 && p8)
		{
			gc.puzleExclavos = true;
			gc.SaveGameStatus();
			yield return new WaitForSeconds(1f);
			tr.sceneToChange = "DormDchaExclavos";
			tr.fadedNow = true;
		}
	}
}
