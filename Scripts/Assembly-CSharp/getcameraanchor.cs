using UnityEngine;

public class getcameraanchor : MonoBehaviour
{
	private tk2dCameraAnchor anchor;

	private void Awake()
	{
		anchor = GetComponent<tk2dCameraAnchor>();
		if (anchor.AnchorCamera == null)
		{
			anchor.AnchorCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
		}
	}
}
