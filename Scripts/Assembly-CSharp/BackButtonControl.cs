using UnityEngine;
using UnityEngine.SceneManagement;

public class BackButtonControl : MonoBehaviour
{
	private Transition transition;

	private GameController gc;

	private void Start()
	{
		if (transition == null)
		{
			transition = GameObject.FindGameObjectWithTag("Fader").GetComponent<Transition>();
		}
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
	}

	private void Update()
	{
		if (SceneManager.GetActiveScene().name == "EntradaCasa" || SceneManager.GetActiveScene().name == "Menu" || SceneManager.GetActiveScene().name == "Opciones" || SceneManager.GetActiveScene().name == "Intro1" || SceneManager.GetActiveScene().name == "Intro2" || SceneManager.GetActiveScene().name == "Intro3" || SceneManager.GetActiveScene().name == "final1" || SceneManager.GetActiveScene().name == "final2" || SceneManager.GetActiveScene().name == "final3" || SceneManager.GetActiveScene().name == "Intro4" || SceneManager.GetActiveScene().name == "Intro5")
		{
			base.gameObject.GetComponent<SpriteRenderer>().enabled = false;
			base.gameObject.GetComponent<tk2dUIItem>().enabled = false;
		}
		else
		{
			base.gameObject.GetComponent<SpriteRenderer>().enabled = true;
			base.gameObject.GetComponent<tk2dUIItem>().enabled = true;
		}
	}

	public void BackButton()
	{
		base.gameObject.GetComponent<AudioSource>().Play();
		if (transition == null)
		{
			transition = GameObject.FindGameObjectWithTag("Fader").GetComponent<Transition>();
		}
		if (SceneManager.GetActiveScene().name == "SubEntrada")
		{
			transition.sceneToChange = "EntradaCasa";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Recibidor")
		{
			transition.sceneToChange = "SubEntrada";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Cocina")
		{
			transition.sceneToChange = "Comedor";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Biblioteca")
		{
			transition.sceneToChange = "Recibidor";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Aseo")
		{
			transition.sceneToChange = "Recibidor";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Comedor")
		{
			transition.sceneToChange = "Recibidor";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "SubCobertizo")
		{
			transition.sceneToChange = "EntradaCasa";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Cobertizo")
		{
			transition.sceneToChange = "SubCobertizo";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "SubEntradaExclavos")
		{
			transition.sceneToChange = "EntradaCasa";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "RecibidorExclavos")
		{
			transition.sceneToChange = "SubEntradaExclavos";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "AseoExclavos")
		{
			transition.sceneToChange = "RecibidorExclavos";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "DormDchaExclavos")
		{
			transition.sceneToChange = "RecibidorExclavos";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "DormIzqExclavos")
		{
			transition.sceneToChange = "RecibidorExclavos";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "PasilloDerecha")
		{
			transition.sceneToChange = "Recibidor";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "PasilloIzquierda")
		{
			transition.sceneToChange = "Recibidor";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "AseoSup")
		{
			transition.sceneToChange = "PasilloIzquierda";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Buhardilla")
		{
			transition.sceneToChange = "PasilloIzquierda";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Dormitorio1")
		{
			transition.sceneToChange = "PasilloIzquierda";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Dormitorio2")
		{
			transition.sceneToChange = "PasilloDerecha";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Dormitorio3")
		{
			transition.sceneToChange = "PasilloDerecha";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Despacho")
		{
			transition.sceneToChange = "Biblioteca";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Pintura")
		{
			transition.sceneToChange = "Biblioteca";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "SubPuzleComoda")
		{
			transition.sceneToChange = "Recibidor";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "SubCuadroPasilloDcha")
		{
			transition.sceneToChange = "PasilloDerecha";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "SubPantallaTapaVater")
		{
			transition.sceneToChange = "Aseo";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Subpuzlecodigos")
		{
			transition.sceneToChange = "Recibidor";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Subpiano")
		{
			transition.sceneToChange = "Buhardilla";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "SubMedallones")
		{
			transition.sceneToChange = "Biblioteca";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "SubLupa")
		{
			transition.sceneToChange = "Biblioteca";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "SubPuzleExclavos")
		{
			transition.sceneToChange = "DormDchaExclavos";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "SubPuzleDor2")
		{
			transition.sceneToChange = "Dormitorio2";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "SubTV")
		{
			transition.sceneToChange = "PasilloIzquierda";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "SubPuzleDorm3")
		{
			transition.sceneToChange = "Dormitorio3";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Subcajafuerte")
		{
			transition.sceneToChange = "Dormitorio1";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Subpuertadorm1")
		{
			transition.sceneToChange = "PasilloIzquierda";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Subpuzlexclizq")
		{
			transition.sceneToChange = "DormIzqExclavos";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "SubPuzleArmario")
		{
			transition.sceneToChange = "Dormitorio3";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "SubCronologico")
		{
			transition.sceneToChange = "Pintura";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Subnumerobiblio")
		{
			transition.sceneToChange = "Biblioteca";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Subreloj")
		{
			transition.sceneToChange = "Comedor";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "SubCirculo")
		{
			transition.sceneToChange = "Biblioteca";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Subcajaherramientas")
		{
			transition.sceneToChange = "DormDchaExclavos";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "SubBalanza")
		{
			transition.sceneToChange = "Cobertizo";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "Subcarta")
		{
			transition.sceneToChange = "Despacho";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "SubCartaEsclavo")
		{
			transition.sceneToChange = "DormIzqExclavos";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "SubCartaDorm1")
		{
			transition.sceneToChange = "Dormitorio1";
			transition.fadedNow = true;
		}
		if (SceneManager.GetActiveScene().name == "SubCartaDorm2")
		{
			transition.sceneToChange = "Dormitorio2";
			transition.fadedNow = true;
		}
	}
}
