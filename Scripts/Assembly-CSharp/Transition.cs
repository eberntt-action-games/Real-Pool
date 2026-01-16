using UnityEngine;

public class Transition : MonoBehaviour
{
	public float fadeSpeed = 1.5f;

	public bool sceneStarting = true;

	public bool fadedNow = true;

	public bool faded;

	public string sceneToChange;

	private void Awake()
	{
		GetComponent<SpriteRenderer>().transform.localScale = new Vector3(Screen.width + 30, Screen.height + 30, 0f);
	}

	private void Update()
	{
		if (sceneStarting)
		{
			StartScene();
		}
		if (fadedNow)
		{
			EndScene();
		}
	}

	private void FadeToClear()
	{
		GetComponent<SpriteRenderer>().color = Color.Lerp(GetComponent<SpriteRenderer>().color, Color.clear, fadeSpeed * Time.deltaTime);
	}

	private void FadeToBlack()
	{
		GetComponent<SpriteRenderer>().color = Color.Lerp(GetComponent<SpriteRenderer>().color, Color.black, fadeSpeed * Time.deltaTime);
	}

	private void StartScene()
	{
		FadeToClear();
		if (GetComponent<SpriteRenderer>().color.a <= 0.1f)
		{
			GetComponent<SpriteRenderer>().color = Color.clear;
			GetComponent<SpriteRenderer>().enabled = false;
			sceneStarting = false;
		}
		if (sceneStarting)
		{
			fadedNow = false;
			faded = false;
		}
	}

	public void EndScene()
	{
		GetComponent<SpriteRenderer>().enabled = true;
		FadeToBlack();
		if (GetComponent<SpriteRenderer>().color.a >= 0.99f)
		{
			Application.LoadLevel(sceneToChange);
		}
	}
}
