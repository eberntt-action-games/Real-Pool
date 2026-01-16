using UnityEngine;

public class othergamescontroller : MonoBehaviour
{
	private void Volver()
	{
		Application.LoadLevel("Menu");
	}

	private void BlocksQuiz()
	{
		string empty = string.Empty;
		empty = "https://play.google.com/store/apps/details?id=com.rupas.blockquiz&hl=es";
		Application.OpenURL(empty);
	}

	private void LostTown()
	{
		string empty = string.Empty;
		empty = "https://play.google.com/store/apps/details?id=com.rupas.losttown&hl=es";
		Application.OpenURL(empty);
	}

	private void Chronos()
	{
		string empty = string.Empty;
		empty = "https://play.google.com/store/apps/details?id=com.rupas.chronosmission&hl=es";
		Application.OpenURL(empty);
	}

	private void DreamBox()
	{
		string empty = string.Empty;
		empty = "https://play.google.com/store/apps/details?id=com.rupas.dreambox&hl=es";
		Application.OpenURL(empty);
	}

	private void Button()
	{
		string empty = string.Empty;
		empty = "https://play.google.com/store/apps/details?id=com.rupas.buttons&hl=es";
		Application.OpenURL(empty);
	}

	private void SkullIsland()
	{
		string empty = string.Empty;
		empty = "https://play.google.com/store/apps/details?id=com.rupas.skullisland&hl=es";
		Application.OpenURL(empty);
	}
}
