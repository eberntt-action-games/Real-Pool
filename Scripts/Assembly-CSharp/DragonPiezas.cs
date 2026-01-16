using UnityEngine;

public class DragonPiezas : MonoBehaviour
{
	public int mypos;

	public bool colocada;

	public bool colisiona;

	private void OnTriggerStay2D(Collider2D other)
	{
		if (other.name == "r0")
		{
			mypos = 0;
		}
		else if (other.name == "r1")
		{
			mypos = 1;
		}
		else if (other.name == "r2")
		{
			mypos = 2;
		}
		else if (other.name == "r3")
		{
			mypos = 3;
		}
		else if (other.name == "r4")
		{
			mypos = 4;
		}
		else if (other.name == "r5")
		{
			mypos = 5;
		}
		else if (other.name == "r6")
		{
			mypos = 6;
		}
		else if (other.name == "r7")
		{
			mypos = 7;
		}
		else if (other.name == "r8")
		{
			mypos = 8;
		}
		else if (other.name == "r9")
		{
			mypos = 9;
		}
		else if (other.name == "r10")
		{
			mypos = 10;
		}
		else if (other.name == "r11")
		{
			mypos = 11;
		}
		else if (other.name == "r12")
		{
			mypos = 12;
		}
		else if (other.name == "r13")
		{
			mypos = 13;
		}
		else if (other.name == "r14")
		{
			mypos = 14;
		}
		else if (other.name == "r15")
		{
			mypos = 15;
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		colisiona = false;
	}
}
