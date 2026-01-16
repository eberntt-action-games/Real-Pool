using UnityEngine;

public class PushItemController : MonoBehaviour
{
	private bool Cogido;

	public string textToShow;

	public bool UnitySprite;

	private TextController hintController;

	private void Start()
	{
		if (hintController == null)
		{
			hintController = GameObject.FindGameObjectWithTag("Pergamino").GetComponent<TextController>();
		}
	}

	public void PushItem()
	{
		if (!Cogido)
		{
			InventoryController._instance.AddItems(base.gameObject);
			GetComponent<AudioSource>().Play();
			if (UnitySprite)
			{
				base.gameObject.GetComponent<SpriteRenderer>().enabled = false;
			}
			else
			{
				base.gameObject.GetComponent<MeshRenderer>().enabled = false;
			}
			hintController.ShowHints(textToShow);
			Cogido = true;
		}
	}

	public void PlayVideo()
	{
	}
}
