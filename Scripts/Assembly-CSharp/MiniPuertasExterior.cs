using UnityEngine;

public class MiniPuertasExterior : MonoBehaviour
{
	private GameController gc;

	public tk2dSprite puertaMansion;

	public tk2dSprite puertaCobertizo;

	public tk2dSprite puertaExclavos;

	private void Start()
	{
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
		Alphas();
	}

	private void Alphas()
	{
		if (gc.puertaEntradaMansion)
		{
			puertaMansion.color = Color.white;
		}
		else
		{
			puertaMansion.color = Color.clear;
		}
		if (gc.puertaCobertizo)
		{
			puertaCobertizo.color = Color.white;
		}
		else
		{
			puertaCobertizo.color = Color.clear;
		}
		if (gc.puertaExclavos)
		{
			puertaExclavos.color = Color.white;
		}
		else
		{
			puertaExclavos.color = Color.clear;
		}
	}
}
