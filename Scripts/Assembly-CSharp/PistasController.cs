using UnityEngine;

public class PistasController : MonoBehaviour
{
	private GameController gc;

	public tk2dTextMesh textos;

	public bool pistasAbiertas;

	public int pistas;

	private void Start()
	{
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
		MostrarPista();
	}

	private void MostrarPista()
	{
		if (pistasAbiertas)
		{
		}
	}

	private void QuePistaMostrar()
	{
	}

	private void Desbloquear()
	{
		pistasAbiertas = true;
		QuePistaMostrar();
		MostrarPista();
	}
}
