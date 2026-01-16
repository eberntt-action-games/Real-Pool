using UnityEngine;

public class Intro3 : MonoBehaviour
{
	public string scene;

	private Transition tr;

	private GameController gc;

	private void Start()
	{
		if (tr == null)
		{
			tr = GameObject.FindGameObjectWithTag("Fader").GetComponent<Transition>();
		}
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
	}

	public void ChangeScene()
	{
		gc.historia = true;
		gc.SaveGameStatus();
		tr.sceneToChange = scene;
		tr.fadedNow = true;
	}
}
