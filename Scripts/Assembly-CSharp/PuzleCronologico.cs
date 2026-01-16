using System.Collections;
using UnityEngine;

public class PuzleCronologico : MonoBehaviour
{
	private Transition tr;

	private GameController gc;

	private InventoryController iv;

	private TextController hintcontroller;

	private GameObject selected;

	public bool hasSeleted;

	public retratosPOS[] parejas;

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
		Alphas();
	}

	private void ControlPuzle(tk2dUIItem source)
	{
		if (!hasSeleted)
		{
			selected = source.gameObject;
			selected.transform.GetChild(0).gameObject.SetActive(true);
			hasSeleted = true;
		}
		else
		{
			Vector3 position = selected.transform.position;
			int mypos = source.GetComponent<retratosPOS>().mypos;
			source.GetComponent<retratosPOS>().mypos = selected.GetComponent<retratosPOS>().mypos;
			selected.GetComponent<retratosPOS>().mypos = mypos;
			selected.transform.GetChild(0).gameObject.SetActive(false);
			selected.transform.position = source.transform.position;
			source.transform.position = position;
			selected = null;
			hasSeleted = false;
		}
		CheckSolution();
	}

	private void CheckSolution()
	{
		retratosPOS[] array = parejas;
		foreach (retratosPOS retratosPOS2 in array)
		{
			if ((retratosPOS2.gameObject.name == "f1" && retratosPOS2.mypos != 2) || (retratosPOS2.gameObject.name == "f2" && retratosPOS2.mypos != 4) || (retratosPOS2.gameObject.name == "f3" && retratosPOS2.mypos != 0) || (retratosPOS2.gameObject.name == "f4" && retratosPOS2.mypos != 5) || (retratosPOS2.gameObject.name == "f5" && retratosPOS2.mypos != 1) || (retratosPOS2.gameObject.name == "f6" && retratosPOS2.mypos != 3))
			{
				return;
			}
		}
		gc.puzleCronologico = true;
		gc.SaveGameStatus();
		StartCoroutine(change());
		Alphas();
		Debug.Log("Puzle Resuelto");
	}

	private IEnumerator change()
	{
		yield return new WaitForSeconds(1f);
		GetComponent<AudioSource>().Play();
		tr.sceneToChange = "Pintura";
		tr.fadedNow = true;
	}

	private void Alphas()
	{
	}
}
