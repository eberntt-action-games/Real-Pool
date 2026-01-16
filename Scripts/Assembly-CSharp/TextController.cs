using System.Collections;
using TMPro;
using UnityEngine;

public class TextController : MonoBehaviour
{
	public TextMeshPro hints;

	private SpriteRenderer backgroundHint;

	public float TimeToClose;

	public bool inUse;

	private void Start()
	{
		backgroundHint = GameObject.FindGameObjectWithTag("Pergamino").GetComponent<SpriteRenderer>();
	}

	public void ShowHints(string pista)
	{
		hints.text = pista;
		if (!inUse)
		{
			backgroundHint.enabled = true;
			StopCoroutine(Close());
			StartCoroutine(Close());
		}
		inUse = true;
	}

	private IEnumerator Close()
	{
		yield return new WaitForSeconds(TimeToClose);
		backgroundHint.enabled = false;
		hints.text = string.Empty;
		inUse = false;
	}
}
