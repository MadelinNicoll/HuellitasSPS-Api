using HuellitasSPS.Application.Interfaces;
using HuellitasSPS.Domain.Entities;
using HuellitasSPS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HuellitasSPS.Infrastructure.Repositories;

public class EspecieRepository : IEspecieRepository
{
	private readonly HuellitasDbContext _context;

	public EspecieRepository(HuellitasDbContext context)
	{
		_context = context;
	}

	public async Task<IEnumerable<Especie>> GetAllAsync(CancellationToken cancellationToken = default)
	{
		return await _context.Especies
			.AsNoTracking()
			.OrderBy(e => e.Id)
			.ToListAsync(cancellationToken);
	}
}