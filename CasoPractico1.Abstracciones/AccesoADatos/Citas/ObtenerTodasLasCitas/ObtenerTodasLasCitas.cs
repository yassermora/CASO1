using System.Collections.Generic;
using CasoPractico1.Abstracciones.ModelosParaUI;

namespace CasoPractico1.Abstracciones.AccesoADatos.Citas.ObtenerTodasLasCitas
{
	public interface IObtenerTodasLasCitasAD
	{
		List<CitasDTO> Obtener(int? idServicio);
	}
}