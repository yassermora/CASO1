using System.Collections.Generic;
using System.Linq;
using CasoPractico1.Abstracciones.AccesoADatos.Citas.ReservaAdministrativa;
using CasoPractico1.Abstracciones.ModelosParaUI;
using CasoPractico1.AccesoADatos.Modelos;
using Inventario.AccesoADatos;

namespace CasoPractico1.AccesoADatos.Citas.ReservaAdministrativa
{
	public class ReservaAdministrativaAD : IReservaAdministrativaAD
	{
		private Contexto _elContexto;

		public ReservaAdministrativaAD()
		{
			_elContexto = new Contexto();
		}

		public List<CitasDTO> Obtener(int? idServicio)
		{
			var query = from citas in _elContexto.Citas
						select new CitasDTO
						{
							Id = citas.Id,
							NombreDeLaPersona = citas.NombreDeLaPersona,
							Identificacion = citas.Identificacion,
							Telefono = citas.Telefono,
							Correo = citas.Correo,
							FechaNacimiento = citas.FechaNacimiento,
							MontoTotal = citas.MontoTotal,
							FechaDeLaCita = citas.FechaDeLaCita,
							FechaDeRegistro = citas.FechaDeRegistro
						};

			if (idServicio.HasValue)
			{
				query = query.Where(c => c.IdServicio == idServicio.Value);
			}

			return query.ToList();
		}
	}
}