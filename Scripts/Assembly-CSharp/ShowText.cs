using I2.Loc;
using UnityEngine;

public class ShowText : MonoBehaviour
{
	public string key;

	private TextController hintController;

	private void Awake()
	{
		if (hintController == null)
		{
			hintController = GameObject.FindGameObjectWithTag("Pergamino").GetComponent<TextController>();
		}
	}

	private void showText()
	{
		hintController.ShowHints(LocalizationManager.GetTermTranslation(key));
	}
}
