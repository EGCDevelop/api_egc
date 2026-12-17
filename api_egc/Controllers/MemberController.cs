using System.Text.Json.Nodes;
using api_egc.Models;
using api_egc.Utils;
using Microsoft.AspNetCore.Mvc;

namespace api_egc.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MemberController(ILogger<MemberController> logger, IConfiguration configuration) : Controller
    {
        private readonly IConfiguration _configuration = configuration;
        private readonly ILogger<MemberController> _logger = logger;

        [HttpGet]
        [Route("get_ping")]
        public IActionResult GetPing()
        {
            return Ok(new
            {
                ok = true,
                message = "GetPing ... MemberController"
            });
        }

        [HttpGet]
        [Route("get_member_like")]
        public IActionResult GetMemberLike([FromQuery] string like, [FromQuery] long squadId, [FromQuery] long schoolId,
            [FromQuery] int isNew, [FromQuery] int memberState)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;
                int year = DateTime.Now.Year;

                string search = string.IsNullOrWhiteSpace(like) ? "%" : like.ToLower();

                List<MemberDTO> list = MemberUtils.EXEC_SP_GET_INTEGRANTE_LIKE(connectionString, year, search, squadId, schoolId, isNew, memberState);
                
                return Ok(new
                {
                    ok = true,
                    list
                });
            }
            catch (Exception ex)
            {
                var fullMessage = ex.InnerException != null
                                  ? $"{ex.Message} | Original: {ex.InnerException.Message}"
                                  : ex.Message;

                _logger.LogInformation($"fullMessage == {fullMessage}");
                _logger.LogInformation($"StackTrace == {ex.StackTrace}");

                return StatusCode(500, fullMessage);
            }
        }

        [HttpGet]
        [Route("get_member_for_instructor")]
        public IActionResult GetMemberForInstructor([FromQuery] string? like, [FromQuery] string? squadId, [FromQuery] long? schoolId,
            [FromQuery] int? isNew, [FromQuery] int? memberState, [FromQuery] int? career, [FromQuery] int? positionId)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;
                int year = DateTime.Now.Year;

                string search = string.IsNullOrWhiteSpace(like) ? "%" : like.ToLower();

                List<MemberDTO> list = MemberUtils.EXEC_SP_GET_INTEGRANTE_FOR_INSTRUCTOR(connectionString, year, search, squadId, schoolId, isNew, memberState, career, positionId);

                return Ok(new
                {
                    ok = true,
                    list
                });
            }
            catch (Exception ex)
            {
                var fullMessage = ex.InnerException != null
                                  ? $"{ex.Message} | Original: {ex.InnerException.Message}"
                                  : ex.Message;

                _logger.LogInformation($"fullMessage == {fullMessage}");
                _logger.LogInformation($"StackTrace == {ex.StackTrace}");

                return StatusCode(500, fullMessage);
            }
        }

        [HttpPut]
        [Route("update_member")]
        public IActionResult UpdateMember([FromBody] JsonObject json)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;

                // DATOS DE INTEGRANTE
                long id = long.Parse(json["memberId"]!.ToString());
                string firstName = json["firstName"]!.ToString();
                string lastName = json["lastName"]!.ToString();
                string cellPhone = json["cellPhone"]!.ToString();
                long squadId = long.Parse(json["squadId"]!.ToString());
                long positionId = long.Parse(json["positionId"]!.ToString());
                long isActive = long.Parse(json["isActive"]!.ToString());
                long isAncient = long.Parse(json["isAncient"]!.ToString());
                int categoryId = int.Parse(json["categoryId"]!.ToString());
                string dateBirth = json["dateBirth"]!.ToString();

                int age = 0;
                if (json.ContainsKey("age") && json["age"] != null && json["age"]!.ToString() != "")
                {
                    int.TryParse(json["age"]!.ToString(), out age);
                }

                // DATOS DE CARRERA
                long establecimientoId = long.Parse(json["establecimientoId"]!.ToString());
                string anotherEstablishment = json["anotherEstablishment"]!.ToString();
                long courseId = long.Parse(json["courseId"]!.ToString());
                string courseName = json["courseName"]!.ToString();
                long degreeId = long.Parse(json["degreeId"]!.ToString());
                string section = json["section"]!.ToString();

                // OTROS DATOS
                string fatherName = json["fatherName"]!.ToString();
                string fatherCell = json["fatherCell"]!.ToString();

                string username = "";
                string password = "";
                if(json.ContainsKey("username") && json["username"] != null && json["username"]!.ToString() != "")
                {
                    username = json["username"]!.ToString();
                }
                byte complicacionMedica = byte.Parse(json["complicacionMedica"]!.ToString());
                string? descripcionComplicacionMedica = json["descripcionComplicacionMedica"]?.ToString();

                int perteneceALinea = int.Parse(json["perteneceALinea"]!.ToString());
                int tipoLinea = int.Parse(json["tipoLinea"]!.ToString());
                int encargadoLinea = int.Parse(json["encargadoLinea"]!.ToString());

                MemberUtils.EXEC_SP_UPDATE_MEMBER(connectionString, id, firstName, lastName, cellPhone, squadId, positionId,
                    isActive, isAncient, establecimientoId, anotherEstablishment, courseId, courseName, degreeId, section,
                    fatherName, fatherCell, age, username, password, complicacionMedica, 
                    perteneceALinea, tipoLinea, encargadoLinea, categoryId, descripcionComplicacionMedica, dateBirth);

                GeneralMethodsUtils.EXEC_SP_UPDATE_MEMBER_PER_YEAR(connectionString, id, squadId, positionId,
                    perteneceALinea, encargadoLinea, categoryId);

                return Ok(new
                {
                    ok = true,
                });
            }
            catch (Exception ex)
            {
                var fullMessage = ex.InnerException != null
                                  ? $"{ex.Message} | Original: {ex.InnerException.Message}"
                                  : ex.Message;

                _logger.LogInformation($"fullMessage == {fullMessage}");
                _logger.LogInformation($"StackTrace == {ex.StackTrace}");

                return StatusCode(500, fullMessage);
            }
        }

        [HttpPost]
        [Route("insert_member")]
        public IActionResult InsertMember([FromBody] JsonObject json)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;

                // DATOS DE INTEGRANTE
                string firstName = json["firstName"]!.ToString();
                string lastName = json["lastName"]!.ToString();
                string dateBirth = json["dateBirth"]!.ToString();
                int age = int.Parse(json["age"]!.ToString());
                string cellPhone = json["cellPhone"]!.ToString();
                long squadId = long.Parse(json["squadId"]!.ToString());
                long positionId = long.Parse(json["positionId"]!.ToString());
                bool isActive = bool.Parse(json["isActive"]!.ToString());
                bool isAncient = bool.Parse(json["isAncient"]!.ToString());

                // DATOS DE CARRERA
                long establecimientoId = long.Parse(json["establecimientoId"]!.ToString());
                string? anotherEstablishment = json["anotherEstablishment"]?.ToString();
                long courseId = long.Parse(json["courseId"]!.ToString());
                string? courseName = json["courseName"]?.ToString();
                long degreeId = long.Parse(json["degreeId"]!.ToString());
                string? degreeName = json["degreeName"]?.ToString();
                string section = json["section"]!.ToString();
                int categoryId = int.Parse(json["categoryId"]!.ToString());

                // OTROS DATOS
                string? fatherName = json["fatherName"]?.ToString();
                string? fatherCell = json["fatherCell"]?.ToString();
                string? username = json["username"]?.ToString();
                byte complicacionMedica = byte.Parse(json["complicacionMedica"]!.ToString());
                string? descripcionComplicacionMedica = json["descripcionComplicacionMedica"]?.ToString();

                MemberUtils.EXEC_SP_INSERT_MEMBER(connectionString, firstName, lastName, age, cellPhone,
                    establecimientoId, complicacionMedica, anotherEstablishment, courseId, courseName, degreeId, degreeName,
                    section, squadId, positionId, isAncient, categoryId, fatherName, fatherCell, isActive, username,
                    descripcionComplicacionMedica, dateBirth);

                List<IntegrantePerYearDto> list = GeneralMethodsUtils.EXEC_SP_GET_BY_INSERT_PER_YEAR(connectionString);

                foreach (IntegrantePerYearDto dto in list)
                {
                    GeneralMethodsUtils.EXEC_SP_INSERT_MEMEBER_PER_YEAR(connectionString, dto.INTIdIntegrante,
                        dto.INTESCIdEscuadra, dto.INTPUIdPuesto, dto.INTCategoria);
                }

                return Ok(new
                {
                    ok = true,
                });
            }
            catch (Exception ex)
            {
                var fullMessage = ex.InnerException != null
                                  ? $"{ex.Message} | Original: {ex.InnerException.Message}"
                                  : ex.Message;

                _logger.LogInformation($"fullMessage == {fullMessage}");
                _logger.LogInformation($"StackTrace == {ex.StackTrace}");

                return StatusCode(500, fullMessage);
            }
        }

        [HttpPut]
        [Route("update_member_state")]
        public IActionResult UpdateMemberState([FromBody] JsonObject json)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;
                long memberId = long.Parse(json["memberId"]!.ToString());
                int newState = int.Parse(json["newState"]!.ToString());
                string comment = json["comment"]!.ToString();

                MemberUtils.EXEC_SP_UPDATE_MEMBER_STATE(connectionString, memberId, newState, comment);

                return Ok(new
                {
                    ok = true,
                });
            }
            catch (Exception ex)
            {
                var fullMessage = ex.InnerException != null
                                  ? $"{ex.Message} | Original: {ex.InnerException.Message}"
                                  : ex.Message;

                _logger.LogInformation($"fullMessage == {fullMessage}");
                _logger.LogInformation($"StackTrace == {ex.StackTrace}");

                return StatusCode(500, fullMessage);
            }
        }

        [HttpPut]
        [Route("update_member_biometric")]
        public IActionResult UpdateMemberBiometric([FromBody] JsonObject json)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DbEgcConnection")!;

                // DATOS DE INTEGRANTE
                long id = long.Parse(json["memberId"]!.ToString());
                int biometricEnabled = int.Parse(json["biometricEnabled"]!.ToString());
                string nuevoToken = Guid.NewGuid().ToString();

                MemberUtils.EXEC_SP_UPDATE_MEMBER_BIOMETRIC(connectionString, id, biometricEnabled, nuevoToken);

                return Ok(new
                {
                    ok = true,
                    nuevoToken
                });
            }
            catch (Exception ex)
            {
                var fullMessage = ex.InnerException != null
                                  ? $"{ex.Message} | Original: {ex.InnerException.Message}"
                                  : ex.Message;

                _logger.LogInformation($"fullMessage == {fullMessage}");
                _logger.LogInformation($"StackTrace == {ex.StackTrace}");

                return StatusCode(500, fullMessage);
            }
        }

    }
}
