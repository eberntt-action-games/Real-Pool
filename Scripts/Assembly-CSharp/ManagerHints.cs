using System.Collections.Generic;
using UnityEngine;

public class ManagerHints : MonoBehaviour
{
	public List<Sprite> hintSprite = new List<Sprite>();

	public int pistasEncontradas;

	public int CurrentSelected;

	private static ManagerHints bookController;

	public SpriteRenderer CurrentItem;

	public tk2dSprite botonDerecha;

	public tk2dSprite botoizquierda;

	private GameController gc;

	private void OnEnable()
	{
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
		pistasEncontradas = gc.nombrePistas.Count;
		if (pistasEncontradas == 1 || pistasEncontradas == 0)
		{
			botonDerecha.color = new Color(1f, 1f, 1f, 0.5f);
			botoizquierda.color = new Color(1f, 1f, 1f, 0.5f);
		}
		LoadBook();
		if (PlayerPrefs.HasKey("current"))
		{
			CurrentSelected = PlayerPrefs.GetInt("current");
		}
		if (gc.PistaReciente)
		{
			CurrentSelected = gc.pistasEncontradas;
			PlayerPrefs.SetInt("current", CurrentSelected);
		}
		AlphaButtons();
	}

	private void Update()
	{
		CurrentItem.sprite = hintSprite[CurrentSelected];
	}

	public void SelectObject()
	{
		if (CurrentSelected != gc.pistasEncontradas)
		{
			CurrentSelected++;
			PlayerPrefs.SetInt("current", CurrentSelected);
			AlphaButtons();
		}
	}

	public void atrasPista()
	{
		if (CurrentSelected != 1 && gc.pistasEncontradas != 0)
		{
			CurrentSelected--;
			PlayerPrefs.SetInt("current", CurrentSelected);
			AlphaButtons();
		}
	}

	private void AlphaButtons()
	{
		if (gc.pistasEncontradas != 0)
		{
			if (CurrentSelected == 1)
			{
				botoizquierda.color = new Color(1f, 1f, 1f, 0.5f);
			}
			else
			{
				botoizquierda.color = new Color(1f, 1f, 1f, 1f);
			}
			if (CurrentSelected == gc.pistasEncontradas)
			{
				botonDerecha.color = new Color(1f, 1f, 1f, 0.5f);
			}
			else
			{
				botonDerecha.color = new Color(1f, 1f, 1f, 1f);
			}
		}
		else
		{
			botoizquierda.color = new Color(1f, 1f, 1f, 0.5f);
			botonDerecha.color = new Color(1f, 1f, 1f, 0.5f);
		}
	}

	public void LoadBook()
	{
		foreach (string nombrePista in gc.nombrePistas)
		{
			hintSprite.Add(Resources.Load<Sprite>(nombrePista));
		}
		pistasEncontradas = gc.nombrePistas.Count;
	}
}
