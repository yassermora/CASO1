using System.Collections.Generic;
using CasoPractico1.Abstracciones.AccesoADatos.Citas.ReservaAdministrativa;
using CasoPractico1.Abstracciones.LogicaDeNegocio.Citas.ReservaAdministrativa;
using CasoPractico1.Abstracciones.ModelosParaUI;

namespace CasoPractico1.LogicaDeNegocio.Citas.ReservaAdministrativa
{
	public class ReservaAdministrativaLN : IReservaAdministrativaLN
	{
		private IReservaAdministrativaAD _elAccesoADatos;

		public ReservaAdministrativaLN()
		{
			_elAccesoADatos = new AccesoADatos.Citas.ReservaAdministrativa.ReservaAdministrativaAD();
		}

		public List<CitasDTO> Obtener(int? idServicio)
		{
			return _elAccesoADatos.Obtener(idServicio);
		}
	}
}