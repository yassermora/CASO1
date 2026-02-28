using System.Collections.Generic;
using CasoPractico1.Abstracciones.ModelosParaUI;

namespace CasoPractico1.Abstracciones.LogicaDeNegocio.Citas.ReservaAdministrativa
{
	public interface IReservaAdministrativaLN
	{
		List<CitasDTO> Obtener(int? idServicio);
	}
}