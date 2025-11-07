using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Movimentos;
using OrgaSys.Server.Model.Movimentos;
using OrgaSys.Server.Repository.Repositories.Movimentos;
using OrgaSys.Server.Service.Services.Movimentos;

namespace OrgaSys.Server.Controllers.Dashboard
{
    [ApiController]
    [Route("api/dashboard")]
    [Authorize]
    public class DashboardController : BaseApiController
    {
        private readonly ICurrentContextProvider _contextProvider;
        private readonly IAutoMapperToMapperMethods _mapper;
        private readonly IAtividadeService _atividadeService;
        public DashboardController(ICurrentContextProvider contextProvider, IAutoMapperToMapperMethods mapper, IAtividadeService atividadeService) : base(contextProvider)
        {
            _mapper = mapper;
            _atividadeService = atividadeService;
        }

        [HttpGet]
        [Route("meu-dashboard")]
        public ActionResult GetMeuDashboard([FromQuery] string filtro = null, [FromQuery] SituacaoAtividade? situacaoAtividade = null)
        {
            DateTime? dataInicio = null;
            DateTime? dataFinal = null;

            switch (filtro)
            {
                case "mes":
                    dataInicio = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    dataFinal = dataInicio.Value.AddMonths(1).AddDays(-1);
                    break;
                case "6meses":
                    dataInicio = DateTime.Now.AddMonths(-5).Date;
                    dataInicio = new DateTime(dataInicio.Value.Year, dataInicio.Value.Month, 1);
                    dataFinal = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
                    break;
                case "ano":
                    dataInicio = new DateTime(DateTime.Now.Year, 1, 1);
                    dataFinal = new DateTime(DateTime.Now.Year, 12, 31);
                    break;
                case "total":
                default:
                    break;
            }

            var atividade = _atividadeService.ObterAtividades(
                CurrentContext.CurrentEmpresaId,
                usuarioResponsavelId: CurrentContext.CurrentUsuarioId,
                dataInicio: dataInicio,
                dataFinal: dataFinal
            );

            var atividadeLista = _atividadeService.ObterAtividades(
                CurrentContext.CurrentEmpresaId,
                usuarioResponsavelId: CurrentContext.CurrentUsuarioId,
                dataInicio: dataInicio,
                dataFinal: dataFinal,
                situacaoAtividade: situacaoAtividade
            );

            var atividadeListaModel = _mapper.ToMapper<List<AtividadeModel>>(atividadeLista);

            var resumoAtividadesPorMes = _atividadeService.ObterResumoAtividadesPorMes(
                CurrentContext.CurrentEmpresaId,
                CurrentContext.CurrentUsuarioId,
                dataInicio,
                dataFinal
            );

            var dashBoard = new
            {
                dadosPessoais = new
                {
                    qtdeAtividadesAFazer = atividade.Where(a => a.Situacao == SituacaoAtividade.AFazer).Count(),
                    qtdeAtividadesEmProgresso = atividade.Where(a => a.Situacao == SituacaoAtividade.EmProgresso).Count(),
                    qtdeAtividadesConcluidas = atividade.Where(a => a.Situacao == SituacaoAtividade.Concluido).Count(),
                    qtdeAtividadesEmAtraso = atividade.Where(a => a.Situacao != SituacaoAtividade.Concluido && a.DataPrazo != null && a.DataPrazo < DateTime.Now).Count(),
                },
                graficoAtividade = new
                {
                    chartData = resumoAtividadesPorMes.Select(m => new
                    {
                        mes = m.Mes,
                        taskCompleted = m.TaskCompleted,
                        taskLate = m.TaskLate,
                        totalTask = m.TotalTask
                    }).ToArray(),
                    chartConfig = new
                    {
                        taskCompleted = new
                        {
                            label = "Completadas",
                            color = "#3CB371",
                        },
                        taskLate = new
                        {
                            label = "Atrasadas",
                            color = "#F08080",
                        },
                        totalTask = new
                        {
                            label = "Total",
                            color = "#778899",
                        }
                    }
                },
                atividadeLista = atividadeListaModel
            };

            return Ok(dashBoard);
        }

        [HttpGet]
        [Route("dashboard-gerencial")]
        public ActionResult GetDashboardGerencial()
        {
            return Ok();
        }
    }
}
