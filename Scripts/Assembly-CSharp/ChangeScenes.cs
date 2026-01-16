using UnityEngine;

public class ChangeScenes : MonoBehaviour
{
	public string scene;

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
		tr.sceneToChange = scene;
		tr.fadedNow = true;
	}
}
