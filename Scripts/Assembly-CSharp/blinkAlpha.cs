using UnityEngine;

public class blinkAlpha : MonoBehaviour
{
	private tk2dSprite cuchillo;

	public float cantidadMov = 1f;

	public float speedAlpha = 2f;

	public float center = 1f;

	private void Start()
	{
		cuchillo = base.gameObject.GetComponent<tk2dSprite>();
	}

	private void Update()
	{
		cuchillo.color = new Color(1f, 1f, 1f, cantidadMov * Mathf.Cos(Time.time * speedAlpha) + center);
	}
}
