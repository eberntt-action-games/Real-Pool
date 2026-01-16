using UnityEngine;

public class NoInventory : MonoBehaviour
{
	public SpriteRenderer inventario;

	public GameObject nextItem;

	public SpriteRenderer inventarioItem;

	public SpriteRenderer resplandor;

	public GameObject Menu;

	private void Start()
	{
		if (Application.loadedLevelName == "Menu")
		{
			inventario.enabled = false;
			nextItem.GetComponent<Collider2D>().enabled = false;
			inventarioItem.enabled = false;
			Menu.GetComponent<Collider2D>().enabled = false;
			resplandor.enabled = false;
			resplandor.GetComponent<Collider2D>().enabled = false;
		}
	}

	private void OnLevelWasLoaded(int level)
	{
		switch (level)
		{
		case 0:
			inventario.enabled = false;
			nextItem.GetComponent<Collider2D>().enabled = false;
			inventarioItem.enabled = false;
			Menu.GetComponent<Collider2D>().enabled = false;
			resplandor.enabled = false;
			resplandor.GetComponent<Collider2D>().enabled = false;
			break;
		case 8:
			inventario.enabled = false;
			nextItem.GetComponent<Collider2D>().enabled = false;
			inventarioItem.enabled = false;
			Menu.GetComponent<Collider2D>().enabled = false;
			resplandor.enabled = false;
			resplandor.GetComponent<Collider2D>().enabled = false;
			break;
		case 7:
			inventario.enabled = false;
			nextItem.GetComponent<Collider2D>().enabled = false;
			inventarioItem.enabled = false;
			Menu.GetComponent<Collider2D>().enabled = false;
			resplandor.enabled = false;
			resplandor.GetComponent<Collider2D>().enabled = false;
			break;
		case 3:
			inventario.enabled = false;
			nextItem.GetComponent<Collider2D>().enabled = false;
			inventarioItem.enabled = false;
			Menu.GetComponent<Collider2D>().enabled = false;
			resplandor.enabled = false;
			resplandor.GetComponent<Collider2D>().enabled = false;
			break;
		case 2:
			inventario.enabled = false;
			nextItem.GetComponent<Collider2D>().enabled = false;
			inventarioItem.enabled = false;
			Menu.GetComponent<Collider2D>().enabled = false;
			resplandor.enabled = false;
			resplandor.GetComponent<Collider2D>().enabled = false;
			break;
		case 4:
			inventario.enabled = false;
			nextItem.GetComponent<Collider2D>().enabled = false;
			inventarioItem.enabled = false;
			Menu.GetComponent<Collider2D>().enabled = false;
			resplandor.enabled = false;
			resplandor.GetComponent<Collider2D>().enabled = false;
			break;
		case 5:
			inventario.enabled = false;
			nextItem.GetComponent<Collider2D>().enabled = false;
			inventarioItem.enabled = false;
			Menu.GetComponent<Collider2D>().enabled = false;
			resplandor.enabled = false;
			resplandor.GetComponent<Collider2D>().enabled = false;
			break;
		case 6:
			inventario.enabled = false;
			nextItem.GetComponent<Collider2D>().enabled = false;
			inventarioItem.enabled = false;
			Menu.GetComponent<Collider2D>().enabled = false;
			resplandor.enabled = false;
			resplandor.GetComponent<Collider2D>().enabled = false;
			break;
		case 53:
			inventario.enabled = false;
			nextItem.GetComponent<Collider2D>().enabled = false;
			inventarioItem.enabled = false;
			Menu.GetComponent<Collider2D>().enabled = false;
			resplandor.enabled = false;
			resplandor.GetComponent<Collider2D>().enabled = false;
			break;
		case 54:
			inventario.enabled = false;
			nextItem.GetComponent<Collider2D>().enabled = false;
			inventarioItem.enabled = false;
			Menu.GetComponent<Collider2D>().enabled = false;
			resplandor.enabled = false;
			resplandor.GetComponent<Collider2D>().enabled = false;
			break;
		case 55:
			inventario.enabled = false;
			nextItem.GetComponent<Collider2D>().enabled = false;
			inventarioItem.enabled = false;
			Menu.GetComponent<Collider2D>().enabled = false;
			resplandor.enabled = false;
			resplandor.GetComponent<Collider2D>().enabled = false;
			break;
		default:
			inventario.enabled = true;
			nextItem.GetComponent<Collider2D>().enabled = true;
			inventarioItem.enabled = true;
			Menu.GetComponent<Collider2D>().enabled = true;
			resplandor.GetComponent<Collider2D>().enabled = true;
			break;
		}
	}
}
