using UnityEngine;

public class CerrarPistas : MonoBehaviour
{
	private GameController gc;

	private void Awake()
	{
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
	}

	private void Cerrar()
	{
		Application.LoadLevel(gc.controlScenes);
	}
}
