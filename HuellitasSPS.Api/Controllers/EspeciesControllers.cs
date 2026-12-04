using HuellitasSPS.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HuellitasSPS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EspeciesController : ControllerBase
{
	private readonly IEspecieRepository _especieRepository;

	public EspeciesController(IEspecieRepository especieRepository)
	{
		_especieRepository = especieRepository;
	}

	[HttpGet]
	public async Task<IActionResult> Get(CancellationToken cancellationToken)
	{
		var especies = await _especieRepository.GetAllAsync(cancellationToken);
		return Ok(especies);
	}
}