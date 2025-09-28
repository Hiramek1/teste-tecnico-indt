using Bmg.Contratacao.Application.UseCases.V1.CriarContratacao;
using Bmg.Contratacao.Application.Responses;
using Bmg.Contratacao.Application.UseCases.V1.ListarContratacoes;
using Bmg.Contratacao.Application.UseCases.V1.ObterContratacao;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;

namespace Bmg.Contratacao.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class ContratacoesController(
    IMediator mediator,
    ILogger<ContratacoesController> logger,
    IValidator<CriarContratacaoRequest> criarContratacaoValidator,
    IValidator<ListarContratacoesQuery> listarContratacoesValidator) : ControllerBase
{
    /// <summary>
    /// Lista todas as contratações ou filtra por status/proposta
    /// </summary>
    /// <param name="status">Status do contrato (1=Ativo, 2=Cancelado, 3=Suspenso, 4=Vencido)</param>
    /// <param name="propostaId">ID da proposta</param>
    /// <returns>Lista de contratações</returns>
    [HttpGet("Obter"), MapToApiVersion("1.0")]
    [ProducesResponseType(typeof(IEnumerable<ContratacaoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<ContratacaoResponse>>> ListarContratacoes(
        [FromQuery] int? status = null,
        [FromQuery] Guid? propostaId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = new ListarContratacoesQuery
            {
                Status = status,
                PropostaId = propostaId
            };

            await listarContratacoesValidator.ValidateAndThrowAsync(query, cancellationToken);

            var contratacoes = await mediator.Send(query, cancellationToken);
            return Ok(contratacoes);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Parâmetros inválidos para listagem de contratações");
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Obtém uma contratação específica por ID
    /// </summary>
    /// <param name="id">ID da contratação</param>
    /// <returns>Contratação encontrada</returns>
    [HttpGet("Obter/{id:guid}"), MapToApiVersion("1.0")]
    [ProducesResponseType(typeof(ContratacaoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContratacaoResponse>> ObterContratacao(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var query = new ObterContratacaoQuery(id);
        var contratacao = await mediator.Send(query, cancellationToken);

        if (contratacao == null)
            return NotFound($"Contratação com ID {id} não encontrada");

        return Ok(contratacao);
    }

    /// <summary>
    /// Cria uma nova contratação para uma proposta aprovada
    /// </summary>
    /// <param name="dto">Dados da contratação</param>
    /// <returns>Contratação criada</returns>
    [HttpPost("Criar"), MapToApiVersion("1.0")]
    [ProducesResponseType(typeof(ContratacaoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ContratacaoResponse>> CriarContratacao(
        [FromBody] CriarContratacaoRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await criarContratacaoValidator.ValidateAndThrowAsync(request, cancellationToken);

            var command = new CriarContratacaoCommand
            {
                PropostaId = request.PropostaId,
                ValorPremio = request.ValorPremio,
                DataInicioVigencia = request.DataInicioVigencia,
                DataFimVigencia = request.DataFimVigencia
            };

            var contratacao = await mediator.Send(command, cancellationToken);

            return CreatedAtAction(
                nameof(ObterContratacao),
                new { id = contratacao.Id },
                contratacao);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Dados inválidos para criação de contratação");
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning(ex, "Operação inválida para contratação da proposta {PropostaId}", request.PropostaId);
            return BadRequest(ex.Message);
        }
    }
}