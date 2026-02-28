using System.Collections.Generic;
using CasoPractico1.Abstracciones.ModelosParaUI;

namespace CasoPractico1.Abstracciones.AccesoADatos.Citas.ReservaAdministrativa
{
	public interface IReservaAdministrativaAD
	{
		List<CitasDTO> Obtener(int? idServicio);
	}
}