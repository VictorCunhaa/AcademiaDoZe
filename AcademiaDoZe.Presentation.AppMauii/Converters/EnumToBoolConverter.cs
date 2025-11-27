using AcademiaDoZe.Application.Enums;
using System.Collections.ObjectModel;
using System.Globalization;

namespace AcademiaDoZe.Presentation.AppMauii.Converters
{
	public class EnumToBoolConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value is List<EAppMatriculaRestricoes> selecionados &&
				parameter is EAppMatriculaRestricoes item)
			{
				return selecionados.Contains(item);
			}

			return false;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (parameter is not EAppMatriculaRestricoes item ||
				value is not bool isChecked)
				return null;

			return new Tuple<EAppMatriculaRestricoes, bool>(item, isChecked);
		}
	}
}
