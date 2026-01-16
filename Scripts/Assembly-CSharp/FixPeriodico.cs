using I2.Loc;
using UnityEngine;

public class FixPeriodico : MonoBehaviour
{
	private void Start()
	{
		if (LocalizationManager.CurrentLanguage.Contains("English"))
		{
			base.gameObject.transform.GetChild(0).gameObject.SetActive(false);
		}
	}
}
