using UnityEngine;

public class BotonLibro : MonoBehaviour
{
	public GameObject libro;

	private void VerPistas()
	{
		GameController component = GameObject.Find("GameController").GetComponent<GameController>();
		Object.Instantiate(libro, Vector3.zero, Quaternion.identity);
	}
}
