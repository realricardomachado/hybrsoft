namespace Hybrsoft.UI.Windows.ViewModels
{
	public class CategoryDetailsArgs
	{
		public static CategoryDetailsArgs CreateDefault() => new();

		public long CategoryID { get; set; }

		public bool IsNew => CategoryID <= 0;
	}
}
