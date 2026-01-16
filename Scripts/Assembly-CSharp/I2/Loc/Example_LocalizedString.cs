using UnityEngine;

namespace I2.Loc
{
	public class Example_LocalizedString : MonoBehaviour
	{
		public LocalizedString _MyLocalizedString;

		public string _NormalString;

		[TermsPopup("")]
		public string _StringWithTermPopup;

		public void Start()
		{
			_MyLocalizedString = "Term1";
			Debug.Log(_MyLocalizedString);
			_MyLocalizedString = "Term2";
			string message = _MyLocalizedString;
			Debug.Log(message);
		}
	}
}
