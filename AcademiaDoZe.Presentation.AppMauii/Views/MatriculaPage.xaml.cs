using AcademiaDoZe.Application.Enums;
using AcademiaDoZe.Presentation.AppMauii.ViewModels;

namespace AcademiaDoZe.Presentation.AppMauii.Views;

public partial class MatriculaPage : ContentPage
{
	public MatriculaPage(MatriculaViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();

		if (BindingContext is MatriculaViewModel viewModel)

		{
			await viewModel.InitializeAsync();
		}
	}
	//private void CheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
	//{
	//	var check = (CheckBox)sender;
	//	var item = (EAppMatriculaRestricoes)check.BindingContext;

	//	var vm = BindingContext as MatriculaViewModel;
	//	vm?.UpdateRestricao(item, e.Value);
	//}

	//private void OnRestricaoChanged(object sender, CheckedChangedEventArgs e)
	//{
	//	var checkbox = (CheckBox)sender;
	//	var item = (EAppMatriculaRestricoes)checkbox.BindingContext;

	//	var vm = (MatriculaViewModel)BindingContext;
	//	vm.UpdateRestricao(item, e.Value);
	//}
}