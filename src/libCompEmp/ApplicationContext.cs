using System.Collections.ObjectModel;

namespace libCompEmp;

public class ApplicationContext : IDisposable
{
	public ObservableCollection<Company> Companies { get; }
	private bool _isDisposed;

	public ApplicationContext()
	{
		Companies = new ObservableCollection<Company>();
	}

	public void Dispose()
	{
		if (_isDisposed) return;

		_isDisposed = true;
		GC.SuppressFinalize(this);
	}
}
