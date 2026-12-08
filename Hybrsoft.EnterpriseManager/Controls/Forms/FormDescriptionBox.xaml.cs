using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Hybrsoft.EnterpriseManager.Controls
{
	public sealed partial class FormDescriptionBox : UserControl
	{
		public FormDescriptionBox()
		{
			InitializeComponent();
			InputField.VisualStateChanged += OnInputVisualStateChanged;
			UpdateCounterVisibility(InputField.VisualState);
			UpdateCharacterCount();
		}

		public object Header
		{
			get { return GetValue(HeaderProperty); }
			set { SetValue(HeaderProperty, value); }
		}

		public static readonly DependencyProperty HeaderProperty =
			DependencyProperty.Register(nameof(Header), typeof(object), typeof(FormDescriptionBox), new PropertyMetadata(null));

		public string Text
		{
			get { return (string)GetValue(TextProperty); }
			set { SetValue(TextProperty, value); }
		}

		public static readonly DependencyProperty TextProperty =
			DependencyProperty.Register(nameof(Text), typeof(string), typeof(FormDescriptionBox), new PropertyMetadata(string.Empty, OnCounterInputChanged));

		public int MaxLength
		{
			get { return (int)GetValue(MaxLengthProperty); }
			set { SetValue(MaxLengthProperty, value); }
		}

		public static readonly DependencyProperty MaxLengthProperty =
			DependencyProperty.Register(nameof(MaxLength), typeof(int), typeof(FormDescriptionBox), new PropertyMetadata(0, OnCounterInputChanged));

		public FormEditMode Mode
		{
			get { return (FormEditMode)GetValue(ModeProperty); }
			set { SetValue(ModeProperty, value); }
		}

		public static readonly DependencyProperty ModeProperty =
			DependencyProperty.Register(nameof(Mode), typeof(FormEditMode), typeof(FormDescriptionBox), new PropertyMetadata(FormEditMode.Auto));

		private static void OnCounterInputChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
		{
			((FormDescriptionBox)sender).UpdateCharacterCount();
		}

		private void OnInputTextChanged(object sender, TextChangedEventArgs args)
		{
			UpdateCharacterCount();
		}

		private void OnInputVisualStateChanged(object sender, FormVisualState visualState)
		{
			UpdateCounterVisibility(visualState);
		}

		private void UpdateCounterVisibility(FormVisualState visualState)
		{
			CharacterCount.Visibility = visualState is FormVisualState.Ready or FormVisualState.Focused
				? Visibility.Visible
				: Visibility.Collapsed;
		}

		private void UpdateCharacterCount()
		{
			if (CharacterCount == null || InputField == null)
			{
				return;
			}

			int length = InputField.Text?.Length ?? 0;
			if (MaxLength <= 0)
			{
				CharacterCount.Text = length.ToString();
				VisualStateManager.GoToState(this, "Normal", false);
				return;
			}

			CharacterCount.Text = $"{length}/{MaxLength}";

			if (length >= MaxLength)
			{
				VisualStateManager.GoToState(this, "LimitReached", false);
			}
			else
			{
				bool isNearLimit = (long)length * 100 >= (long)MaxLength * 90;
				VisualStateManager.GoToState(this, isNearLimit ? "NearLimit" : "Normal", false);
			}
		}
	}
}
