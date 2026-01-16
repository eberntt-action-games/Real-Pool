using DG.Tweening;
using I2.Loc;
using UnityEngine;

public class ControlPesa : MonoBehaviour
{
	private TextController hintController;

	private GameController gc;

	private InventoryController iv;

	public tk2dSprite pesa;

	public tk2dSprite balanza;

	public tk2dSprite aguja;

	public PistaEncontrada pista;

	private void Start()
	{
		iv = InventoryController._instance;
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
		if (hintController == null)
		{
			hintController = GameObject.FindGameObjectWithTag("Pergamino").GetComponent<TextController>();
		}
		Alphas();
	}

	private void UsarPesa()
	{
		if (iv.items[iv.CurrentSelected].name == "Pesa_inventario" && iv.activateHighLight && !gc.pesausada)
		{
			iv.itemsEncontrados--;
			iv.items.RemoveAt(iv.CurrentSelected);
			iv.CurrentSelected = iv.itemsEncontrados;
			iv.activateHighLight = false;
			iv.Resplandor.enabled = false;
			gc.pesausada = true;
			StartBalanza();
			gc.SaveGameStatus();
			GetComponent<AudioSource>().Play();
			iv.SaveInventory();
			pesa.color = Color.white;
		}
		else if (iv.items[iv.CurrentSelected].name != "Pesa_inventario" && iv.activateHighLight && !gc.pesausada)
		{
			GuiaController.ShowRamonHint();
		}
		else if (!gc.pesausada)
		{
			hintController.ShowHints(LocalizationManager.GetTermTranslation("necesitapesa"));
		}
	}

	[ContextMenu("Start")]
	public void StartBalanza()
	{
		balanza.transform.DOMoveY(302f, 2f).SetEase(Ease.OutBounce);
		aguja.transform.DOLocalRotate(new Vector3(0f, 0f, 106f), 2f).SetEase(Ease.InBounce).OnComplete(HeTerminado);
	}

	private void HeTerminado()
	{
		pista.CogerPista8();
	}

	private void Alphas()
	{
		if (gc.pesausada)
		{
			aguja.transform.localEulerAngles = new Vector3(0f, 0f, 105f);
			balanza.transform.position = new Vector3(0f, 320f, 0f);
			pesa.color = Color.white;
		}
		else
		{
			pesa.color = Color.clear;
		}
	}
}
