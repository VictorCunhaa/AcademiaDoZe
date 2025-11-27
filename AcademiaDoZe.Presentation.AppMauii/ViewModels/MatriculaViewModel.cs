// MatriculaViewModel.cs
using AcademiaDoZe.Application.DTOs;
using AcademiaDoZe.Application.Enums;
using AcademiaDoZe.Application.Interfaces;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AcademiaDoZe.Presentation.AppMauii.ViewModels
{
	[QueryProperty(nameof(MatriculaId), "Id")]
	public partial class MatriculaViewModel : BaseViewModel
	{
		// listas para bind (Pickers)
		public IEnumerable<EAppMatriculaPlano> MatriculaPlanos { get; } =
			Enum.GetValues(typeof(EAppMatriculaPlano)).Cast<EAppMatriculaPlano>();

		public IEnumerable<EAppMatriculaRestricoes> MatriculaRestricoesMedicas { get; } =
			Enum.GetValues(typeof(EAppMatriculaRestricoes)).Cast<EAppMatriculaRestricoes>();

		// serviços
		private readonly IMatriculaService _matriculaService;
		private readonly IAlunoService _alunoService;

		// DTO interno
		private MatriculaDTO _matricula = new()
		{
			AlunoMatricula = new AlunoDTO
			{
				Nome = string.Empty,
				Cpf = string.Empty,
				DataNascimento = DateOnly.FromDateTime(DateTime.Today.AddYears(-18)),
				Telefone = string.Empty,
				Endereco = new LogradouroDTO
				{
					Cep = string.Empty,
					Nome = string.Empty,
					Bairro = string.Empty,
					Cidade = string.Empty,
					Estado = string.Empty,
					Pais = string.Empty
				},
				Numero = string.Empty
			},
			Plano = EAppMatriculaPlano.Mensal,
			DataInicio = DateOnly.FromDateTime(DateTime.Today),
			DataFim = DateOnly.FromDateTime(DateTime.Today.AddMonths(1)),
			Objetivo = string.Empty,
			RestricoesMedicas = EAppMatriculaRestricoes.None,
			ObservacoesRestricoes = string.Empty,
		};

		public MatriculaDTO Matricula
		{
			get => _matricula;
			set
			{
				SetProperty(ref _matricula, value);
				// sincroniza propriedades auxiliares para o XAML
				PlanoSelected = Matricula.Plano;
				_dataInicio = Matricula.DataInicio;
				RestricoesMedicasSelected = Matricula.RestricoesMedicas;
			}
		}

		private int _matriculaId;
		public int MatriculaId
		{
			get => _matriculaId;
			set => SetProperty(ref _matriculaId, value);
		}

		private bool _isEditMode;
		public bool IsEditMode
		{
			get => _isEditMode;
			set => SetProperty(ref _isEditMode, value);
		}

		// ---------- Propriedades usadas pelo XAML (facilitam recalcular data fim quando mudam) ----------
		private EAppMatriculaPlano _planoSelected;
		public EAppMatriculaPlano PlanoSelected
		{
			get => _planoSelected;
			set
			{
				if (SetProperty(ref _planoSelected, value))
				{
					// atualiza DTO e recalcula DataFim
					if (Matricula != null)
					{
						Matricula.Plano = value;
						AtualizarDataFim();
					}
				}
			}
		}

		private DateOnly _dataInicio;
		/// <summary>
		/// Bind this to the DatePicker in the XAML.
		/// </summary>
		public DateOnly DataInicio
		{
			get => _dataInicio;
			set
			{
				if (_dataInicio != value)
				{
					_dataInicio = value;
					if (Matricula != null)
					{
						Matricula.DataInicio = value;
					}
					OnPropertyChanged(nameof(DataInicio));
					AtualizarDataFim();
				}
			}
		}

		private EAppMatriculaRestricoes _restricoesMedicasSelected;
		/// <summary>
		/// Bind this to the Picker (Restricoes). It's a single enum value - assigned to Matricula.RestricoesMedicas on change.
		/// </summary>
		public EAppMatriculaRestricoes RestricoesMedicasSelected
		{
			get => _restricoesMedicasSelected;
			set
			{
				if (SetProperty(ref _restricoesMedicasSelected, value))
				{
					if (Matricula != null)
					{
						Matricula.RestricoesMedicas = value;
					}
				}
			}
		}

		// -----------------------------------------------------------------------------------------------

		public MatriculaViewModel(IMatriculaService matriculaService, IAlunoService alunoService)
		{
			_matriculaService = matriculaService ?? throw new ArgumentNullException(nameof(matriculaService));
			_alunoService = alunoService ?? throw new ArgumentNullException(nameof(alunoService));

			Title = "Detalhes da Matrícula";

			// estado inicial
			PlanoSelected = _matricula.Plano;
			_dataInicio = _matricula.DataInicio;
			_restricoesMedicasSelected = _matricula.RestricoesMedicas;
		}

		// -------------------- Comandos / Métodos --------------------

		[RelayCommand]
		private async Task CancelAsync()
		{
			await Shell.Current.GoToAsync("..");
		}

		public async Task InitializeAsync()
		{
			if (MatriculaId > 0)
			{
				IsEditMode = true;
				Title = "Editar Matrícula";
				await LoadMatriculaAsync();
			}
			else
			{
				IsEditMode = false;
				Title = "Nova Matrícula";
				// garante data inicio correta para novo
				DataInicio = DateOnly.FromDateTime(DateTime.Today);
			}
		}

		[RelayCommand]
		public async Task LoadMatriculaAsync()
		{
			if (MatriculaId <= 0)
				return;

			try
			{
				IsBusy = true;
				var matriculaData = await _matriculaService.ObterPorIdAsync(MatriculaId);

				if (matriculaData != null)
				{
					Matricula = matriculaData;
				}
			}
			catch (Exception ex)
			{
				await Shell.Current.DisplayAlert("Erro", $"Erro ao carregar matrícula: {ex.Message}", "OK");
			}
			finally
			{
				IsBusy = false;
			}
		}

		/// <summary>
		/// Recalcula Matricula.DataFim com base em PlanoSelected e DataInicio.
		/// Chamado automaticamente quando PlanoSelected ou DataInicio mudam.
		/// </summary>
		private void AtualizarDataFim()
		{
			try
			{
				var inicio = Matricula?.DataInicio ?? DateOnly.FromDateTime(DateTime.Today);

				DateOnly fim = inicio;

				switch (Matricula?.Plano)
				{
					case EAppMatriculaPlano.Mensal:
						fim = DateOnly.FromDateTime(inicio.ToDateTime(new TimeOnly()).AddMonths(1));
						break;
					case EAppMatriculaPlano.Trimestral:
						fim = DateOnly.FromDateTime(inicio.ToDateTime(new TimeOnly()).AddMonths(3));
						break;
					case EAppMatriculaPlano.Semestral:
						fim = DateOnly.FromDateTime(inicio.ToDateTime(new TimeOnly()).AddMonths(6));
						break;
					case EAppMatriculaPlano.Anual:
						fim = DateOnly.FromDateTime(inicio.ToDateTime(new TimeOnly()).AddYears(1));
						break;
					default:
						// mantém o valor atual (não altera)
						fim = Matricula?.DataFim ?? inicio;
						break;
				}

				if (Matricula != null)
				{
					Matricula.DataFim = fim;
					OnPropertyChanged(nameof(Matricula));
					OnPropertyChanged(nameof(DataInicio));
				}
			}
			catch
			{
				// não propagar exceção; log se desejar
			}
		}

		[RelayCommand]
		public async Task SaveMatriculaAsync()
		{
			if (IsBusy)
				return;

			// atualiza DTO antes de validar
			if (Matricula != null)
			{
				Matricula.Plano = PlanoSelected;
				Matricula.DataInicio = DataInicio;
				Matricula.RestricoesMedicas = RestricoesMedicasSelected;
				AtualizarDataFim();
			}

			if (!ValidateMatricula(Matricula))
				return;

			try
			{
				IsBusy = true;

				// 1) Verifica se o aluno existe
				var alunoId = Matricula.AlunoMatricula?.Id ?? 0;
				var alunoData = await _alunoService.ObterPorIdAsync(alunoId);

				if (alunoData == null)
				{
					await Shell.Current.DisplayAlert("Erro", "O Aluno informado não existe.", "OK");
					return;
				}

				// 2) Verifica matrícula ativa - impede nova matrícula se já existir ativa (exceto se for edição da mesma)
				var matriculasAtivas = await _matriculaService.ObterAtivasAsync(alunoId);
				if (matriculasAtivas != null)
				{
					var existeOutraAtiva = matriculasAtivas.Any(m =>
						m.Id != Matricula.Id
						&& m.DataFim >= DateOnly.FromDateTime(DateTime.Today));

					if (existeOutraAtiva)
					{
						await Shell.Current.DisplayAlert("Erro",
							"Já existe uma matrícula ativa para este aluno. Não é permitido criar nova matrícula enquanto houver matrícula ativa.",
							"OK");
						return;
					}
				}

				// 3) Requisito por idade: alunos entre 12 e 16 (inclusive) precisam de Laudo
				if (Matricula.AlunoMatricula?.DataNascimento != null)
				{
					var idade = CalculateAge(Matricula.AlunoMatricula.DataNascimento);
					if (idade >= 12 && idade <= 16 && Matricula.LaudoMedico == null)
					{
						await Shell.Current.DisplayAlert("Erro",
							"Alunos entre 12 e 16 anos precisam apresentar laudo médico autorizando atividades físicas.",
							"OK");
						return;
					}
				}

				// salva (adicionar ou atualizar)
				Matricula.AlunoMatricula = alunoData;

				if (IsEditMode)
				{
					await _matriculaService.AtualizarAsync(Matricula);
					await Shell.Current.DisplayAlert("Sucesso", "Matrícula atualizada com sucesso!", "OK");
				}
				else
				{
					await _matriculaService.AdicionarAsync(Matricula);
					await Shell.Current.DisplayAlert("Sucesso", "Matrícula criada com sucesso!", "OK");
				}

				await Shell.Current.GoToAsync("..");
			}
			catch (Exception ex)
			{
				await Shell.Current.DisplayAlert("Erro", $"Erro ao salvar matrícula: {ex.Message}", "OK");
			}
			finally
			{
				IsBusy = false;
			}
		}

		// util
		private static int CalculateAge(DateOnly dob)
		{
			var today = DateOnly.FromDateTime(DateTime.Today);
			int age = today.Year - dob.Year;
			if (dob > today.AddYears(-age)) age--;
			return age;
		}

		[RelayCommand]
		public async Task SearchByCpfAsync()
		{
			if (string.IsNullOrWhiteSpace(Matricula.AlunoMatricula?.Cpf))
				return;

			try
			{
				IsBusy = true;
				var alunoData = await _alunoService.ObterPorCpfAsync(Matricula.AlunoMatricula.Cpf);

				if (alunoData != null)
				{
					Matricula.AlunoMatricula = alunoData;
					// sincroniza data de nascimento / idade check etc
					OnPropertyChanged(nameof(Matricula));
					// se achar um aluno já com matrícula ativa, você pode avisar aqui também (opcional)
					await Shell.Current.DisplayAlert("Aviso", "CPF encontrado! Aluno preenchido automaticamente.", "OK");
				}
				else
				{
					await Shell.Current.DisplayAlert("Aviso", "CPF não encontrado.", "OK");
				}
			}
			catch (Exception ex)
			{
				await Shell.Current.DisplayAlert("Erro", ex.Message, "OK");
			}
			finally
			{
				IsBusy = false;
			}
		}

		[RelayCommand]
		public async Task SelecionarLaudoAsync()
		{
			try
			{
				string escolha = await Shell.Current.DisplayActionSheet("Origem da Imagem", "Cancelar", null, "Galeria", "Câmera");
				FileResult? result = null;
				if (escolha == "Galeria")
				{
					result = await FilePicker.Default.PickAsync(new PickOptions
					{
						PickerTitle = "Selecione uma imagem",
						FileTypes = FilePickerFileType.Images
					});
				}
				else if (escolha == "Câmera")
				{
					if (MediaPicker.Default.IsCaptureSupported)
						result = await MediaPicker.Default.CapturePhotoAsync();
				}

				if (result != null)
				{
					using var stream = await result.OpenReadAsync();
					using var ms = new MemoryStream();
					await stream.CopyToAsync(ms);
					Matricula.LaudoMedico = new ArquivoDTO { Conteudo = ms.ToArray() };
					OnPropertyChanged(nameof(Matricula));
				}
			}
			catch (Exception ex)
			{
				await Shell.Current.DisplayAlert("Erro", ex.Message, "OK");
			}
		}

		// Validações básicas do DTO antes de salvar
		private bool ValidateMatricula(MatriculaDTO matricula)
		{
			const string validationTitle = "Validação";

			if (matricula == null)
			{
				Shell.Current.DisplayAlert(validationTitle, "Dados da matrícula inválidos.", "OK");
				return false;
			}

			if (string.IsNullOrWhiteSpace(matricula.Objetivo))
			{
				Shell.Current.DisplayAlert(validationTitle, "Objetivo é obrigatório.", "OK");
				return false;
			}

			if (matricula.DataInicio == default)
			{
				Shell.Current.DisplayAlert(validationTitle, "Data de Início é obrigatória.", "OK");
				return false;
			}

			if (matricula.DataFim == default)
			{
				Shell.Current.DisplayAlert(validationTitle, "Data de Fim é obrigatória.", "OK");
				return false;
			}

			if (matricula.AlunoMatricula == null || matricula.AlunoMatricula.Id == 0)
			{
				Shell.Current.DisplayAlert(validationTitle, "Aluno é obrigatório.", "OK");
				return false;
			}

			// Se existirem restrições diferentes de None, exigir observações/Laudo dependendo da regra de domínio
			if (matricula.RestricoesMedicas != EAppMatriculaRestricoes.None)
			{
				// exemplo simples: exigir Observações
				if (string.IsNullOrWhiteSpace(matricula.ObservacoesRestricoes))
				{
					Shell.Current.DisplayAlert(validationTitle, "Observações sobre restrições são obrigatórias.", "OK");
					return false;
				}
			}

			return true;
		}
	}
}
