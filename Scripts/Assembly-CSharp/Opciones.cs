using I2.Loc;
using TMPro;
using UnityEngine;

public class Opciones : MonoBehaviour
{
	public enum idiomas
	{
		spanish = 0,
		english = 1,
		japanese = 2,
		italy = 3,
		france = 4
	}

	public idiomas myidiomas;

	public GameController gc;

	public InventoryController iv;

	public TextMeshPro resetText;

	public tk2dSprite luzRoja;

	public ControlMenu cm;

	private void Awake()
	{
		gc = GameController._controller;
		iv = InventoryController._instance;
	}

	private void Start()
	{
		resetText.text = LocalizationManager.GetTermTranslation("resetgames");
		ControlIdiomas();
		if (gc.resetFromFinal)
		{
			ResetGame();
		}
	}

	private void ControlIdiomas()
	{
		if (LocalizationManager.CurrentLanguage.Contains("Spanish"))
		{
			luzRoja.transform.localPosition = new Vector3(-362f, 108f, 0f);
		}
		else if (LocalizationManager.CurrentLanguage.Contains("English"))
		{
			luzRoja.transform.localPosition = new Vector3(-180f, 108f, 0f);
		}
		else if (LocalizationManager.CurrentLanguage.Contains("French"))
		{
			luzRoja.transform.localPosition = new Vector3(-1f, 108f, 0f);
		}
		else if (LocalizationManager.CurrentLanguage.Contains("Italian"))
		{
			luzRoja.transform.localPosition = new Vector3(365.5f, 108f, 0f);
		}
		else if (LocalizationManager.CurrentLanguage.Contains("Japanese"))
		{
			luzRoja.transform.localPosition = new Vector3(184f, 108f, 0f);
		}
		cm.UpdateText();
	}

	public void Spain()
	{
		myidiomas = idiomas.spanish;
		LocalizationManager.CurrentLanguage = "Spanish";
		ControlIdiomas();
	}

	public void England()
	{
		myidiomas = idiomas.english;
		LocalizationManager.CurrentLanguage = "English";
		ControlIdiomas();
	}

	public void Alemania()
	{
		myidiomas = idiomas.japanese;
		LocalizationManager.CurrentLanguage = "Japanese";
		ControlIdiomas();
	}

	public void Italia()
	{
		myidiomas = idiomas.italy;
		LocalizationManager.CurrentLanguage = "Italian";
		ControlIdiomas();
	}

	public void Francia()
	{
		myidiomas = idiomas.france;
		LocalizationManager.CurrentLanguage = "French";
		ControlIdiomas();
	}

	private void ResetGame()
	{
		Debug.Log("reseteando");
		resetText.text = LocalizationManager.GetTermTranslation("reseteando");
		gc.historia = false;
		gc.controlScenes = 0;
		gc.pista1 = false;
		gc.pista2 = false;
		gc.pista3 = false;
		gc.pista4 = false;
		gc.pista5 = false;
		gc.pista6 = false;
		gc.pista7 = false;
		gc.pista8 = false;
		gc.Guide1 = false;
		gc.Guide2 = false;
		gc.Guide3 = false;
		gc.Guide4 = false;
		gc.Guide5 = false;
		gc.pistasEncontradas = 0;
		gc.PistaReciente = false;
		gc.nombrePistas.Clear();
		gc.puertaEntradaMansion = false;
		gc.puertaAseo = false;
		gc.puertaBiblioteca = false;
		gc.puertaComedor = false;
		gc.puertaCocina = false;
		gc.puertaCobertizo = false;
		gc.puertaExclavos = false;
		gc.puertaDormDchaExclavos = false;
		gc.puertaDormIzqExclavos = false;
		gc.puertaAseoExclavos = false;
		gc.puertaAseoSup = false;
		gc.puertaDormitorio1 = false;
		gc.puertaBuhardilla = false;
		gc.puertaDormitorio2 = false;
		gc.puertaDormitorio3 = false;
		gc.puertaPintura = false;
		gc.puertaDespacho = false;
		gc.llaveEntradaMansion = false;
		gc.palanca = false;
		gc.palancaUsada = false;
		gc.tapaAbierta = false;
		gc.puzleEstacionesResuelto = false;
		gc.tapaWcAbierta = false;
		gc.cajonAseoExclavosAbierto = false;
		gc.llaveCocina = false;
		gc.llaveCocinaUsada = false;
		gc.agujagramofono = false;
		gc.agujagramofonousada = false;
		gc.llavepiano = false;
		gc.puzlepiano = false;
		gc.troncos = false;
		gc.puzleExclavos = false;
		gc.patacabra = false;
		gc.lupa = false;
		gc.lupausada = false;
		gc.puzleDormitorio2 = false;
		gc.cizalla = false;
		gc.cizallaUsada = false;
		gc.troncosusados = false;
		gc.patacabrausada = false;
		gc.medallonrojo = false;
		gc.medallonrojousado = false;
		gc.martillo = false;
		gc.martilloUsado = false;
		gc.puertaNevera = false;
		gc.espejo = false;
		gc.llaveDorm1Exclavos = false;
		gc.medallonVerde = false;
		gc.medallonVerdeUsado = false;
		gc.puzleDorm3 = false;
		gc.pomo = false;
		gc.pomousado = false;
		gc.puzlepiano = false;
		gc.medallonazul = false;
		gc.medallonazulusado = false;
		gc.fichas = false;
		gc.fichasusadas = false;
		gc.cajafuerte = false;
		gc.medallonamarillo = false;
		gc.medallonamarillousado = false;
		gc.cajondorm1 = false;
		gc.ganzua = false;
		gc.puzleParejas = false;
		gc.puzleArmario = false;
		gc.puertaArmario = false;
		gc.papel1 = false;
		gc.papel2 = false;
		gc.papel3 = false;
		gc.puzleCronologico = false;
		gc.alicates = false;
		gc.alicatesusados = false;
		gc.pesa = false;
		gc.pesausada = false;
		gc.puzlebibliopesa = false;
		gc.manivela = false;
		gc.manivelausada = false;
		gc.PuzleReloj = false;
		gc.llaveHerramientas = false;
		gc.llaveHerramientasUsadas = false;
		gc.navaja = false;
		gc.navajausada = false;
		gc.papel1Usado = false;
		gc.papel2Usado = false;
		gc.papel3Usado = false;
		gc.cartaleida = false;
		gc.resetFromFinal = false;
		gc.nombrePistas.Clear();
		gc.SaveGameStatus();
		PlayerPrefs.DeleteKey("current");
		iv.CurrentSelected = 0;
		iv.activateHighLight = false;
		iv.Resplandor.enabled = false;
		iv.items.RemoveRange(1, iv.itemsEncontrados);
		iv.itemsEncontrados = 0;
		iv.SaveInventory();
		Debug.Log("reseteado");
		resetText.text = LocalizationManager.GetTermTranslation("resetcomplete");
		cm.UpdateText();
	}

	private void Contacto()
	{
		string text = "ENTER YOUR EMAIL FOR SUPPORT";
		string text2 = MyEscapeURL("ENTER YOUR SUBJECT TITLE HERE");
		string text3 = MyEscapeURL("Write your message");
		Application.OpenURL("mailto:" + text + "?subject=" + text2 + "&body=" + text3);
	}

	private string MyEscapeURL(string url)
	{
		return WWW.EscapeURL(url).Replace("+", "%20");
	}
}
