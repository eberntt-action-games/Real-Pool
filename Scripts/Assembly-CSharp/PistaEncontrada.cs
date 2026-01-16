using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class PistaEncontrada : MonoBehaviour
{
	private GameController gc;

	private GameObject botonLibro;

	private TextMeshPro texto;

	public AnimationCurve acAlpha;

	public float time = 2f;

	private void Start()
	{
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
		if (botonLibro == null)
		{
			botonLibro = GameObject.Find("BotonLibro");
		}
		if (texto == null)
		{
			texto = GameObject.Find("TextPista").GetComponent<TextMeshPro>();
		}
		texto.color = Color.clear;
	}

	private void cogerPista()
	{
		if (!gc.pista1)
		{
			GetComponent<AudioSource>().Play();
			botonLibro.transform.DOShakeRotation(2f, new Vector3(0f, 0f, 13f), 15, 40f);
			gc.nombrePistas.Add("Pista_cuadro_estaciones");
			gc.pistasEncontradas++;
			gc.pista1 = true;
			texto.color = Color.white;
			StartCoroutine(AlphaTextos());
			gc.PistaReciente = true;
			gc.SaveGameStatus();
		}
	}

	private void cogerPista2()
	{
		if (!gc.pista2)
		{
			GetComponent<AudioSource>().Play();
			botonLibro.transform.DOShakeRotation(2f, new Vector3(0f, 0f, 13f), 15, 40f);
			gc.nombrePistas.Add("Pista_foto_vater");
			gc.pistasEncontradas++;
			gc.pista2 = true;
			texto.color = Color.white;
			StartCoroutine(AlphaTextos());
			gc.PistaReciente = true;
			gc.SaveGameStatus();
		}
	}

	private void cogerPista3()
	{
		if (!gc.pista3 && gc.puzleEstacionesResuelto)
		{
			GetComponent<AudioSource>().Play();
			botonLibro.transform.DOShakeRotation(2f, new Vector3(0f, 0f, 13f), 15, 40f);
			gc.nombrePistas.Add("Pista_codigo_puerta_biblioteca");
			gc.pistasEncontradas++;
			gc.pista3 = true;
			texto.color = Color.white;
			StartCoroutine(AlphaTextos());
			gc.PistaReciente = true;
			gc.SaveGameStatus();
		}
	}

	private void cogerPista4()
	{
		if (!gc.pista4)
		{
			GetComponent<AudioSource>().Play();
			botonLibro.transform.DOShakeRotation(2f, new Vector3(0f, 0f, 13f), 15, 40f);
			gc.nombrePistas.Add("Pista_palancas_television");
			gc.pistasEncontradas++;
			gc.pista4 = true;
			texto.color = Color.white;
			StartCoroutine(AlphaTextos());
			gc.PistaReciente = true;
			gc.SaveGameStatus();
		}
	}

	public void cogerPista5()
	{
		if (!gc.pista5)
		{
			GetComponent<AudioSource>().Play();
			botonLibro.transform.DOShakeRotation(2f, new Vector3(0f, 0f, 13f), 15, 40f);
			gc.nombrePistas.Add("Pista_puzle_dormitorio_2");
			gc.pistasEncontradas++;
			gc.pista5 = true;
			texto.color = Color.white;
			StartCoroutine(AlphaTextos());
			gc.PistaReciente = true;
			gc.SaveGameStatus();
		}
	}

	public void cogerPista6()
	{
		if (!gc.pista6)
		{
			GetComponent<AudioSource>().Play();
			botonLibro.transform.DOShakeRotation(2f, new Vector3(0f, 0f, 13f), 15, 40f);
			gc.nombrePistas.Add("Pista-arqueros");
			gc.pistasEncontradas++;
			gc.pista6 = true;
			texto.color = Color.white;
			StartCoroutine(AlphaTextos());
			gc.PistaReciente = true;
			gc.SaveGameStatus();
		}
	}

	public void cogerPista7()
	{
		if (!gc.pista7)
		{
			GetComponent<AudioSource>().Play();
			botonLibro.transform.DOShakeRotation(2f, new Vector3(0f, 0f, 13f), 15, 40f);
			gc.nombrePistas.Add("Pista_medallones_colores");
			gc.pistasEncontradas++;
			gc.pista7 = true;
			texto.color = Color.white;
			StartCoroutine(AlphaTextos());
			gc.PistaReciente = true;
			gc.SaveGameStatus();
		}
	}

	public void CogerPista8()
	{
		if (!gc.pista8)
		{
			GetComponent<AudioSource>().Play();
			botonLibro.transform.DOShakeRotation(2f, new Vector3(0f, 0f, 13f), 15, 40f);
			gc.nombrePistas.Add("Pista-peso-balanza");
			gc.pistasEncontradas++;
			gc.pista8 = true;
			texto.color = Color.white;
			StartCoroutine(AlphaTextos());
			gc.PistaReciente = true;
			gc.SaveGameStatus();
		}
	}

	private IEnumerator AlphaTextos()
	{
		float timer = 0f;
		float evalAlpha = 0f;
		while (timer <= time)
		{
			evalAlpha = 1f - acAlpha.Evaluate(timer / time);
			Color color = texto.color;
			color.a = evalAlpha;
			texto.color = color;
			timer += Time.deltaTime;
			yield return null;
		}
	}
}
