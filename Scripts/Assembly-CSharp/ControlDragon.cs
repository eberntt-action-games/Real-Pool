using System.Collections;
using DG.Tweening;
using UnityEngine;

public class ControlDragon : MonoBehaviour
{
	private Transition tr;

	private GameController gc;

	private InventoryController iv;

	private TextController hintcontroller;

	public bool canMove;

	public Transform rotator;

	public Vector3[] startPos;

	public Vector3[] finalPos;

	public GameObject[] piezas;

	public int rotatorPos;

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
		piezas = GameObject.FindGameObjectsWithTag("pieces");
		if (hintcontroller == null)
		{
			hintcontroller = GameObject.FindGameObjectWithTag("Pergamino").GetComponent<TextController>();
		}
	}

	private void ControlRotator(tk2dUIItem source)
	{
		if (gc.puertaDespacho)
		{
			return;
		}
		if (!canMove)
		{
			DragonPiezas component = source.GetComponent<DragonPiezas>();
			GameObject[] array = piezas;
			foreach (GameObject gameObject in array)
			{
				if ((component.colocada && component.mypos == gameObject.GetComponent<DragonPiezas>().mypos && !gameObject.GetComponent<DragonPiezas>().colocada) || (!component.colocada && component.mypos == gameObject.GetComponent<DragonPiezas>().mypos && gameObject.GetComponent<DragonPiezas>().colocada))
				{
					return;
				}
			}
			if (!source.GetComponentInParent<DragonPiezas>().colocada)
			{
				canMove = true;
				source.GetComponent<DragonPiezas>().colocada = true;
				source.transform.DOMove(finalPos[source.GetComponent<DragonPiezas>().mypos], 0.3f).OnComplete(delegate
				{
					canMove = false;
				});
			}
			else
			{
				canMove = true;
				source.GetComponent<DragonPiezas>().colocada = false;
				source.transform.DOMove(startPos[source.GetComponent<DragonPiezas>().mypos], 0.3f).OnComplete(delegate
				{
					canMove = false;
				});
			}
			CheckSolution();
		}
		Debug.Log("He tocado: " + source.name);
	}

	private void ControlLeft()
	{
		if (gc.puertaDespacho || canMove)
		{
			return;
		}
		GameObject[] array = piezas;
		foreach (GameObject gameObject in array)
		{
			if (gameObject.GetComponent<DragonPiezas>().colocada)
			{
				gameObject.transform.SetParent(rotator);
			}
		}
		canMove = true;
		float z = rotator.transform.rotation.eulerAngles.z - 45f;
		rotator.transform.DORotate(new Vector3(0f, 0f, z), 0.5f).SetEase(Ease.Linear).OnComplete(Reset);
		rotatorPos++;
		if (rotatorPos == 8)
		{
			rotatorPos = 0;
		}
	}

	private void ControlRight()
	{
		if (gc.puertaDespacho || canMove)
		{
			return;
		}
		GameObject[] array = piezas;
		foreach (GameObject gameObject in array)
		{
			if (gameObject.GetComponent<DragonPiezas>().colocada)
			{
				gameObject.transform.SetParent(rotator);
			}
		}
		canMove = true;
		float z = rotator.transform.rotation.eulerAngles.z + 45f;
		rotator.transform.DORotate(new Vector3(0f, 0f, z), 0.5f).SetEase(Ease.Linear).OnComplete(Reset);
		rotatorPos--;
		if (rotatorPos < 0)
		{
			rotatorPos = 7;
		}
	}

	private void Reset()
	{
		CheckSolution();
		canMove = false;
		GameObject[] array = piezas;
		foreach (GameObject gameObject in array)
		{
			gameObject.transform.SetParent(null);
		}
	}

	private void CheckSolution()
	{
		GameObject[] array = piezas;
		foreach (GameObject gameObject in array)
		{
			if (!gameObject.GetComponent<DragonPiezas>().colocada)
			{
				return;
			}
		}
		GameObject[] array2 = piezas;
		foreach (GameObject gameObject2 in array2)
		{
			if ((gameObject2.name == "0" && gameObject2.GetComponent<DragonPiezas>().mypos != 10) || (gameObject2.name == "1" && gameObject2.GetComponent<DragonPiezas>().mypos != 7) || (gameObject2.name == "2" && gameObject2.GetComponent<DragonPiezas>().mypos != 12) || (gameObject2.name == "3" && gameObject2.GetComponent<DragonPiezas>().mypos != 3) || (gameObject2.name == "4" && gameObject2.GetComponent<DragonPiezas>().mypos != 14) || (gameObject2.name == "5" && gameObject2.GetComponent<DragonPiezas>().mypos != 11) || (gameObject2.name == "6" && gameObject2.GetComponent<DragonPiezas>().mypos != 6) || (gameObject2.name == "7" && gameObject2.GetComponent<DragonPiezas>().mypos != 1) || (gameObject2.name == "8" && gameObject2.GetComponent<DragonPiezas>().mypos != 8) || (gameObject2.name == "9" && gameObject2.GetComponent<DragonPiezas>().mypos != 13) || (gameObject2.name == "10" && gameObject2.GetComponent<DragonPiezas>().mypos != 0) || (gameObject2.name == "11" && gameObject2.GetComponent<DragonPiezas>().mypos != 5) || (gameObject2.name == "12" && gameObject2.GetComponent<DragonPiezas>().mypos != 2) || (gameObject2.name == "13" && gameObject2.GetComponent<DragonPiezas>().mypos != 9) || (gameObject2.name == "14" && gameObject2.GetComponent<DragonPiezas>().mypos != 4) || (gameObject2.name == "15" && gameObject2.GetComponent<DragonPiezas>().mypos != 15))
			{
				return;
			}
		}
		StartCoroutine(Change());
	}

	private IEnumerator Change()
	{
		gc.puertaDespacho = true;
		GetComponent<AudioSource>().Play();
		gc.SaveGameStatus();
		yield return new WaitForSeconds(1f);
		tr.sceneToChange = "Biblioteca";
		tr.fadedNow = true;
	}
}
