using UnityEngine;

public class FixRotation : MonoBehaviour
{
	public bool rotate;

	private void Update()
	{
		if (rotate)
		{
			base.transform.rotation = Quaternion.identity;
		}
	}
}
