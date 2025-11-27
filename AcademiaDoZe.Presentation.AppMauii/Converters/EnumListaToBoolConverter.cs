using AcademiaDoZe.Application.Enums;
using AcademiaDoZe.Presentation.AppMauii.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcademiaDoZe.Presentation.AppMauii.Converters
{
	public class EnumListaToBoolConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value is List<EAppMatriculaRestricoes> lista &&
				parameter is EAppMatriculaRestricoes item)
			{
				return lista.Contains(item);
			}

			return false;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (parameter is not EAppMatriculaRestricoes item)
				return null;

			// value é o bool do CheckBox
			return (bool)value ? item : null;
		}
	}
}
