using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Controllers.Dashboard
{
    [ApiController]
    [Route("api/dashboard")]
    [Authorize]
    public class DashboardController : BaseApiController
    {
        private readonly ICurrentContextProvider _contextProvider;
        private readonly IAutoMapperToMapperMethods _mapper;
        public DashboardController(ICurrentContextProvider contextProvider, IAutoMapperToMapperMethods mapper) : base(contextProvider)
        {
            _mapper = mapper;
        }

        [HttpGet]
        [Route("meu-dashboard")]
        public ActionResult GetMeuDashboard()
        {
            var dashBoard = new
            {
                dadosPessoais = new
                {
                    qtdeProjetoParticipante = 5,
                    qtdeAtividadesVinculadas = 25,
                    qtdeAtividadesAtrasadas = 2
                },
                graficoAtividade = new
                {
                    chartData = new[]
                    {
                        new { mes = "Janeiro", taskCompleted = 40, taskLate = 5, totalTask = 50 },
                        new { mes = "Fevereiro", taskCompleted = 28, taskLate = 4, totalTask = 35 },
                        new { mes = "Março", taskCompleted = 20, taskLate = 3, totalTask = 25 },
                        new { mes = "Abril", taskCompleted = 30, taskLate = 2, totalTask = 33 },
                        new { mes = "Maio", taskCompleted = 18, taskLate = 5, totalTask = 25 },
                        new { mes = "Junho", taskCompleted = 22, taskLate = 1, totalTask = 24 },
                    },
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
                graficoProjetosIniciadosFinalizados = new
                {
                    chartData = new[]
                    {
                        new { mes = "Janeiro", projetosIniciado = 12, projetosFinalizados = 8 },
                        new { mes = "Fevereiro", projetosIniciado = 20, projetosFinalizados = 15 },
                        new { mes = "Março", projetosIniciado = 7, projetosFinalizados = 10 },
                        new { mes = "Abril", projetosIniciado = 18, projetosFinalizados = 22 },
                        new { mes = "Maio", projetosIniciado = 14, projetosFinalizados = 12 },
                        new { mes = "Junho", projetosIniciado = 9, projetosFinalizados = 16 },
                    },
                    chartConfig = new 
                    {
                        projetosIniciado = new
                        {
                            label = "Iniciados",
                            color = "#778899",
                        },
                        projetosFinalizados = new 
                        {
                            label = "Finalizados",
                            color = "#3CB371",
                        }
                    }
                }     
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
