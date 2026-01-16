using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InventoryController : MonoBehaviour
{
	public List<Sprite> items = new List<Sprite>();

	public int CurrentSelected;

	public SpriteRenderer CurrentItem;

	public SpriteRenderer Resplandor;

	public int itemsEncontrados;

	public bool activateHighLight;

	private TextMeshPro texts;

	private SpriteRenderer fondotexto;

	public tk2dCameraAnchor anchor;

	private GameController gc;

	private static InventoryController instance;

	private int LastCurrentSelected;

	public static InventoryController _instance
	{
		get
		{
			if (instance == null)
			{
				instance = Object.FindObjectOfType<InventoryController>();
				Object.DontDestroyOnLoad(instance.gameObject);
			}
			return instance;
		}
	}

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
			Object.DontDestroyOnLoad(base.gameObject);
		}
		else if (this != instance)
		{
			Object.Destroy(base.gameObject);
		}
		if (gc == null)
		{
			gc = GameObject.Find("GameController").GetComponent<GameController>();
		}
		anchor = GetComponent<tk2dCameraAnchor>();
		if (anchor.AnchorCamera == null)
		{
			anchor.AnchorCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
		}
		LoadInventory();
	}

	private void Update()
	{
		if (texts == null)
		{
			texts = GameObject.Find("TextosiTem").GetComponent<TextMeshPro>();
		}
		if (fondotexto == null)
		{
			fondotexto = GameObject.FindGameObjectWithTag("fondo").GetComponent<SpriteRenderer>();
		}
		InvetoryController();
		ShowTexts();
	}

	private void InvetoryController()
	{
		CurrentItem.sprite = items[CurrentSelected];
	}

	public void SelectObject()
	{
		GetComponent<AudioSource>().Play();
		if (CurrentSelected < items.Count - 1)
		{
			CurrentSelected++;
		}
		else if (itemsEncontrados != 0 && (bool)items[1])
		{
			CurrentSelected = 1;
		}
		else
		{
			CurrentSelected = 0;
		}
	}

	public void ActivateObject()
	{
		if (itemsEncontrados != 0)
		{
			activateHighLight = !activateHighLight;
			if (activateHighLight)
			{
				Resplandor.enabled = true;
			}
			else
			{
				Resplandor.enabled = false;
			}
		}
	}

	public void AddItems(GameObject item)
	{
		if (item.name == "Llave")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("Llave_entrada_mansion_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "palanca-inventario")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("palanca-inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "llavecocina")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("Llave_cocina_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "aguja")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("Aguja_gramofono"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "llavepiano")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("Llave_piano_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "Woods")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("woods_inventory"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "pata")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("Pata_cabra_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "Lupa")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("Lupa_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "Cizalla")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("Cizalla_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "medallon")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("Medallion_rojo_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "Martillo")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("martillo_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "Llavedorm1")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("Llave_habitacion_exclavos_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "medallonverde")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("Medallon_verde_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "pomo")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("Pomo_puerta_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "fichas")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("fichas_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "medallonazul")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("Medallon_azul_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "medallonamarillo")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("Medallon_amarillo_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "ganzua")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("Ganzua_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "Papel")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("trozo_carta_1_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "alicates")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("Alicates_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "pesa")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("Pesa_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "manivela")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("manivela_aseo_esclavos_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "llaveherramientas")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("llave_caja_herramientas_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "navaja")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("Navaja_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "papel2")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("trozo_carta_2_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
		if (item.name == "descocido")
		{
			itemsEncontrados++;
			items.Add(Resources.Load<Sprite>("trozo_carta_3_inventario"));
			CurrentSelected = itemsEncontrados;
			SaveInventory();
		}
	}

	private void ShowTexts()
	{
		if (activateHighLight)
		{
			fondotexto.enabled = true;
			texts.text = LocalizationManager.GetTermTranslation(items[CurrentSelected].name);
		}
		else
		{
			fondotexto.enabled = false;
			texts.text = string.Empty;
		}
	}

	private void GoToMenu()
	{
		gc.SaveGameStatus();
		SaveInventory();
		if (activateHighLight)
		{
			ActivateObject();
		}
		SceneManager.LoadScene("Menu");
	}

	public void SaveInventory()
	{
		ES2.Save(items, "inventario");
		ES2.Save(CurrentSelected, "current");
		ES2.Save(itemsEncontrados, "encontrados");
		Debug.Log("Guardardo inventario");
	}

	public void LoadInventory()
	{
		if (ES2.Exists("inventario"))
		{
			items = ES2.LoadList<Sprite>("inventario");
		}
		if (ES2.Exists("current"))
		{
			CurrentSelected = ES2.Load<int>("current");
		}
		if (ES2.Exists("encontrados"))
		{
			itemsEncontrados = ES2.Load<int>("encontrados");
		}
	}
}
