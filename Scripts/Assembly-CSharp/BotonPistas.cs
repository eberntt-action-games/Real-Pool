using UnityEngine;

public class BotonPistas : MonoBehaviour
{
	private void VerPistas()
	{
		GameController component = GameObject.Find("GameController").GetComponent<GameController>();
		Application.LoadLevel("pistas");
	}
}
