using I2.Loc;
using UnityEngine;

public class ControlIzqEsclavo : MonoBehaviour
{
	private TextController hintController;

	private GameController gc;

	private InventoryController iv;

	private Transition tr;

	private void Start()
	{
		iv = InventoryController._instance;
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
		if (tr == null)
		{
			tr = GameObject.FindGameObjectWithTag("Fader").GetComponent<Transition>();
		}
		if (hintController == null)
		{
			hintController = GameObject.FindGameObjectWithTag("Pergamino").GetComponent<TextController>();
		}
		if (!gc.Guide5 && gc.cartaleida)
		{
			GuiaController.ShowGuide(LocalizationManager.GetTermTranslation("Guide6"));
		}
	}

	private void IrACarta()
	{
		tr.sceneToChange = "SubCartaEsclavo";
		tr.fadedNow = true;
		gc.cartaleida = true;
		gc.SaveGameStatus();
	}
}
