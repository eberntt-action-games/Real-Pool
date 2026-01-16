using DG.Tweening;
using UnityEngine;

public class PuzleParejas : MonoBehaviour
{
	private GameController gc;

	private InventoryController iv;

	private Transition tr;

	private TextController hintcontroller;

	private GameObject[] pieces;

	private GameObject selected;

	public GameObject button;

	public bool hasSeleted;

	public dataparejas[] parejas;

	public tk2dSprite compuerta;

	public tk2dSprite medallonazul;

	public tk2dSprite fichas;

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
		pieces = GameObject.FindGameObjectsWithTag("parejas");
		Alphas();
	}

	private void ControlPuzle(tk2dUIItem source)
	{
		if (!gc.puzleParejas)
		{
			if (!hasSeleted)
			{
				selected = source.gameObject;
				tk2dSprite component = source.transform.GetChild(0).GetComponent<tk2dSprite>();
				component.color = Color.white;
				hasSeleted = true;
			}
			else
			{
				Vector3 position = selected.transform.position;
				tk2dSprite component2 = selected.transform.GetChild(0).GetComponent<tk2dSprite>();
				int mypos = source.GetComponent<dataparejas>().mypos;
				source.GetComponent<dataparejas>().mypos = selected.GetComponent<dataparejas>().mypos;
				selected.GetComponent<dataparejas>().mypos = mypos;
				component2.color = Color.clear;
				selected.transform.position = source.transform.position;
				source.transform.position = position;
				selected = null;
				hasSeleted = false;
			}
			CheckSolution();
		}
	}

	private void Pulsador()
	{
		if (selected != null && !gc.puzleParejas)
		{
			float z = selected.transform.rotation.eulerAngles.z - 180f;
			selected.transform.DORotate(new Vector3(0f, 0f, z), 0f).SetEase(Ease.Linear);
			if (selected.GetComponent<dataparejas>().myrot == 0)
			{
				selected.GetComponent<dataparejas>().myrot = 1;
			}
			else if (selected.GetComponent<dataparejas>().myrot == 1)
			{
				selected.GetComponent<dataparejas>().myrot = 0;
			}
			CheckSolution();
		}
	}

	private void CheckSolution()
	{
		dataparejas[] array = parejas;
		foreach (dataparejas dataparejas2 in array)
		{
			if (dataparejas2.myrot != 0)
			{
				return;
			}
		}
		dataparejas[] array2 = parejas;
		foreach (dataparejas dataparejas3 in array2)
		{
			if ((dataparejas3.gameObject.name == "Pieza1" && dataparejas3.mypos != 1) || (dataparejas3.gameObject.name == "Pieza2" && dataparejas3.mypos != 2) || (dataparejas3.gameObject.name == "Pieza3" && dataparejas3.mypos != 3) || (dataparejas3.gameObject.name == "Pieza4" && dataparejas3.mypos != 4) || (dataparejas3.gameObject.name == "Pieza5" && dataparejas3.mypos != 5) || (dataparejas3.gameObject.name == "Pieza6" && dataparejas3.mypos != 6) || (dataparejas3.gameObject.name == "Pieza7" && dataparejas3.mypos != 7) || (dataparejas3.gameObject.name == "Pieza8" && dataparejas3.mypos != 8))
			{
				return;
			}
		}
		gc.puzleParejas = true;
		GetComponent<AudioSource>().Play();
		gc.SaveGameStatus();
		button.SetActive(false);
		Alphas();
		Debug.Log("Puzle Resuelto");
	}

	private void CogerMedallonAzul()
	{
		if (!gc.medallonazul && gc.puzleParejas)
		{
			iv.AddItems(medallonazul.gameObject);
			medallonazul.GetComponent<AudioSource>().Play();
			gc.medallonazul = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void CogerFichas()
	{
		if (!gc.fichas && gc.puzleParejas)
		{
			iv.AddItems(fichas.gameObject);
			fichas.GetComponent<AudioSource>().Play();
			gc.fichas = true;
			gc.SaveGameStatus();
			Alphas();
		}
	}

	private void Alphas()
	{
		if (gc.puzleParejas)
		{
			compuerta.color = Color.white;
			button.SetActive(false);
			if (gc.medallonazul)
			{
				medallonazul.color = Color.clear;
			}
			else
			{
				medallonazul.color = Color.white;
			}
			if (gc.fichas)
			{
				fichas.color = Color.clear;
			}
			else
			{
				fichas.color = Color.white;
			}
		}
		else
		{
			compuerta.color = Color.clear;
			fichas.color = Color.clear;
			medallonazul.color = Color.clear;
			button.SetActive(true);
		}
	}
}
