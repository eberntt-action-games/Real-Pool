using UnityEngine;

public class Flicker : MonoBehaviour
{
	private float random;

	public float minIntensity;

	public float maxIntensity;

	public float noise = 200f;

	public float speed = 2f;

	private void Start()
	{
		random = Random.Range(0f, noise);
	}

	private void Update()
	{
		float t = Mathf.PerlinNoise(random, Time.time * speed);
		GetComponent<Light>().intensity = Mathf.Lerp(minIntensity, maxIntensity, t);
	}
}
