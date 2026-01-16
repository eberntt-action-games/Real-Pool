using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

public class JapaneseIntro : MonoBehaviour
{
	private Text text;

	private void Start()
	{
		text = GetComponent<Text>();
		if (LocalizationManager.CurrentLanguage.Contains("Japanese"))
		{
			text.fontSize = 25;
			text.lineSpacing = 1f;
		}
		else
		{
			text.fontSize = 35;
			text.lineSpacing = 0.5f;
		}
	}
}
