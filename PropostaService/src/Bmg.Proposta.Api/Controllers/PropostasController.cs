using Bmg.Proposta.Application.UseCases.V1.CriarProposta;
using Bmg.Proposta.Application.UseCases.V1.AlterarStatusProposta;
using Bmg.Proposta.Application.Responses;
using Bmg.Proposta.Application.UseCases.V1.ListarPropostas;
using Bmg.Proposta.Application.UseCases.V1.ObterProposta;
using Bmg.Proposta.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;

namespace Bmg.Proposta.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class PropostasController(
    IMediator mediator,
    ILogger<PropostasController> logger,
    IValidator<CriarPropostaRequest> criarPropostaValidator,
    IValidator<AlterarStatusPropostaRequest> alterarStatusValidator,
    IValidator<ListarPropostasQuery> listarPropostasValidator) : ControllerBase
{
    /// <summary>
    /// Lista todas as propostas ou filtra por status/CPF
    /// </summary>
    /// <param name="status">Status da proposta (1=EmAnalise, 2=Aprovada, 3=Rejeitada)</param>
    /// <param name="cpf">CPF do segurado</param>
    /// <returns>Lista de propostas</returns>
    [HttpGet("Obter"), MapToApiVersion("1.0")]
    [ProducesResponseType(typeof(IEnumerable<PropostaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<PropostaResponse>>> ListarPropostas(
        [FromQuery] int? status = null,
        [FromQuery] string cpf = "",
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = new ListarPropostasQuery
            {
                Status = status,
                CpfSegurado = cpf
            };

            await listarPropostasValidator.ValidateAndThrowAsync(query, cancellationToken);

            var propostas = await mediator.Send(query, cancellationToken);
            return Ok(propostas);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Parâmetros inválidos para listagem de propostas");
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Obtém uma proposta específica por ID
    /// </summary>
    /// <param name="id">ID da proposta</param>
    /// <returns>Proposta encontrada</returns>
    [HttpGet("Obter/{id:guid}"), MapToApiVersion("1.0")]
    [ProducesResponseType(typeof(PropostaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PropostaResponse>> ObterProposta(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var query = new ObterPropostaQuery(id);
        var proposta = await mediator.Send(query, cancellationToken);

        if (proposta == null)
            return NotFound($"Proposta com ID {id} não encontrada");

        return Ok(proposta);
    }

    /// <summary>
    /// Cria uma nova proposta de seguro
    /// </summary>
    /// <param name="dto">Dados da proposta</param>
    /// <returns>Proposta criada</returns>
    [HttpPost("Criar"), MapToApiVersion("1.0")]
    [ProducesResponseType(typeof(PropostaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PropostaResponse>> CriarProposta(
        [FromBody] CriarPropostaRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await criarPropostaValidator.ValidateAndThrowAsync(request, cancellationToken);

            var command = new CriarPropostaCommand
            {
                NomeSegurado = request.NomeSegurado,
                CpfSegurado = request.CpfSegurado,
                ValorSeguro = request.ValorSeguro,
                TipoSeguro = request.TipoSeguro
            };

            var proposta = await mediator.Send(command, cancellationToken);

            return CreatedAtAction(
                nameof(ObterProposta),
                new { id = proposta.Id },
                proposta);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Dados inválidos para criação de proposta");
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Altera o status de uma proposta
    /// </summary>
    /// <param name="id">ID da proposta</param>
    /// <param name="dto">Novo status</param>
    /// <returns>Resultado da operação</returns>
    [HttpPut("Atualizar/{id:guid}/status"), MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AlterarStatusProposta(
        Guid id,
        [FromBody] AlterarStatusPropostaRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await alterarStatusValidator.ValidateAndThrowAsync(request, cancellationToken);

            var command = new AlterarStatusPropostaCommand
            {
                PropostaId = id,
                NovoStatus = (StatusProposta)request.NovoStatus
            };

            var sucesso = await mediator.Send(command, cancellationToken);

            if (!sucesso)
                return NotFound($"Proposta com ID {id} não encontrada");

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Status inválido para proposta {PropostaId}", id);
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning(ex, "Operação inválida para proposta {PropostaId}", id);
            return BadRequest(ex.Message);
        }
    }
}