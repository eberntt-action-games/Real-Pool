using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CloseGuide : MonoBehaviour
{
	private GameController gc;

	public string keyname;

	private Transition tr;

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

	private void Close()
	{
		if (keyname == "Guide1")
		{
			gc.Guide1 = true;
		}
		if (keyname == "Guide2")
		{
			gc.Guide2 = true;
		}
		if (keyname == "Guide3")
		{
			gc.Guide3 = true;
		}
		if (keyname == "Guide5")
		{
			gc.Guide5 = true;
		}
		if (keyname == "Guide4")
		{
			if (!gc.Guide4)
			{
				gc.Guide4 = true;
			}
			else
			{
				tr.sceneToChange = "final1";
				tr.fadedNow = true;
			}
		}
		gc.SaveGameStatus();
		GuiaController.CloseGuide();
	}

	private IEnumerator Change()
	{
		yield return new WaitForSeconds(1f);
		SceneManager.LoadScene("finalparteuno");
	}
}
