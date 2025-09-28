using Bmg.Proposta.Application.Responses;
using Bmg.Proposta.Domain.Entities;
using Bmg.Proposta.Domain.Enums;
using Bmg.Proposta.Domain.Interfaces;
using MediatR;

namespace Bmg.Proposta.Application.UseCases.V1.CriarProposta;

public class CriarPropostaCommandHandler(IPropostaRepository propostaRepository) : IRequestHandler<CriarPropostaCommand, PropostaResponse>
{

    public async Task<PropostaResponse> Handle(CriarPropostaCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<TipoSeguro>(request.TipoSeguro, out var tipoSeguro))
            throw new ArgumentException($"Tipo de seguro inválido: {request.TipoSeguro}");

        var proposta = new PropostaEntity(
            request.NomeSegurado,
            request.CpfSegurado,
            request.ValorSeguro,
            tipoSeguro);

        await propostaRepository.AdicionarAsync(proposta, cancellationToken);

        return new PropostaResponse
        {
            Id = proposta.Id,
            NomeSegurado = proposta.NomeSegurado,
            CpfSegurado = proposta.CpfSegurado,
            ValorSeguro = proposta.ValorSeguro,
            TipoSeguro = proposta.TipoSeguro.ToString(),
            Status = proposta.Status.ToString(),
            DataCriacao = proposta.DataCriacao,
            DataAtualizacao = proposta.DataAtualizacao
        };
    }
}