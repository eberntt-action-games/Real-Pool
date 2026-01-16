using System.Collections;
using DG.Tweening;
using UnityEngine;

public class PuzleCajaFuerte : MonoBehaviour
{
	private GameController gc;

	private InventoryController iv;

	private TextController hintcontroller;

	private Transition tr;

	public Transform space;

	public GameObject greencircle;

	public GameObject purplecircle;

	public GameObject bluecircle;

	public Piecedata[] lilas;

	public Piecedata[] verdes;

	public Piecedata[] azules;

	private bool canMove;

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
	}

	private void ControlPuzle(tk2dUIItem source)
	{
		if (source.tag == "circulos" && !canMove)
		{
			canMove = true;
			float z = source.transform.rotation.eulerAngles.z - 45f;
			source.transform.DORotate(new Vector3(0f, 0f, z), 0.5f).SetEase(Ease.Linear).OnComplete(delegate
			{
				canMove = false;
			});
		}
		else
		{
			if (!(source.tag == "pieces") || canMove)
			{
				return;
			}
			float num = Vector3.Distance(space.transform.position, source.transform.position);
			Debug.Log("Distancia: " + num + " " + source.name);
			if ((num > 120f && num < 150f) || (num > 200f && num < 230f))
			{
				int mypos = source.GetComponent<Piecedata>().mypos;
				source.GetComponent<Piecedata>().mypos = space.GetComponent<Piecedata>().mypos;
				space.GetComponent<Piecedata>().mypos = mypos;
				canMove = true;
				Vector3 position = source.transform.position;
				source.transform.DOMove(space.transform.position, 0.3f).OnComplete(ComprobarSolucion);
				space.transform.position = position;
				switch (space.GetComponent<Piecedata>().mypos)
				{
				case 0:
					space.transform.SetParent(bluecircle.transform);
					break;
				case 1:
					space.transform.SetParent(purplecircle.transform);
					break;
				case 2:
					space.transform.SetParent(greencircle.transform);
					break;
				case 3:
					space.transform.SetParent(null);
					break;
				}
				switch (source.GetComponent<Piecedata>().mypos)
				{
				case 0:
					source.transform.SetParent(bluecircle.transform);
					break;
				case 1:
					source.transform.SetParent(purplecircle.transform);
					break;
				case 2:
					source.transform.SetParent(greencircle.transform);
					break;
				case 3:
					source.transform.SetParent(null);
					break;
				}
			}
		}
	}

	private void ComprobarSolucion()
	{
		canMove = false;
		CheckSolution();
	}

	private void CheckSolution()
	{
		Piecedata[] array = azules;
		foreach (Piecedata piecedata in array)
		{
			if (piecedata.mypos != 0)
			{
				return;
			}
		}
		Piecedata[] array2 = lilas;
		foreach (Piecedata piecedata2 in array2)
		{
			if (piecedata2.mypos != 1)
			{
				return;
			}
		}
		Piecedata[] array3 = verdes;
		foreach (Piecedata piecedata3 in array3)
		{
			if (piecedata3.mypos != 2)
			{
				return;
			}
		}
		if (space.GetComponent<Piecedata>().mypos == 3)
		{
			StartCoroutine(dispatchAudio());
			gc.cajafuerte = true;
			GetComponent<AudioSource>().Play();
			gc.SaveGameStatus();
			Debug.Log("Puzle Resuelto");
		}
	}

	private IEnumerator dispatchAudio()
	{
		yield return new WaitForSeconds(1f);
		tr.sceneToChange = "Dormitorio1";
		tr.fadedNow = true;
	}
}
