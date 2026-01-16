using UnityEngine;

public class DestroyBook : MonoBehaviour
{
	private GameController gc;

	private void OnEnable()
	{
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
	}

	private void close()
	{
		gc.PistaReciente = false;
		gc.SaveGameStatus();
		Object.Destroy(base.gameObject);
	}
}
