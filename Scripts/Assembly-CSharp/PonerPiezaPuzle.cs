using DG.Tweening;
using I2.Loc;
using UnityEngine;

public class PonerPiezaPuzle : MonoBehaviour
{
	private GameController gc;

	private InventoryController iv;

	private Transition tr;

	private TextController hintcontroller;

	public Transform rotator;

	public tk2dSprite fichas;

	private GameObject selectedFicha;

	private GameObject ficha1;

	private GameObject ficha2;

	public bool move;

	private GameObject[] monedas;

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
		monedas = GameObject.FindGameObjectsWithTag("monedas");
		Alphas();
	}

	private void ControlPuzle(tk2dUIItem source)
	{
		if (!move)
		{
			if (gc.fichasusadas)
			{
				move = true;
				int mypos = source.GetComponent<Fichasdata>().mypos;
				int num = mypos;
				selectedFicha = source.gameObject;
				selectedFicha.GetComponent<FixRotation>().rotate = true;
				int num2 = (mypos + 1) % 8;
				int num3 = (mypos + 2) % 8;
				ficha1 = GameObject.Find("ficha" + num2);
				ficha2 = GameObject.Find("ficha" + num3);
				selectedFicha.GetComponent<FixRotation>().rotate = true;
				ficha1.GetComponent<FixRotation>().rotate = true;
				ficha2.GetComponent<FixRotation>().rotate = true;
				int mypos2 = ficha1.GetComponent<Fichasdata>().mypos;
				int mypos3 = ficha2.GetComponent<Fichasdata>().mypos;
				source.GetComponent<Fichasdata>().mypos = mypos3;
				ficha1.GetComponent<Fichasdata>().mypos = mypos;
				ficha2.GetComponent<Fichasdata>().mypos = mypos2;
				GameObject gameObject = GameObject.Find("p" + num);
				selectedFicha.transform.SetParent(gameObject.transform);
				selectedFicha.transform.localPosition = Vector3.zero;
				gameObject.GetComponent<DOTweenPath>().DOPlay();
				ficha1.transform.SetParent(rotator);
				ficha2.transform.SetParent(rotator);
				float z = rotator.transform.rotation.eulerAngles.z + 45f;
				rotator.transform.DORotate(new Vector3(0f, 0f, z), 0.5f).SetEase(Ease.Linear).OnComplete(Reset);
				Debug.Log("Quiero mover la ficha: " + num + " Desplazo la ficha: " + ficha1.name + " y la ficha: " + ficha2.name);
				source.name = "ficha" + mypos3;
				ficha1.name = "ficha" + mypos;
				ficha2.name = "ficha" + mypos2;
			}
			else
			{
				hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("puzleinc"));
			}
		}
	}

	private void CheckSolution()
	{
		GameObject[] array = monedas;
		foreach (GameObject gameObject in array)
		{
			if ((gameObject.GetComponent<tk2dSprite>().CurrentSprite.name == "ficha arbol" && gameObject.GetComponent<Fichasdata>().mypos != 0) || (gameObject.GetComponent<tk2dSprite>().CurrentSprite.name == "ficha sol" && gameObject.GetComponent<Fichasdata>().mypos != 1) || (gameObject.GetComponent<tk2dSprite>().CurrentSprite.name == "ficha sapo" && gameObject.GetComponent<Fichasdata>().mypos != 2) || (gameObject.GetComponent<tk2dSprite>().CurrentSprite.name == "ficha insecto" && gameObject.GetComponent<Fichasdata>().mypos != 3) || (gameObject.GetComponent<tk2dSprite>().CurrentSprite.name == "ficha reloj" && gameObject.GetComponent<Fichasdata>().mypos != 4) || (gameObject.GetComponent<tk2dSprite>().CurrentSprite.name == "ficha triciclo" && gameObject.GetComponent<Fichasdata>().mypos != 5) || (gameObject.GetComponent<tk2dSprite>().CurrentSprite.name == "ficha antifaz" && gameObject.GetComponent<Fichasdata>().mypos != 6) || (gameObject.GetComponent<tk2dSprite>().CurrentSprite.name == "ficha pajaro" && gameObject.GetComponent<Fichasdata>().mypos != 7))
			{
				return;
			}
		}
		gc.puertaDormitorio1 = true;
		gc.SaveGameStatus();
		fichas.GetComponent<AudioSource>().Play();
		tr.sceneToChange = "PasilloIzquierda";
		tr.fadedNow = true;
		Debug.Log("Puzle Resuelto");
	}

	public void CompletePath()
	{
		selectedFicha.transform.SetParent(null);
		selectedFicha.GetComponent<FixRotation>().rotate = false;
		ficha1.GetComponent<FixRotation>().rotate = false;
		ficha2.GetComponent<FixRotation>().rotate = false;
		selectedFicha = null;
		move = false;
		CheckSolution();
	}

	private void Reset()
	{
		ficha1.transform.SetParent(null);
		ficha2.transform.SetParent(null);
	}

	private void PonerFichas()
	{
		if (iv.items[iv.CurrentSelected].name == "fichas_inventario" && iv.activateHighLight && !gc.fichasusadas)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.fichasusadas = true;
			gc.SaveGameStatus();
			GetComponent<AudioSource>().Play();
			iv.SaveInventory();
			Alphas();
		}
		else if (iv.items[iv.CurrentSelected].name != "fichas_inventario" && iv.activateHighLight && !gc.fichasusadas)
		{
			GuiaController.ShowRamonHint();
		}
		else if (!gc.fichasusadas)
		{
			hintcontroller.ShowHints(LocalizationManager.GetTermTranslation("puzleinc"));
		}
	}

	private void Alphas()
	{
		if (gc.fichasusadas)
		{
			fichas.color = Color.white;
		}
		else
		{
			fichas.color = Color.clear;
		}
	}

	private void metodoNo(tk2dUIItem source)
	{
		int mypos = source.GetComponent<Fichasdata>().mypos;
		int num = mypos;
		int num2 = (mypos + 1) % 8;
		int num3 = (mypos + 2) % 8;
		ficha1 = GameObject.Find("ficha" + num2);
		ficha2 = GameObject.Find("ficha" + num3);
		int mypos2 = ficha1.GetComponent<Fichasdata>().mypos;
		int mypos3 = ficha2.GetComponent<Fichasdata>().mypos;
		DOTweenPath component = ficha1.GetComponent<DOTweenPath>();
		DOTweenPath component2 = ficha2.GetComponent<DOTweenPath>();
		DOTweenPath component3 = source.GetComponent<DOTweenPath>();
		source.GetComponent<Fichasdata>().mypos = mypos3;
		ficha1.GetComponent<Fichasdata>().mypos = mypos;
		ficha2.GetComponent<Fichasdata>().mypos = mypos2;
		ficha1.transform.SetParent(rotator);
		ficha2.transform.SetParent(rotator);
		float z = rotator.transform.rotation.eulerAngles.z + 40f;
		rotator.transform.DORotate(new Vector3(0f, 0f, z), 0.5f).SetEase(Ease.Linear).OnComplete(Reset);
		component3.DOPlay();
		source.GetComponent<DOTweenPath>().fullWps = component2.fullWps;
		source.GetComponent<DOTweenPath>().wps = component2.wps;
		source.GetComponent<DOTweenPath>().wpsDropdown = component2.wpsDropdown;
		ficha1.GetComponent<DOTweenPath>().fullWps = component3.fullWps;
		ficha1.GetComponent<DOTweenPath>().wps = component3.wps;
		ficha1.GetComponent<DOTweenPath>().wpsDropdown = component3.wpsDropdown;
		ficha2.GetComponent<DOTweenPath>().fullWps = component.fullWps;
		ficha2.GetComponent<DOTweenPath>().wps = component.wps;
		ficha2.GetComponent<DOTweenPath>().wpsDropdown = component.wpsDropdown;
		component3.DORestart();
		Debug.Log("Quiero mover la ficha: " + num + " Desplazo la ficha: " + ficha1.name + " y la ficha: " + ficha2.name);
	}
}
