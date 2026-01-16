using UnityEngine;

public class FinalReset : MonoBehaviour
{
	private Transition tr;

	private GameController gc;

	private void Start()
	{
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
		if (tr == null)
		{
			tr = GameObject.FindGameObjectWithTag("Fader").GetComponent<Transition>();
		}
	}

	public void ChangeScene()
	{
		gc.resetFromFinal = true;
		tr.sceneToChange = "Menu";
		tr.fadedNow = true;
	}
}
