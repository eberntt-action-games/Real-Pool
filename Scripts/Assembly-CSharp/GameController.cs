using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
	private static GameController controller;

	[Header("General")]
	[SerializeField]
	private bool _historia;

	[SerializeField]
	private int _controlScenes;

	[SerializeField]
	private bool _pistareciente;

	[Header("Controles progreso")]
	public bool puertaEntradaMansion;

	public bool puertaAseo;

	public bool puertaBiblioteca;

	public bool puertaComedor;

	public bool puertaCocina;

	public bool puertaCobertizo;

	public bool puertaExclavos;

	public bool puertaAseoExclavos;

	public bool puertaDormIzqExclavos;

	public bool puertaDormDchaExclavos;

	public bool puertaAseoSup;

	public bool puertaBuhardilla;

	public bool puertaDormitorio1;

	public bool puertaDormitorio2;

	public bool puertaDormitorio3;

	public bool puertaPintura;

	public bool puertaDespacho;

	public bool llaveEntradaMansion;

	public bool palanca;

	public bool tapaAbierta;

	public bool palancaUsada;

	public bool puzleEstacionesResuelto;

	public bool tapaWcAbierta;

	public bool cajonAseoExclavosAbierto;

	public bool llaveCocina;

	public bool llaveCocinaUsada;

	public bool agujagramofono;

	public bool agujagramofonousada;

	public bool llavepiano;

	public bool puzlepiano;

	public bool troncos;

	public bool puzleExclavos;

	public bool patacabra;

	public bool lupa;

	public bool lupausada;

	public bool puzleDormitorio2;

	public bool cizalla;

	public bool cizallaUsada;

	public bool patacabrausada;

	public bool troncosusados;

	public bool medallonrojo;

	public bool medallonrojousado;

	public bool puertaNevera;

	public bool martillo;

	public bool martilloUsado;

	public bool espejo;

	public bool llaveDorm1Exclavos;

	public bool medallonVerde;

	public bool medallonVerdeUsado;

	public bool puzleDorm3;

	public bool pomo;

	public bool pomousado;

	public bool puzleParejas;

	public bool medallonazul;

	public bool medallonazulusado;

	public bool fichas;

	public bool fichasusadas;

	public bool cajafuerte;

	public bool medallonamarillo;

	public bool medallonamarillousado;

	public bool cajondorm1;

	public bool ganzua;

	public bool puertaArmario;

	public bool puzleArmario;

	public bool papel1;

	public bool papel1Usado;

	public bool papel2;

	public bool papel2Usado;

	public bool papel3;

	public bool papel3Usado;

	public bool puzleCronologico;

	public bool alicates;

	public bool alicatesusados;

	public bool pesa;

	public bool pesausada;

	public bool puzlebibliopesa;

	public bool manivela;

	public bool manivelausada;

	public bool PuzleReloj;

	public bool llaveHerramientas;

	public bool llaveHerramientasUsadas;

	public bool navaja;

	public bool navajausada;

	public bool cartaleida;

	public bool resetFromFinal;

	[Header("GUIAS")]
	public bool Guide1;

	public bool Guide2;

	public bool Guide3;

	public bool Guide4;

	public bool Guide5;

	[Header("Pistas")]
	public int pistasEncontradas;

	public bool pista1;

	public bool pista2;

	public bool pista3;

	public bool pista4;

	public bool pista5;

	public bool pista6;

	public bool pista7;

	public bool pista8;

	public List<string> nombrePistas = new List<string>();

	public bool historia
	{
		get
		{
			return _historia;
		}
		set
		{
			_historia = value;
		}
	}

	public bool PistaReciente
	{
		get
		{
			return _pistareciente;
		}
		set
		{
			_pistareciente = value;
		}
	}

	public int controlScenes
	{
		get
		{
			return _controlScenes;
		}
		set
		{
			_controlScenes = value;
		}
	}

	public static GameController _controller
	{
		get
		{
			if (controller == null)
			{
				controller = Object.FindObjectOfType<GameController>();
				Object.DontDestroyOnLoad(controller.gameObject);
			}
			return controller;
		}
	}

	private void Awake()
	{
		if (controller == null)
		{
			controller = this;
			Object.DontDestroyOnLoad(base.gameObject);
		}
		else if (this != controller)
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void Start()
	{
		LoadGameStatus();
	}

	private void OnLevelWasLoaded(int level)
	{
		if (level != 0 && level != 7 && level != 8 && level != 54 && level != 55)
		{
			controlScenes = level;
			ES2.Save(_controlScenes, "controlScenes");
		}
		LoadGameStatus();
	}

	public void SaveGameStatus()
	{
		ES2.Save(_historia, "historia");
		ES2.Save(nombrePistas, "nombrePistas");
		ES2.Save(Guide1, "guide1");
		ES2.Save(Guide2, "guide2");
		ES2.Save(Guide3, "guide3");
		ES2.Save(Guide4, "guide4");
		ES2.Save(Guide5, "guide5");
		ES2.Save(pista1, "pista1");
		ES2.Save(pista2, "pista2");
		ES2.Save(pista3, "pista3");
		ES2.Save(pista4, "pista4");
		ES2.Save(pista5, "pista5");
		ES2.Save(pista6, "pista6");
		ES2.Save(pista7, "pista7");
		ES2.Save(pista8, "pista8");
		ES2.Save(pistasEncontradas, "pistaencontrada");
		ES2.Save(puertaEntradaMansion, "puertaEntradaMansion");
		ES2.Save(puertaComedor, "puertaComedor");
		ES2.Save(puertaBiblioteca, "puertaBiblioteca");
		ES2.Save(puertaAseo, "puertaAseo");
		ES2.Save(puertaCocina, "puertaCocina");
		ES2.Save(puertaCobertizo, "puertaCobertizo");
		ES2.Save(puertaExclavos, "puertaExclavos");
		ES2.Save(puertaAseoExclavos, "puertaAseoExclavos");
		ES2.Save(puertaDormDchaExclavos, "puertaDormDchaExclavos");
		ES2.Save(puertaDormIzqExclavos, "puertaDormIzqExclavos");
		ES2.Save(puertaAseoSup, "puertaAseoSup");
		ES2.Save(puertaBuhardilla, "puertaBuhardilla");
		ES2.Save(puertaDormitorio1, "puertaDormitorio1");
		ES2.Save(puertaDormitorio2, "puertaDormitorio2");
		ES2.Save(puertaDormitorio3, "puertaDormitorio3");
		ES2.Save(puertaPintura, "puertaPintura");
		ES2.Save(puertaDespacho, "puertaDespacho");
		ES2.Save(llaveEntradaMansion, "llaveEntradaMansion");
		ES2.Save(palanca, "palanca");
		ES2.Save(tapaAbierta, "tapaAbierta");
		ES2.Save(palancaUsada, "palancaUsada");
		ES2.Save(puzleEstacionesResuelto, "puzleestaciones");
		ES2.Save(tapaWcAbierta, "tapawc");
		ES2.Save(cajonAseoExclavosAbierto, "cajonexclavos");
		ES2.Save(llaveCocina, "llavecocina");
		ES2.Save(llaveCocinaUsada, "llavecocinausada");
		ES2.Save(agujagramofono, "agujagramofono");
		ES2.Save(agujagramofonousada, "agujagramofonousada");
		ES2.Save(llavepiano, "llavepiano");
		ES2.Save(puzlepiano, "puzlepiano");
		ES2.Save(troncos, "troncos");
		ES2.Save(puzleExclavos, "puzleExclavos");
		ES2.Save(patacabra, "patacabra");
		ES2.Save(lupa, "lupa");
		ES2.Save(lupausada, "lupausada");
		ES2.Save(puzleDormitorio2, "puzledor2");
		ES2.Save(cizalla, "cizalla");
		ES2.Save(cizallaUsada, "cizallausada");
		ES2.Save(troncosusados, "troncosusados");
		ES2.Save(patacabrausada, "patacabrausada");
		ES2.Save(medallonrojo, "medallonrojo");
		ES2.Save(medallonrojousado, "medallonrojousado");
		ES2.Save(puertaNevera, "puertanevera");
		ES2.Save(martillo, "martillo");
		ES2.Save(martilloUsado, "martillousado");
		ES2.Save(espejo, "espejo");
		ES2.Save(llaveDorm1Exclavos, "dorm1exclavos");
		ES2.Save(medallonVerde, "medallonverde");
		ES2.Save(medallonVerdeUsado, "medallonverdeusado");
		ES2.Save(puzleDorm3, "puzledorm3");
		ES2.Save(pomo, "pomo");
		ES2.Save(pomousado, "pomousado");
		ES2.Save(puzleParejas, "puzleParejas");
		ES2.Save(medallonazul, "medallonazul");
		ES2.Save(medallonazulusado, "medallonazulusado");
		ES2.Save(fichas, "fichas");
		ES2.Save(fichasusadas, "fichasusadas");
		ES2.Save(cajafuerte, "cajafuerte");
		ES2.Save(medallonamarillo, "medallonamarillo");
		ES2.Save(medallonamarillousado, "medallonamarillousado");
		ES2.Save(cajondorm1, "cajondorm1");
		ES2.Save(ganzua, "ganzua");
		ES2.Save(puzleArmario, "puzleArmario");
		ES2.Save(puertaArmario, "puertaArmario");
		ES2.Save(papel1, "papel1");
		ES2.Save(papel2, "papel2");
		ES2.Save(papel3, "papel3");
		ES2.Save(puzleCronologico, "puzlecronologico");
		ES2.Save(alicates, "alicates");
		ES2.Save(alicatesusados, "alicatesusados");
		ES2.Save(pesa, "pesa");
		ES2.Save(pesausada, "pesausada");
		ES2.Save(puzlebibliopesa, "bibliopesa");
		ES2.Save(manivela, "manivela");
		ES2.Save(manivelausada, "manivelausada");
		ES2.Save(PuzleReloj, "puzlereloj");
		ES2.Save(llaveHerramientas, "llaveherramientas");
		ES2.Save(llaveHerramientasUsadas, "llaveherramientasusadas");
		ES2.Save(navaja, "navaja");
		ES2.Save(navajausada, "navajausada");
		ES2.Save(papel1Usado, "papel1Usado");
		ES2.Save(papel2Usado, "papel2Usado");
		ES2.Save(papel3Usado, "papel3Usado");
		ES2.Save(cartaleida, "cartaleida");
	}

	public void LoadGameStatus()
	{
		if (ES2.Exists("historia"))
		{
			historia = ES2.Load<bool>("historia");
		}
		if (ES2.Exists("controlScenes"))
		{
			controlScenes = ES2.Load<int>("controlScenes");
		}
		if (ES2.Exists("guide1"))
		{
			Guide1 = ES2.Load<bool>("guide1");
		}
		if (ES2.Exists("guide2"))
		{
			Guide2 = ES2.Load<bool>("guide2");
		}
		if (ES2.Exists("guide3"))
		{
			Guide3 = ES2.Load<bool>("guide3");
		}
		if (ES2.Exists("guide4"))
		{
			Guide4 = ES2.Load<bool>("guide4");
		}
		if (ES2.Exists("guide5"))
		{
			Guide5 = ES2.Load<bool>("guide5");
		}
		if (ES2.Exists("nombrePistas"))
		{
			nombrePistas = ES2.LoadList<string>("nombrePistas");
		}
		if (ES2.Exists("pista1"))
		{
			pista1 = ES2.Load<bool>("pista1");
		}
		if (ES2.Exists("pista2"))
		{
			pista2 = ES2.Load<bool>("pista2");
		}
		if (ES2.Exists("pista3"))
		{
			pista3 = ES2.Load<bool>("pista3");
		}
		if (ES2.Exists("pista4"))
		{
			pista4 = ES2.Load<bool>("pista4");
		}
		if (ES2.Exists("pista5"))
		{
			pista5 = ES2.Load<bool>("pista5");
		}
		if (ES2.Exists("pista6"))
		{
			pista6 = ES2.Load<bool>("pista6");
		}
		if (ES2.Exists("pista7"))
		{
			pista7 = ES2.Load<bool>("pista7");
		}
		if (ES2.Exists("pista8"))
		{
			pista8 = ES2.Load<bool>("pista8");
		}
		if (ES2.Exists("puertaEntradaMansion"))
		{
			puertaEntradaMansion = ES2.Load<bool>("puertaEntradaMansion");
		}
		if (ES2.Exists("puertaComedor"))
		{
			puertaComedor = ES2.Load<bool>("puertaComedor");
		}
		if (ES2.Exists("puertaBiblioteca"))
		{
			puertaBiblioteca = ES2.Load<bool>("puertaBiblioteca");
		}
		if (ES2.Exists("puertaAseo"))
		{
			puertaAseo = ES2.Load<bool>("puertaAseo");
		}
		if (ES2.Exists("puertaCocina"))
		{
			puertaCocina = ES2.Load<bool>("puertaCocina");
		}
		if (ES2.Exists("puertaCobertizo"))
		{
			puertaCobertizo = ES2.Load<bool>("puertaCobertizo");
		}
		if (ES2.Exists("puertaExclavos"))
		{
			puertaExclavos = ES2.Load<bool>("puertaExclavos");
		}
		if (ES2.Exists("puertaAseoExclavos"))
		{
			puertaAseoExclavos = ES2.Load<bool>("puertaAseoExclavos");
		}
		if (ES2.Exists("puertaDormDchaExclavos"))
		{
			puertaDormDchaExclavos = ES2.Load<bool>("puertaDormDchaExclavos");
		}
		if (ES2.Exists("puertaDormIzqExclavos"))
		{
			puertaDormIzqExclavos = ES2.Load<bool>("puertaDormIzqExclavos");
		}
		if (ES2.Exists("puertaAseoSup"))
		{
			puertaAseoSup = ES2.Load<bool>("puertaAseoSup");
		}
		if (ES2.Exists("puertaBuhardilla"))
		{
			puertaBuhardilla = ES2.Load<bool>("puertaBuhardilla");
		}
		if (ES2.Exists("puertaDormitorio1"))
		{
			puertaDormitorio1 = ES2.Load<bool>("puertaDormitorio1");
		}
		if (ES2.Exists("puertaDormitorio2"))
		{
			puertaDormitorio2 = ES2.Load<bool>("puertaDormitorio2");
		}
		if (ES2.Exists("puertaDormitorio3"))
		{
			puertaDormitorio3 = ES2.Load<bool>("puertaDormitorio3");
		}
		if (ES2.Exists("puertaPintura"))
		{
			puertaPintura = ES2.Load<bool>("puertaPintura");
		}
		if (ES2.Exists("puertaDespacho"))
		{
			puertaDespacho = ES2.Load<bool>("puertaDespacho");
		}
		if (ES2.Exists("llaveEntradaMansion"))
		{
			llaveEntradaMansion = ES2.Load<bool>("llaveEntradaMansion");
		}
		if (ES2.Exists("palanca"))
		{
			palanca = ES2.Load<bool>("palanca");
		}
		if (ES2.Exists("tapaAbierta"))
		{
			tapaAbierta = ES2.Load<bool>("tapaAbierta");
		}
		if (ES2.Exists("palancaUsada"))
		{
			palancaUsada = ES2.Load<bool>("palancaUsada");
		}
		if (ES2.Exists("puzleestaciones"))
		{
			puzleEstacionesResuelto = ES2.Load<bool>("puzleestaciones");
		}
		if (ES2.Exists("tapawc"))
		{
			tapaWcAbierta = ES2.Load<bool>("tapawc");
		}
		if (ES2.Exists("cajonexclavos"))
		{
			cajonAseoExclavosAbierto = ES2.Load<bool>("cajonexclavos");
		}
		if (ES2.Exists("llavecocina"))
		{
			llaveCocina = ES2.Load<bool>("llavecocina");
		}
		if (ES2.Exists("llavecocinausada"))
		{
			llaveCocinaUsada = ES2.Load<bool>("llavecocinausada");
		}
		if (ES2.Exists("agujagramofono"))
		{
			agujagramofono = ES2.Load<bool>("agujagramofono");
		}
		if (ES2.Exists("agujagramofonousada"))
		{
			agujagramofonousada = ES2.Load<bool>("agujagramofonousada");
		}
		if (ES2.Exists("llavepiano"))
		{
			llavepiano = ES2.Load<bool>("llavepiano");
		}
		if (ES2.Exists("puzlepiano"))
		{
			puzlepiano = ES2.Load<bool>("puzlepiano");
		}
		if (ES2.Exists("troncos"))
		{
			troncos = ES2.Load<bool>("troncos");
		}
		if (ES2.Exists("puzleExclavos"))
		{
			puzleExclavos = ES2.Load<bool>("puzleExclavos");
		}
		if (ES2.Exists("patacabra"))
		{
			patacabra = ES2.Load<bool>("patacabra");
		}
		if (ES2.Exists("lupa"))
		{
			lupa = ES2.Load<bool>("lupa");
		}
		if (ES2.Exists("lupausada"))
		{
			lupausada = ES2.Load<bool>("lupausada");
		}
		if (ES2.Exists("puzledor2"))
		{
			puzleDormitorio2 = ES2.Load<bool>("puzledor2");
		}
		if (ES2.Exists("cizalla"))
		{
			cizalla = ES2.Load<bool>("cizalla");
		}
		if (ES2.Exists("cizallausada"))
		{
			cizallaUsada = ES2.Load<bool>("cizallausada");
		}
		if (ES2.Exists("troncosusados"))
		{
			troncosusados = ES2.Load<bool>("troncosusados");
		}
		if (ES2.Exists("patacabrausada"))
		{
			patacabrausada = ES2.Load<bool>("patacabrausada");
		}
		if (ES2.Exists("medallonrojo"))
		{
			medallonrojo = ES2.Load<bool>("medallonrojo");
		}
		if (ES2.Exists("medallonrojousado"))
		{
			medallonrojousado = ES2.Load<bool>("medallonrojousado");
		}
		if (ES2.Exists("martillo"))
		{
			martillo = ES2.Load<bool>("martillo");
		}
		if (ES2.Exists("martillousado"))
		{
			martilloUsado = ES2.Load<bool>("martillousado");
		}
		if (ES2.Exists("puertanevera"))
		{
			puertaNevera = ES2.Load<bool>("puertanevera");
		}
		if (ES2.Exists("espejo"))
		{
			espejo = ES2.Load<bool>("espejo");
		}
		if (ES2.Exists("dorm1exclavos"))
		{
			llaveDorm1Exclavos = ES2.Load<bool>("dorm1exclavos");
		}
		if (ES2.Exists("medallonverde"))
		{
			medallonVerde = ES2.Load<bool>("medallonverde");
		}
		if (ES2.Exists("medallonverdeusado"))
		{
			medallonVerdeUsado = ES2.Load<bool>("medallonverdeusado");
		}
		if (ES2.Exists("puzledorm3"))
		{
			puzleDorm3 = ES2.Load<bool>("puzledorm3");
		}
		if (ES2.Exists("pomo"))
		{
			pomo = ES2.Load<bool>("pomo");
		}
		if (ES2.Exists("pomousado"))
		{
			pomousado = ES2.Load<bool>("pomousado");
		}
		if (ES2.Exists("pistaencontrada"))
		{
			pistasEncontradas = ES2.Load<int>("pistaencontrada");
		}
		if (ES2.Exists("puzleParejas"))
		{
			puzleParejas = ES2.Load<bool>("puzleParejas");
		}
		if (ES2.Exists("medallonazul"))
		{
			medallonazul = ES2.Load<bool>("medallonazul");
		}
		if (ES2.Exists("medallonazulusado"))
		{
			medallonazulusado = ES2.Load<bool>("medallonazulusado");
		}
		if (ES2.Exists("fichas"))
		{
			fichas = ES2.Load<bool>("fichas");
		}
		if (ES2.Exists("fichasusadas"))
		{
			fichasusadas = ES2.Load<bool>("fichasusadas");
		}
		if (ES2.Exists("cajafuerte"))
		{
			cajafuerte = ES2.Load<bool>("cajafuerte");
		}
		if (ES2.Exists("medallonamarillo"))
		{
			medallonamarillo = ES2.Load<bool>("medallonamarillo");
		}
		if (ES2.Exists("medallonamarillousado"))
		{
			medallonamarillousado = ES2.Load<bool>("medallonamarillousado");
		}
		if (ES2.Exists("cajondorm1"))
		{
			cajondorm1 = ES2.Load<bool>("cajondorm1");
		}
		if (ES2.Exists("ganzua"))
		{
			ganzua = ES2.Load<bool>("ganzua");
		}
		if (ES2.Exists("puzleArmario"))
		{
			puzleArmario = ES2.Load<bool>("puzleArmario");
		}
		if (ES2.Exists("puertaArmario"))
		{
			puertaArmario = ES2.Load<bool>("puertaArmario");
		}
		if (ES2.Exists("papel1"))
		{
			papel1 = ES2.Load<bool>("papel1");
		}
		if (ES2.Exists("papel2"))
		{
			papel2 = ES2.Load<bool>("papel2");
		}
		if (ES2.Exists("papel3"))
		{
			papel3 = ES2.Load<bool>("papel3");
		}
		if (ES2.Exists("puzlecronologico"))
		{
			puzleCronologico = ES2.Load<bool>("puzlecronologico");
		}
		if (ES2.Exists("alicates"))
		{
			alicates = ES2.Load<bool>("alicates");
		}
		if (ES2.Exists("alicatesusados"))
		{
			alicatesusados = ES2.Load<bool>("alicatesusados");
		}
		if (ES2.Exists("pesa"))
		{
			pesa = ES2.Load<bool>("pesa");
		}
		if (ES2.Exists("pesausada"))
		{
			pesausada = ES2.Load<bool>("pesausada");
		}
		if (ES2.Exists("bibliopesa"))
		{
			puzlebibliopesa = ES2.Load<bool>("bibliopesa");
		}
		if (ES2.Exists("manivela"))
		{
			manivela = ES2.Load<bool>("manivela");
		}
		if (ES2.Exists("manivelausada"))
		{
			manivelausada = ES2.Load<bool>("manivelausada");
		}
		if (ES2.Exists("puzlereloj"))
		{
			PuzleReloj = ES2.Load<bool>("puzlereloj");
		}
		if (ES2.Exists("llaveherramientas"))
		{
			llaveHerramientas = ES2.Load<bool>("llaveherramientas");
		}
		if (ES2.Exists("llaveherramientasusadas"))
		{
			llaveHerramientasUsadas = ES2.Load<bool>("llaveherramientasusadas");
		}
		if (ES2.Exists("navaja"))
		{
			navaja = ES2.Load<bool>("navaja");
		}
		if (ES2.Exists("navajausada"))
		{
			navajausada = ES2.Load<bool>("navajausada");
		}
		if (ES2.Exists("papel1Usado"))
		{
			papel1Usado = ES2.Load<bool>("papel1Usado");
		}
		if (ES2.Exists("papel2Usado"))
		{
			papel2Usado = ES2.Load<bool>("papel2Usado");
		}
		if (ES2.Exists("papel3Usado"))
		{
			papel3Usado = ES2.Load<bool>("papel3Usado");
		}
		if (ES2.Exists("cartaleida"))
		{
			cartaleida = ES2.Load<bool>("cartaleida");
		}
	}
}
