namespace UnityEngine.Recorder
{
	public class TInputFilter<T> : InputFilter
	{
		public TInputFilter(string title)
			: base(title, typeof(T))
		{
		}
	}
}
