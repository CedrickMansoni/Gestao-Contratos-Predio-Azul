using GC.PA.C02.Infra.Repositorios.E01_Perfil;
using GC.PA.C02.Infra.Repositorios.E02_Funcionario;
using GC.PA.C02.Infra.Repositorios.E03_tipo_imovel;
using GC.PA.C02.Infra.Repositorios.E04_imovel;
using GC.PA.C02.Infra.Repositorios.E05_inquilino;
using GC.PA.C02.Infra.Repositorios.E06_solicitacao;
using GC.PA.C02.Infra.Repositorios.E07_contrato;
using GC.PA.C02.Infra.Repositorios.E08_sms;
using GC.PA.C02.Infra.Repositorios.E09_resposta;
using GC.PA.C02.Infra.Repositorios.E10_foto;
using GC.PA.C02.Infra.Servico.AuthService;
using GC.PA.C02.Infra.Servico.PasswordService;
using GC.PA.C02.Infra.Servico.SmsService;
using GC.PA.C03.Aplicacao.CasosUso.AuthUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.ContratoUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.ContratoUseCase.Queries;
using GC.PA.C03.Aplicacao.CasosUso.FotoUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.FotoUseCase.Queries;
using GC.PA.C03.Aplicacao.CasosUso.FuncionarioUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.FuncionarioUseCase.Queries;
using GC.PA.C03.Aplicacao.CasosUso.ImovelUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.ImovelUseCase.Queries;
using GC.PA.C03.Aplicacao.CasosUso.InquilinoUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.InquilinoUseCase.Queries;
using GC.PA.C03.Aplicacao.CasosUso.PerfilUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.PerfilUseCase.Queries;
using GC.PA.C03.Aplicacao.CasosUso.RespostaUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.RespostaUseCase.Queries;
using GC.PA.C03.Aplicacao.CasosUso.SmsUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.SmsUseCase.Queries;
using GC.PA.C03.Aplicacao.CasosUso.SolicitacaoUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.SolicitacaoUseCase.Queries;
using GC.PA.C03.Aplicacao.CasosUso.TipoImovelUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.TipoImovelUseCase.Queries;
using GC.PA.C03.Aplicacao.CasosUso.Servico.IPasswordService;
using GC.PA.C03.Aplicacao.CasosUso.Servico.ISmsService;
using GC.PA.C03.Aplicacao.CasosUso.Servico.ITokenService;
using GC.PA.C04.Dominio.Interfaces;

namespace GC;

public static class Contratos
{
    public static IServiceCollection AddContratos(this IServiceCollection services)
    {
        // Servicos de senha
        services.AddScoped<IPasswordCreate, PasswordCreateService>();
        services.AddScoped<IPasswordHash, PasswordHashService>();
        services.AddScoped<IPasswordVerify, PasswordVerifyService>();
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddHttpClient<ISmsService, SmsService>();

        // Casos de uso - Auth
        services.AddScoped<LoginUsuario>();

        // Casos de uso - Perfil
        services.AddScoped<CadastrarPerfil>();
        services.AddScoped<ActualizarPerfil>();
        services.AddScoped<RemoverPerfil>();
        services.AddScoped<PesquisarPorIdPerfil>();
        services.AddScoped<PesquisarPorTextoPerfil>();
        services.AddScoped<PesquisarTodosPerfil>();

        // Casos de uso - Funcionario
        services.AddScoped<CadastrarFuncionario>();
        services.AddScoped<ActualizarFuncionario>();
        services.AddScoped<RemoverFuncionario>();
        services.AddScoped<PesquisarPorIdFuncionario>();
        services.AddScoped<PesquisarPorTextoFuncionario>();
        services.AddScoped<PesquisarTodosFuncionario>();

        // Casos de uso - TipoImovel
        services.AddScoped<CadastrarTipoImovel>();
        services.AddScoped<ActualizarTipoImovel>();
        services.AddScoped<RemoverTipoImovel>();
        services.AddScoped<PesquisarPorIdTipoImovel>();
        services.AddScoped<PesquisarPorTextoTipoImovel>();
        services.AddScoped<PesquisarTodosTipoImovel>();

        // Casos de uso - Imovel
        services.AddScoped<CadastrarImovel>();
        services.AddScoped<ActualizarImovel>();
        services.AddScoped<RemoverImovel>();
        services.AddScoped<PesquisarPorIdImovel>();
        services.AddScoped<PesquisarPorTextoImovel>();
        services.AddScoped<PesquisarTodosImovel>();

        // Casos de uso - Solicitacao
        services.AddScoped<CadastrarSolicitacao>();
        services.AddScoped<ActualizarSolicitacao>();
        services.AddScoped<RemoverSolicitacao>();
        services.AddScoped<PesquisarPorIdSolicitacao>();
        services.AddScoped<PesquisarPorTextoSolicitacao>();
        services.AddScoped<PesquisarTodosSolicitacao>();

        // Casos de uso - Contrato
        services.AddScoped<CadastrarContrato>();
        services.AddScoped<ActualizarContrato>();
        services.AddScoped<RemoverContrato>();
        services.AddScoped<PesquisarPorIdContrato>();
        services.AddScoped<PesquisarTodosContrato>();

        // Casos de uso - Sms
        services.AddScoped<CadastrarSms>();
        services.AddScoped<ActualizarSms>();
        services.AddScoped<RemoverSms>();
        services.AddScoped<PesquisarPorIdSms>();
        services.AddScoped<PesquisarPorTextoSms>();
        services.AddScoped<PesquisarTodosSms>();

        // Casos de uso - Resposta
        services.AddScoped<CadastrarResposta>();
        services.AddScoped<ActualizarResposta>();
        services.AddScoped<RemoverResposta>();
        services.AddScoped<PesquisarPorIdResposta>();
        services.AddScoped<PesquisarPorTextoResposta>();
        services.AddScoped<PesquisarTodosResposta>();

        // Casos de uso - Foto
        services.AddScoped<CadastrarFoto>();
        services.AddScoped<ActualizarFoto>();
        services.AddScoped<RemoverFoto>();
        services.AddScoped<PesquisarPorIdFoto>();
        services.AddScoped<PesquisarPorTextoFoto>();
        services.AddScoped<PesquisarTodosFoto>();

        // E01 - Perfil
        services.AddScoped<ICadastrarRepositorio<PerfilModel>, CadastrarPerfilRepositorio>();
        services.AddScoped<IActualizarRepositorio<PerfilModel>, ActualizarPerfilRepositorio>();
        services.AddScoped<IPesquisarPorIdRepositorio<PerfilModel>, PesquisarPorIdPerfilRepositorio>();
        services.AddScoped<IPesquisarPorTextoRepositorio<PerfilModel>, PesquisarPorTextoPerfilRepositorio>();
        services.AddScoped<IPesquisarTodosRepositorio<PerfilModel>, PesquisarTodosPerfilRepositorio>();
        services.AddScoped<IRemoverRepositorio, RemoverPerfilRepositorio>();

        // E02 - Funcionario
        services.AddScoped<ICadastrarRepositorio<FuncionarioModel>, CadastrarFuncionarioRepositorio>();
        services.AddScoped<IActualizarRepositorio<FuncionarioModel>, ActualizarFuncionarioRepositorio>();
        services.AddScoped<IPesquisarPorIdRepositorio<FuncionarioModel>, PesquisarPorIdFuncionarioRepositorio>();
        services.AddScoped<IPesquisarPorTextoRepositorio<FuncionarioModel>, PesquisarPorTextoFuncionarioRepositorio>();
        services.AddScoped<IPesquisarTelefoneRepositorio<FuncionarioModel>, PesquisarPorTelefoneRepositorio>();
        services.AddScoped<IPesquisarTodosRepositorio<FuncionarioModel>, PesquisarTodosFuncionarioRepositorio>();
        services.AddScoped<IRemoverRepositorio, RemoverFuncionarioRepositorio>();

        // E03 - TipoImovel
        services.AddScoped<ICadastrarRepositorio<TipoImovelModel>, CadastrarTipoImovelRepositorio>();
        services.AddScoped<IActualizarRepositorio<TipoImovelModel>, ActualizarTipoImovelRepositorio>();
        services.AddScoped<IPesquisarPorIdRepositorio<TipoImovelModel>, PesquisarPorIdTipoImovelRepositorio>();
        services.AddScoped<IPesquisarPorTextoRepositorio<TipoImovelModel>, PesquisarPorTextoTipoImovelRepositorio>();
        services.AddScoped<IPesquisarTodosRepositorio<TipoImovelModel>, PesquisarTodosTipoImovelRepositorio>();
        services.AddScoped<IRemoverRepositorio, RemoverTipoImovelRepositorio>();

        // E04 - Imovel
        services.AddScoped<ICadastrarRepositorio<ImovelModel>, CadastrarImovelRepositorio>();
        services.AddScoped<IActualizarRepositorio<ImovelModel>, ActualizarImovelRepositorio>();
        services.AddScoped<IPesquisarPorIdRepositorio<ImovelModel>, PesquisarPorIdImovelRepositorio>();
        services.AddScoped<IPesquisarPorTextoRepositorio<ImovelModel>, PesquisarPorTextoImovelRepositorio>();
        services.AddScoped<IPesquisarTodosRepositorio<ImovelModel>, PesquisarTodosImovelRepositorio>();
        services.AddScoped<IRemoverRepositorio, RemoverImovelRepositorio>();

        // Casos de uso - Inquilino
        services.AddScoped<CadastrarInquilino>();
        services.AddScoped<ActualizarInquilino>();
        services.AddScoped<RemoverInquilino>();
        services.AddScoped<PesquisarPorIdInquilino>();
        services.AddScoped<PesquisarPorTextoInquilino>();
        services.AddScoped<PesquisarTodosInquilino>();

        // E05 - Inquilino
        services.AddScoped<ICadastrarRepositorio<InquilinoModel>, CadastrarInquilinoRepositorio>();
        services.AddScoped<IActualizarRepositorio<InquilinoModel>, ActualizarInquilinoRepositorio>();
        services.AddScoped<IPesquisarPorIdRepositorio<InquilinoModel>, PesquisarPorIdInquilinoRepositorio>();
        services.AddScoped<IPesquisarPorTextoRepositorio<InquilinoModel>, PesquisarPorTextoInquilinoRepositorio>();
        services.AddScoped<IPesquisarTelefoneRepositorio<InquilinoModel>, PesquisarPorTelefoneInquilinoRepositorio>();
        services.AddScoped<IPesquisarTodosRepositorio<InquilinoModel>, PesquisarTodosInquilinoRepositorio>();
        services.AddScoped<IRemoverRepositorio, RemoverInquilinoRepositorio>();

        // E06 - Solicitacao
        services.AddScoped<ICadastrarRepositorio<SolicitacaoModel>, CadastrarSolicitacaoRepositorio>();
        services.AddScoped<IActualizarRepositorio<SolicitacaoModel>, ActualizarSolicitacaoRepositorio>();
        services.AddScoped<IPesquisarPorIdRepositorio<SolicitacaoModel>, PesquisarPorIdSolicitacaoRepositorio>();
        services.AddScoped<IPesquisarPorTextoRepositorio<SolicitacaoModel>, PesquisarPorTextoSolicitacaoRepositorio>();
        services.AddScoped<IPesquisarTodosRepositorio<SolicitacaoModel>, PesquisarTodosSolicitacaoRepositorio>();
        services.AddScoped<IRemoverRepositorio, RemoverSolicitacaoRepositorio>();

        // E07 - Contrato
        services.AddScoped<ICadastrarRepositorio<ContratoModel>, CadastrarContratoRepositorio>();
        services.AddScoped<IActualizarRepositorio<ContratoModel>, ActualizarContratoRepositorio>();
        services.AddScoped<IPesquisarPorIdRepositorio<ContratoModel>, PesquisarPorIdContratoRepositorio>();
        services.AddScoped<IPesquisarTodosRepositorio<ContratoModel>, PesquisarTodosContratoRepositorio>();
        services.AddScoped<IRemoverRepositorio, RemoverContratoRepositorio>();

        // E08 - Sms
        services.AddScoped<ICadastrarRepositorio<SmsModel>, CadastrarSmsRepositorio>();
        services.AddScoped<IActualizarRepositorio<SmsModel>, ActualizarSmsRepositorio>();
        services.AddScoped<IPesquisarPorIdRepositorio<SmsModel>, PesquisarPorIdSmsRepositorio>();
        services.AddScoped<IPesquisarPorTextoRepositorio<SmsModel>, PesquisarPorTextoSmsRepositorio>();
        services.AddScoped<IPesquisarTodosRepositorio<SmsModel>, PesquisarTodosSmsRepositorio>();
        services.AddScoped<IRemoverRepositorio, RemoverSmsRepositorio>();

        // E09 - Resposta
        services.AddScoped<ICadastrarRepositorio<RespostaModel>, CadastrarRespostaRepositorio>();
        services.AddScoped<IActualizarRepositorio<RespostaModel>, ActualizarRespostaRepositorio>();
        services.AddScoped<IPesquisarPorIdRepositorio<RespostaModel>, PesquisarPorIdRespostaRepositorio>();
        services.AddScoped<IPesquisarPorTextoRepositorio<RespostaModel>, PesquisarPorTextoRespostaRepositorio>();
        services.AddScoped<IPesquisarTodosRepositorio<RespostaModel>, PesquisarTodosRespostaRepositorio>();
        services.AddScoped<IRemoverRepositorio, RemoverRespostaRepositorio>();

        // E10 - Foto
        services.AddScoped<ICadastrarRepositorio<FotoModel>, CadastrarFotoRepositorio>();
        services.AddScoped<IActualizarRepositorio<FotoModel>, ActualizarFotoRepositorio>();
        services.AddScoped<IPesquisarPorIdRepositorio<FotoModel>, PesquisarPorIdFotoRepositorio>();
        services.AddScoped<IPesquisarPorTextoRepositorio<FotoModel>, PesquisarPorTextoFotoRepositorio>();
        services.AddScoped<IPesquisarTodosRepositorio<FotoModel>, PesquisarTodosFotoRepositorio>();
        services.AddScoped<IRemoverRepositorio, RemoverFotoRepositorio>();

        return services;
    }
}
