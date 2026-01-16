using I2.Loc;
using TMPro;
using UnityEngine;

public static class GuiaController
{
	public static void ShowGuide(string hint)
	{
		Transform component = GameObject.Find("Personaje").gameObject.GetComponent<Transform>();
		component.localPosition = new Vector3(0f, 80f, -4f);
		TextMeshPro component2 = GameObject.Find("pista").GetComponent<TextMeshPro>();
		component2.text = hint;
	}

	public static void CloseGuide()
	{
		Transform component = GameObject.Find("Personaje").gameObject.GetComponent<Transform>();
		component.localPosition = new Vector3(0f, 2500f, -4f);
	}

	public static void ShowRamonHint()
	{
		TextController component = GameObject.FindGameObjectWithTag("Pergamino").GetComponent<TextController>();
		InventoryController component2 = GameObject.Find("InventarioMaster").GetComponent<InventoryController>();
		component2.activateHighLight = false;
		component2.Resplandor.enabled = false;
		switch (Random.Range(0, 3))
		{
		case 0:
			component.ShowHints(LocalizationManager.GetTermTranslation("rnd1"));
			break;
		case 1:
			component.ShowHints(LocalizationManager.GetTermTranslation("rn2"));
			break;
		case 2:
			component.ShowHints(LocalizationManager.GetTermTranslation("rnd3"));
			break;
		}
	}
}
