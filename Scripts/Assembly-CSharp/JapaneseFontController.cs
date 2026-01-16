using I2.Loc;
using TMPro;
using UnityEngine;

public class JapaneseFontController : MonoBehaviour
{
	private TextMeshPro text;

	private float currentSize;

	private void OnEnable()
	{
		text = GetComponent<TextMeshPro>();
		currentSize = text.fontSize;
		changeFont();
		LocalizationManager.OnLocalizeEvent += changeFont;
	}

	private void OnDisable()
	{
		LocalizationManager.OnLocalizeEvent -= changeFont;
	}

	public void changeFont()
	{
		if (LocalizationManager.CurrentLanguage.Contains("Japanese"))
		{
			TMP_FontAsset font = Resources.Load<TMP_FontAsset>("ja SDF2");
			text.font = font;
			text.fontSize = currentSize - currentSize * 0.3f;
			text.lineSpacing = 15f;
		}
		else
		{
			TMP_FontAsset font2 = Resources.Load<TMP_FontAsset>("Gabriola SDF2");
			text.font = font2;
			text.fontSize = currentSize;
			text.lineSpacing = -25f;
		}
	}
}
