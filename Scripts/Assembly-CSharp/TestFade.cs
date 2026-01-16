using UnityEngine;

public class TestFade : MonoBehaviour
{
	public float fadeSpeed = 1.5f;

	public bool sceneStarting = true;

	public bool fadedNow = true;

	public bool faded;

	public bool ahora;

	private void Awake()
	{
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
		base.gameObject.GetComponent<SpriteRenderer>().color = Color.Lerp(base.gameObject.GetComponent<SpriteRenderer>().color, Color.clear, fadeSpeed * Time.deltaTime);
	}

	private void FadeToBlack()
	{
		base.gameObject.GetComponent<SpriteRenderer>().color = Color.Lerp(base.gameObject.GetComponent<SpriteRenderer>().color, Color.black, fadeSpeed * Time.deltaTime);
	}

	private void StartScene()
	{
		FadeToClear();
		if (base.gameObject.GetComponent<SpriteRenderer>().color.a == 0f)
		{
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
		base.gameObject.GetComponent<SpriteRenderer>().enabled = true;
		FadeToBlack();
		if (base.gameObject.GetComponent<SpriteRenderer>().color.a >= 0.99f)
		{
			base.gameObject.GetComponent<BoxCollider2D>().enabled = true;
			FadeIn();
		}
	}

	private void FadeIn()
	{
		sceneStarting = true;
	}

	public void FadeOut()
	{
		fadedNow = true;
	}
}
