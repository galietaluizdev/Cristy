using System.Globalization;
using Cristy.Aplicacao.Interfaces;
using Cristy.Aplicacao.Models.Consulta.Requisicao;
using Cristy.Aplicacao.Models.Consulta.Resposta;
using Cristy.Dominio.Entidades;
using Cristy.Dominio.Enumeradores;
using Cristy.Dominio.Interfaces;

namespace Cristy.Aplicacao;

public class ConsultaAplicacao(
    IConsultaRepositorio consultaRepositorio,
    IDentistaRepositorio dentistaRepositorio,
    IPacienteRepositorio pacienteRepositorio,
    TimeProvider timeProvider) : IConsultaAplicacao
{
    readonly IConsultaRepositorio _consultaRepositorio = consultaRepositorio;
    readonly IDentistaRepositorio _dentistaRepositorio = dentistaRepositorio;
    readonly IPacienteRepositorio _pacienteRepositorio = pacienteRepositorio;
    readonly TimeProvider _timeProvider = timeProvider;
    static readonly TimeZoneInfo _fusoBrasilia = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    #region Regras
    public async Task<IEnumerable<ConsultaResumoDTO>> ListarResumoAsync(bool ativo)
    {
        var pLista = await _consultaRepositorio.ListarResumoAsync(ativo);
        var resposta = pLista.Select(d => new ConsultaResumoDTO
        {
            Id = d.Id,
            DataConsulta = d.DataConsulta,
            PacienteId = d.PacienteId,
            DentistaId = d.DentistaId,
            PacienteNome = d.Paciente.Nome,
            DentistaNome = d.Dentista.Nome,
            Status = d.Status.ToString()
        }).ToList();

        return resposta;
    }
    public async Task AtualizarAsync(ConsultaAtualizarDTO d)
    {
        ValidarId(d.Id);

        var banco = await _consultaRepositorio.ObterAsync(d.Id) ?? throw new Exception("Consulta não encontrado");

        var validado = new Consulta() // conversao para validação
        {
            Id = d.Id,
            DataConsulta = d.DataConsulta,
            Descricao = d.Descricao
        };
        await ValidacaoGeral(validado, banco.DataConsulta); // valida antes de sobrescrever a data gravada

        banco.Id = d.Id;
        banco.DataConsulta = d.DataConsulta;
        banco.Descricao = d.Descricao;

        await _consultaRepositorio.AtualizarAsync(banco);
    }
    public async Task<int> CadastrarAsync(ConsultaCadastrarDTO d)
    {

        await ValidarExistencia(d.PacienteId, d.DentistaId);

        var consulta = new Consulta()
        {
            DataConsulta = d.DataConsulta,
            PacienteId = d.PacienteId,
            DentistaId = d.DentistaId,
            Descricao = d.Descricao,
        };

        await ValidacaoGeral(consulta);

        var id = await _consultaRepositorio.CadastrarAsync(consulta);

        return id;
    }
    public async Task<ConsultaRespostaDTO> ObterAsync(int Id)
    {
        var d = await _consultaRepositorio.ObterAsync(Id) ?? throw new Exception("Consulta não encontrada");

        var resposta = new ConsultaRespostaDTO()
        {
            Id = d.Id,
            DataConsulta = d.DataConsulta,
            DentistaId = d.DentistaId,
            PacienteId = d.PacienteId,
            PacienteNome = d.Paciente.Nome,
            DentistaNome = d.Dentista.Nome,
            Descricao = d.Descricao,
            HistoricoProcessado = d.HistoricoProcessado,
            InformacoesRelevantes = d.InformacoesRelevantes,
            Status = d.Status.ToString(),
            Ativo = d.Ativo
        };
        return resposta;
    }
    public async Task DefinirSituacaoAsync(bool ativo, int Id)
    {
        var consulta = await _consultaRepositorio.ObterAsync(Id) ?? throw new Exception("Paciente não encontrado");

        consulta.DefinirSituacaoAsync(ativo);

        await _consultaRepositorio.AtualizarAsync(consulta);
    }

    #endregion
    #region Validação
    private async Task ValidarExistencia(int PacienteId, int DentistaId)
    {
        if (!await _dentistaRepositorio.ExisteAsync(DentistaId))
            throw new Exception("Dentista não encontrado");

        if (!await _pacienteRepositorio.ExisteAsync(PacienteId))
            throw new Exception("Paciente não encontrado");
    }
    private async Task ValidacaoGeral(Consulta c, DateOnly? dataGravada = null)
    {
        if (c == null)
        {
            throw new Exception("Consulta não pode ser vazio");
        }
        ValidarData(c.DataConsulta, dataGravada);

        if (c.PacienteId < 0)
        {
            throw new Exception("Id do Paciente não pode ser vazio");
        }
        if (c.DentistaId < 0)
        {
            throw new Exception("Id do Dentista não pode ser vazio");
        }
        if (string.IsNullOrEmpty(c.Descricao))
        {
            throw new Exception("Descrição invalida não pode ser vazio");
        }
    }
    private void ValidarData(DateOnly data, DateOnly? dataGravada)
    {
        var agora = TimeZoneInfo.ConvertTime(_timeProvider.GetUtcNow(), _fusoBrasilia);
        var hoje = DateOnly.FromDateTime(agora.DateTime);
        var limite = hoje.AddYears(-5);

        // data futura é sempre recusada; anterior ao limite só passa se for a já gravada
        if (data > hoje || (data < limite && data != dataGravada))
        {
            var limiteTexto = limite.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            throw new Exception($"A data da consulta deve estar entre {limiteTexto} e hoje.");
        }
    }
    private static void ValidarId(int Id)
    {
        if (Id <= 0)
        {
            throw new Exception("ID invalido");
        }
    }

    #endregion

}