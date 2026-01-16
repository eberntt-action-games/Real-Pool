using DG.Tweening;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlMenu : MonoBehaviour
{
	private GameController gc;

	public TextMeshPro textBotonStart;

	public static bool optionsOnFire;

	public GameObject panelOptions;

	private void Awake()
	{
		gc = GameController._controller;
	}

	private void Start()
	{
		UpdateText();
	}

	public void UpdateText()
	{
		if (!gc.historia)
		{
			textBotonStart.text = LocalizationManager.GetTermTranslation("Start");
		}
		else if (gc.historia)
		{
			textBotonStart.text = LocalizationManager.GetTermTranslation("Continue");
		}
	}

	private void Options()
	{
		optionsOnFire = true;
		panelOptions.transform.DOMoveY(0f, 0.5f).SetEase(Ease.Linear);
	}

	private void CerrarOpciones()
	{
		optionsOnFire = false;
		panelOptions.transform.DOMoveY(1920f, 0.5f).SetEase(Ease.Linear);
	}

	private void OtherGames()
	{
		string empty = string.Empty;
		empty = "ENTER YOUR DEVELOPER URL PAGE FOR GOOGLE PLAY";
		Application.OpenURL(empty);
	}

	private void ButtonStart()
	{
		if (!gc.historia)
		{
			SceneManager.LoadScene("Intro1");
		}
		else if (gc.historia)
		{
			if (gc.controlScenes == 1)
			{
				SceneManager.LoadScene("EntradaCasa");
			}
			else if (gc.controlScenes == 9)
			{
				SceneManager.LoadScene("SubEntrada");
			}
			else if (gc.controlScenes == 10)
			{
				SceneManager.LoadScene("Recibidor");
			}
			else if (gc.controlScenes == 11)
			{
				SceneManager.LoadScene("Aseo");
			}
			else if (gc.controlScenes == 12)
			{
				SceneManager.LoadScene("Cocina");
			}
			else if (gc.controlScenes == 13)
			{
				SceneManager.LoadScene("Comedor");
			}
			else if (gc.controlScenes == 14)
			{
				SceneManager.LoadScene("Biblioteca");
			}
			else if (gc.controlScenes == 15)
			{
				SceneManager.LoadScene("SubCobertizo");
			}
			else if (gc.controlScenes == 16)
			{
				SceneManager.LoadScene("Cobertizo");
			}
			else if (gc.controlScenes == 17)
			{
				SceneManager.LoadScene("SubEntradaExclavos");
			}
			else if (gc.controlScenes == 18)
			{
				SceneManager.LoadScene("RecibidorExclavos");
			}
			else if (gc.controlScenes == 19)
			{
				SceneManager.LoadScene("AseoExclavos");
			}
			else if (gc.controlScenes == 20)
			{
				SceneManager.LoadScene("DormDchaExclavos");
			}
			else if (gc.controlScenes == 21)
			{
				SceneManager.LoadScene("DormIzqExclavos");
			}
			else if (gc.controlScenes == 22)
			{
				SceneManager.LoadScene("PasilloDerecha");
			}
			else if (gc.controlScenes == 23)
			{
				SceneManager.LoadScene("PasilloIzquierda");
			}
			else if (gc.controlScenes == 24)
			{
				SceneManager.LoadScene("AseoSup");
			}
			else if (gc.controlScenes == 25)
			{
				SceneManager.LoadScene("Buhardilla");
			}
			else if (gc.controlScenes == 26)
			{
				SceneManager.LoadScene("Dormitorio1");
			}
			else if (gc.controlScenes == 27)
			{
				SceneManager.LoadScene("Dormitorio2");
			}
			else if (gc.controlScenes == 28)
			{
				SceneManager.LoadScene("Dormitorio3");
			}
			else if (gc.controlScenes == 29)
			{
				SceneManager.LoadScene("Pintura");
			}
			else if (gc.controlScenes == 30)
			{
				SceneManager.LoadScene("Despacho");
			}
			else if (gc.controlScenes == 31)
			{
				SceneManager.LoadScene("SubPuzleComoda");
			}
			else if (gc.controlScenes == 32)
			{
				SceneManager.LoadScene("SubCuadroPasilloDcha");
			}
			else if (gc.controlScenes == 33)
			{
				SceneManager.LoadScene("SubPantallaTapaVater");
			}
			else if (gc.controlScenes == 34)
			{
				SceneManager.LoadScene("Subpuzlecodigos");
			}
			else if (gc.controlScenes == 35)
			{
				SceneManager.LoadScene("Subpiano");
			}
			else if (gc.controlScenes == 36)
			{
				SceneManager.LoadScene("SubMedallones");
			}
			else if (gc.controlScenes == 37)
			{
				SceneManager.LoadScene("SubLupa");
			}
			else if (gc.controlScenes == 38)
			{
				SceneManager.LoadScene("SubPuzleExclavos");
			}
			else if (gc.controlScenes == 39)
			{
				SceneManager.LoadScene("SubPuzleDor2");
			}
			else if (gc.controlScenes == 40)
			{
				SceneManager.LoadScene("SubTV");
			}
			else if (gc.controlScenes == 41)
			{
				SceneManager.LoadScene("SubPuzleDorm3");
			}
			else if (gc.controlScenes == 42)
			{
				SceneManager.LoadScene("Subcajafuerte");
			}
			else if (gc.controlScenes == 43)
			{
				SceneManager.LoadScene("Subpuertadorm1");
			}
			else if (gc.controlScenes == 44)
			{
				SceneManager.LoadScene("Subpuzlexclizq");
			}
			else if (gc.controlScenes == 45)
			{
				SceneManager.LoadScene("Dormitorio3");
			}
			else if (gc.controlScenes == 46)
			{
				SceneManager.LoadScene("SubCronologico");
			}
			else if (gc.controlScenes == 47)
			{
				SceneManager.LoadScene("Subnumerobiblio");
			}
			else if (gc.controlScenes == 48)
			{
				SceneManager.LoadScene("Subreloj");
			}
			else if (gc.controlScenes == 49)
			{
				SceneManager.LoadScene("SubCirculo");
			}
			else if (gc.controlScenes == 50)
			{
				SceneManager.LoadScene("Subcajaherramientas");
			}
			else if (gc.controlScenes == 51)
			{
				SceneManager.LoadScene("SubBalanza");
			}
			else if (gc.controlScenes == 52)
			{
				SceneManager.LoadScene("Subcarta");
			}
			else if (gc.controlScenes == 53)
			{
				SceneManager.LoadScene("final1");
			}
			else if (gc.controlScenes == 56)
			{
				SceneManager.LoadScene("SubCartaEsclavo");
			}
			else if (gc.controlScenes == 57)
			{
				SceneManager.LoadScene("SubCartaDorm1");
			}
			else if (gc.controlScenes == 58)
			{
				SceneManager.LoadScene("SubCartaDorm2");
			}
		}
	}

	private void Facebook()
	{
		Application.OpenURL("https://www.facebook.com/MagicFrameStudios/");
	}

	private void Twitter()
	{
		Application.OpenURL("https://twitter.com/infomagicstudio");
	}
}
