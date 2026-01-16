using UnityEngine;

public class touchzone : MonoBehaviour
{
	private tk2dSprite zone;

	public float cantidadMov = 1f;

	public float speedAlpha = 2f;

	public float center = 1f;

	private void Start()
	{
		zone = base.gameObject.GetComponent<tk2dSprite>();
	}

	private void FixedUpdate()
	{
		zone.color = new Color(253f, 255f, 137f, cantidadMov * Mathf.Cos(Time.time * speedAlpha) + center);
	}
}
