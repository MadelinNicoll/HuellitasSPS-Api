using HuellitasSPS.Domain.Entities;

namespace HuellitasSPS.Application.Interfaces;

public interface IEspecieRepository
{
	Task<IEnumerable<Especie>> GetAllAsync(CancellationToken cancellationToken = default);
}