using Hybrsoft.EnterpriseManager.Configuration;
using Hybrsoft.EnterpriseManager.Extensions;
using Hybrsoft.EnterpriseManager.Views.SplashScreen;
using Hybrsoft.Enums;
using Hybrsoft.UI.Windows.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Windowing;
using Microsoft.Windows.AppLifecycle;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Windows.Graphics;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Hybrsoft.EnterpriseManager
{
	/// <summary>
	/// Provides application-specific behavior to supplement the default Application class.
	/// </summary>
	public partial class App : Application, IDisposable
	{
		private Window m_window;
		private ExtendedSplash splash_Screen;
		private bool disposedValue;
		private bool _closeLogInProgress;
		private bool _allowWindowClose;
		private const int SplashWindowWidth = 1024;
		private const int SplashWindowHeight = 640;

		/// <summary>
		/// Initializes the singleton application object.  This is the first line of authored code
		/// executed, and as such is the logical equivalent of main() or WinMain().
		/// </summary>
		public App()
		{
			this.InitializeComponent();

			this.UnhandledException += OnUnhandledException;
		}

		/// <summary>
		/// Invoked when the application is launched.
		/// </summary>
		/// <param name="args">Details about the launch request and process.</param>
		protected override async void OnLaunched(LaunchActivatedEventArgs args)
		{
			AppActivationArguments activatedArgs = AppInstance.GetCurrent().GetActivatedEventArgs();
			await ActivateAsync(activatedArgs.Data as Windows.ApplicationModel.Activation.IActivatedEventArgs);
		}

		/// <summary>
		/// Invoked when the application is activated.
		/// </summary>
		private async Task ActivateAsync(Windows.ApplicationModel.Activation.IActivatedEventArgs args)
		{
			splash_Screen = new ExtendedSplash();
			splash_Screen.AppWindow.Resize(new SizeInt32
			{
				Width = SplashWindowWidth,
				Height = SplashWindowHeight
			});
			await splash_Screen.SetWindowPositionToCenterAsync();
			splash_Screen.Activate();
			splash_Screen.Closed += (_, _) => { ServiceLocator.DisposeByViewID(splash_Screen.AppWindow.Id.Value); };
			await Task.Yield();
			IProgress<StartupProgress> progress = new Progress<StartupProgress>(splash_Screen.ReportProgress);

			await Startup.InitializeCoreAsync(progress);

			var connectionConfigurationService = ServiceLocator.Current.GetService<IConnectionConfigurationService>();
			var resourceService = ServiceLocator.Current.GetService<IResourceService>();
			progress.Report(new StartupProgress(50, resourceService.GetString(ResourceFiles.InfoMessages, "Startup_CheckingDatabaseConnection")));
			var connectionResult = await connectionConfigurationService.TestCurrentAsync();
			if (!connectionResult.Succeeded)
			{
				progress.Report(new StartupProgress(60, resourceService.GetString(ResourceFiles.InfoMessages, "Startup_WaitingForDatabaseConfiguration"), true));
				if (!await splash_Screen.ShowConnectionSetupAsync())
				{
					splash_Screen.Close();
					Exit();
					return;
				}
			}

			await Startup.InitializeDatabaseAsync(progress);

			m_window = new MainWindow(args);
			m_window.AppWindow.Closing += OnClosing;
			m_window.SetDefaultIcon();
			var settingsService = ServiceLocator.Current.GetService<ISettingsService>();
			m_window.SetWindowSize(settingsService.WindowSize, settingsService);
			await m_window.SetWindowPositionToCenterAsync();
			m_window.SetWindowMaximized(settingsService.IsWindowMaximized);
			m_window.TrackWindowMaximizedState(settingsService);
			m_window.Activate();

			await ((MainWindow)m_window).InitializationTask;
			splash_Screen.Close();
		}

		private async void OnClosing(AppWindow sender, AppWindowClosingEventArgs e)
		{
			if (_allowWindowClose)
			{
				return;
			}

			e.Cancel = true;
			if (_closeLogInProgress)
			{
				return;
			}

			_closeLogInProgress = true;
			try
			{
				var logService = ServiceLocator.Current.GetService<ILogService>();
				await logService.WriteAsync(LogType.Information, "App", "Closing", "Application End", "Application ended.");
			}
			catch (Exception ex)
			{
				Debug.WriteLine($"Failed to write application shutdown log: {ex}");
			}
			finally
			{
				_allowWindowClose = true;
				m_window.Close();
			}
		}

		/// <summary>
		/// Invoked when the application is unhandled exception.
		/// </summary>
		private void OnUnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
		{
			var logService = ServiceLocator.Current.GetService<ILogService>();
			logService.WriteAsync(LogType.Error, "App", "UnhandledException", e.Message, e.Exception.ToString());
		}

		#region Dispose
		protected virtual void Dispose(bool disposing)
		{
			if (!disposedValue)
			{
				if (disposing){ }
				disposedValue = true;
			}
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}
		#endregion
	}
}
