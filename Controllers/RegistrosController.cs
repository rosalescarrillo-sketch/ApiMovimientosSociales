using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Linq;

namespace ApiMovimientosSociales.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrosController : ControllerBase
    {
        private readonly string _connectionString;

        // META GENERAL POR DISTRITO
        // Cambiar este valor cuando se necesite aumentar la meta.
        private const int META_DISTRITO = 10;

        public RegistrosController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        // ==========================================
        // LISTAR REGISTROS
        // ==========================================

        [HttpGet("listar")]
        public IActionResult ListarRegistros(
            [FromQuery] string? rol,
            [FromQuery] string? departamento,
            [FromQuery] string? distrito)
        {
            try
            {
                var lista = new List<object>();

                using SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = @"SELECT Id, Nombres, Apellidos, DUI,
                                        Telefono, Cargo, Comunidad,
                                        Departamento, Distrito
                                 FROM Registros";

                if (!string.IsNullOrWhiteSpace(rol) &&
                    rol.ToLower() == "departamental" &&
                    !string.IsNullOrWhiteSpace(departamento))
                {
                    query += " WHERE LOWER(Departamento) = LOWER(@departamento)";
                }
                else if (!string.IsNullOrWhiteSpace(rol) &&
                         rol.ToLower() == "distrital" &&
                         !string.IsNullOrWhiteSpace(distrito))
                {
                    query += " WHERE LOWER(Distrito) = LOWER(@distrito)";
                }

                query += " ORDER BY Id DESC";

                using SqlCommand cmd = new SqlCommand(query, conn);

                if (!string.IsNullOrWhiteSpace(rol) &&
                    rol.ToLower() == "departamental" &&
                    !string.IsNullOrWhiteSpace(departamento))
                {
                    cmd.Parameters.AddWithValue("@departamento", departamento);
                }
                else if (!string.IsNullOrWhiteSpace(rol) &&
                         rol.ToLower() == "distrital" &&
                         !string.IsNullOrWhiteSpace(distrito))
                {
                    cmd.Parameters.AddWithValue("@distrito", distrito);
                }

                using SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new
                    {
                        id = Convert.ToInt32(reader["Id"]),
                        nombres = reader["Nombres"]?.ToString() ?? "",
                        apellidos = reader["Apellidos"]?.ToString() ?? "",
                        dui = reader["DUI"]?.ToString() ?? "",
                        telefono = reader["Telefono"]?.ToString() ?? "",
                        cargo = reader["Cargo"]?.ToString() ?? "",
                        comunidad = reader["Comunidad"]?.ToString() ?? "",
                        departamento = reader["Departamento"]?.ToString() ?? "",
                        distrito = reader["Distrito"]?.ToString() ?? ""
                    });
                }

                return Ok(lista);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al listar registros",
                    error = ex.Message
                });
            }
        }

        // ==========================================
        // CREAR REGISTRO
        // ==========================================

        [HttpPost("crear")]
        public IActionResult CrearRegistro([FromBody] Registro nuevo)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = @"INSERT INTO Registros
                    (Nombres, Apellidos, DUI, Telefono, Cargo,
                     Comunidad, Departamento, Distrito)
                    VALUES
                    (@nombres, @apellidos, @dui, @telefono,
                     @cargo, @comunidad, @departamento, @distrito)";

                using SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@nombres", nuevo.nombres ?? "");
                cmd.Parameters.AddWithValue("@apellidos", nuevo.apellidos ?? "");
                cmd.Parameters.AddWithValue("@dui", nuevo.dui ?? "");
                cmd.Parameters.AddWithValue("@telefono", nuevo.telefono ?? "");
                cmd.Parameters.AddWithValue("@cargo", nuevo.cargo ?? "");
                cmd.Parameters.AddWithValue("@comunidad", nuevo.comunidad ?? "");
                cmd.Parameters.AddWithValue("@departamento", nuevo.departamento ?? "");
                cmd.Parameters.AddWithValue("@distrito", nuevo.distrito ?? "");

                cmd.ExecuteNonQuery();

                return Ok(new
                {
                    mensaje = "Registro creado correctamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al crear registro",
                    error = ex.Message
                });
            }
        }

        // ==========================================
        // EDITAR REGISTRO
        // ==========================================

        [HttpPut("editar/{id}")]
        public IActionResult EditarRegistro(
            int id, [FromBody] Registro datos)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = @"UPDATE Registros
                                 SET Nombres = @nombres,
                                     Apellidos = @apellidos,
                                     DUI = @dui,
                                     Telefono = @telefono,
                                     Cargo = @cargo,
                                     Comunidad = @comunidad,
                                     Departamento = @departamento,
                                     Distrito = @distrito
                                 WHERE Id = @id";

                using SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@nombres", datos.nombres ?? "");
                cmd.Parameters.AddWithValue("@apellidos", datos.apellidos ?? "");
                cmd.Parameters.AddWithValue("@dui", datos.dui ?? "");
                cmd.Parameters.AddWithValue("@telefono", datos.telefono ?? "");
                cmd.Parameters.AddWithValue("@cargo", datos.cargo ?? "");
                cmd.Parameters.AddWithValue("@comunidad", datos.comunidad ?? "");
                cmd.Parameters.AddWithValue("@departamento", datos.departamento ?? "");
                cmd.Parameters.AddWithValue("@distrito", datos.distrito ?? "");

                int filas = cmd.ExecuteNonQuery();

                if (filas > 0)
                {
                    return Ok(new
                    {
                        mensaje = "Registro actualizado correctamente"
                    });
                }

                return NotFound(new
                {
                    mensaje = "Registro no encontrado"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al editar registro",
                    error = ex.Message
                });
            }
        }

        // ==========================================
        // ELIMINAR REGISTRO
        // ==========================================

        [HttpDelete("eliminar/{id}")]
        public IActionResult EliminarRegistro(int id)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = "DELETE FROM Registros WHERE Id = @id";

                using SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", id);

                int filas = cmd.ExecuteNonQuery();

                if (filas > 0)
                {
                    return Ok(new
                    {
                        mensaje = "Registro eliminado correctamente"
                    });
                }

                return NotFound(new
                {
                    mensaje = "Registro no encontrado"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al eliminar registro",
                    error = ex.Message
                });
            }
        }

        // ==========================================
        // DASHBOARD GENERAL
        // ==========================================

        [HttpGet("dashboard")]
        public IActionResult Dashboard()
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();

                int totalRegistros;
                int totalDepartamentos;
                int totalDistritos;

                // TOTAL DE REGISTROS

                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Registros", conn))
                {
                    totalRegistros = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // DEPARTAMENTOS CON REGISTROS

                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(DISTINCT Departamento) FROM Registros", conn))
                {
                    totalDepartamentos = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // DISTRITOS CON REGISTROS

                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(DISTINCT Distrito) FROM Registros", conn))
                {
                    totalDistritos = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // ==========================================
                // DISTRITOS ASIGNADOS Y SUS REGISTROS
                // ==========================================

                var distritos = new List<(
                    string departamento,
                    string distrito,
                    int total)>();

                string query = @"
                    WITH Distritos AS (
                        SELECT DISTINCT
                            TRIM(Departamento)
                                COLLATE Latin1_General_CI_AI AS Departamento,
                            UPPER(TRIM(Distrito))
                                COLLATE Latin1_General_CI_AI AS Distrito
                        FROM Usuarios
                        WHERE Distrito IS NOT NULL
                          AND TRIM(Distrito) <> ''
                          AND Departamento IS NOT NULL
                          AND TRIM(Departamento) <> ''
                    ),
                    Conteo AS (
                        SELECT
                            TRIM(Departamento)
                                COLLATE Latin1_General_CI_AI AS Departamento,
                            UPPER(TRIM(Distrito))
                                COLLATE Latin1_General_CI_AI AS Distrito,
                            COUNT(*) AS TotalRegistros
                        FROM Registros
                        GROUP BY
                            TRIM(Departamento)
                                COLLATE Latin1_General_CI_AI,
                            UPPER(TRIM(Distrito))
                                COLLATE Latin1_General_CI_AI
                    )
                    SELECT
                        d.Departamento,
                        d.Distrito,
                        ISNULL(r.TotalRegistros, 0) AS Total
                    FROM Distritos d
                    LEFT JOIN Conteo r
                        ON d.Departamento = r.Departamento
                        AND d.Distrito = r.Distrito
                    ORDER BY
                        d.Departamento,
                        Total DESC,
                        d.Distrito";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        distritos.Add((
                            reader["Departamento"]?.ToString() ?? "",
                            reader["Distrito"]?.ToString() ?? "",
                            Convert.ToInt32(reader["Total"])
                        ));
                    }
                }

                // ==========================================
                // AVANCE POR DISTRITO
                // ==========================================

                var porDistrito = distritos.Select(d => new
                {
                    departamento = d.departamento,

                    distrito = d.distrito,

                    total = d.total,

                    meta = META_DISTRITO,

                    porcentajeAvance = Math.Round(
                        d.total * 100.0 / META_DISTRITO, 1),

                    faltantes = Math.Max(
                        0, META_DISTRITO - d.total),

                    estado = d.total >= META_DISTRITO
                        ? "verde"
                        : d.total >= META_DISTRITO / 2.0
                            ? "amarillo"
                            : "rojo"

                }).ToList();

                // ==========================================
                // AVANCE POR DEPARTAMENTO
                // ==========================================

                var porDepartamento = distritos
                    .GroupBy(d => d.departamento)
                    .Select(g =>
                    {
                        int cantidadDistritos = g.Count();

                        int metaDepartamento =
                            cantidadDistritos * META_DISTRITO;

                        int registros = g.Sum(d => d.total);

                        int registrosCumplidos = g.Sum(d =>
                            Math.Min(d.total, META_DISTRITO));

                        double porcentaje = Math.Round(
                            registrosCumplidos * 100.0 /
                            metaDepartamento, 1);

                        return new
                        {
                            departamento = g.Key,

                            total = registros,

                            totalDistritos = cantidadDistritos,

                            meta = metaDepartamento,

                            porcentajeAvance = porcentaje,

                            faltantes =
                                metaDepartamento - registrosCumplidos,

                            distritosCumplidos = g.Count(d =>
                                d.total >= META_DISTRITO),

                            distritosSinRegistros = g.Count(d =>
                                d.total == 0),

                            estado = porcentaje >= 100
                                ? "verde"
                                : porcentaje >= 50
                                    ? "amarillo"
                                    : "rojo"
                        };
                    })
                    .OrderByDescending(d => d.porcentajeAvance)
                    .ThenByDescending(d => d.total)
                    .ToList();

                // ==========================================
                // TOP 10 DISTRITOS CON MÁS REGISTROS
                // ==========================================

                var topDistritos = porDistrito
                    .OrderByDescending(d => d.total)
                    .ThenBy(d => d.distrito)
                    .Take(10)
                    .ToList();

                // ==========================================
                // TOP 3 DISTRITOS CON MENOS REGISTROS
                // ==========================================

                var distritosBajos = porDistrito
                    .OrderBy(d => d.total)
                    .ThenBy(d => d.distrito)
                    .Take(3)
                    .ToList();

                // ==========================================
                // META GENERAL
                // ==========================================

                int metaGeneral =
                    distritos.Count * META_DISTRITO;

                int registrosCumplidosGeneral = distritos.Sum(d =>
                    Math.Min(d.total, META_DISTRITO));

                double porcentajeGeneral = metaGeneral > 0
                    ? Math.Round(
                        registrosCumplidosGeneral * 100.0 /
                        metaGeneral, 1)
                    : 0;

                int totalDistritosCumplidos = distritos.Count(d =>
                    d.total >= META_DISTRITO);

                int totalDistritosSinRegistros = distritos.Count(d =>
                    d.total == 0);

                int faltantesGeneral =
                    metaGeneral - registrosCumplidosGeneral;

                // ==========================================
                // RESPUESTA JSON
                // ==========================================

                return Ok(new
                {
                    totalRegistros,

                    totalDepartamentos,

                    totalDistritos,

                    metaDistrito = META_DISTRITO,

                    metaGeneral,

                    porcentajeGeneral,

                    faltantesGeneral,

                    totalDistritosAsignados = distritos.Count,

                    totalDepartamentosAsignados = porDepartamento.Count,

                    totalDistritosCumplidos,

                    totalDistritosSinRegistros,

                    porDepartamento,

                    porDistrito,

                    topDistritos,

                    distritosBajos
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al cargar dashboard",
                    error = ex.Message
                });
            }
        }

        // ==========================================
        // EXPORTAR REGISTROS A EXCEL
        // ==========================================

        [HttpGet("exportar-excel")]
        public IActionResult ExportarExcel()
        {
            try
            {
                var lista = new List<Registro>();

                using SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = @"SELECT Id, Nombres, Apellidos,
                                        DUI, Telefono, Cargo,
                                        Comunidad, Departamento, Distrito
                                 FROM Registros
                                 ORDER BY Id DESC";

                using SqlCommand cmd = new SqlCommand(query, conn);
                using SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Registro
                    {
                        id = Convert.ToInt32(reader["Id"]),
                        nombres = reader["Nombres"]?.ToString() ?? "",
                        apellidos = reader["Apellidos"]?.ToString() ?? "",
                        dui = reader["DUI"]?.ToString() ?? "",
                        telefono = reader["Telefono"]?.ToString() ?? "",
                        cargo = reader["Cargo"]?.ToString() ?? "",
                        comunidad = reader["Comunidad"]?.ToString() ?? "",
                        departamento = reader["Departamento"]?.ToString() ?? "",
                        distrito = reader["Distrito"]?.ToString() ?? ""
                    });
                }

                using var workbook = new XLWorkbook();

                var ws = workbook.Worksheets.Add("Registros");

                ws.Cell(1, 1).Value = "ID";
                ws.Cell(1, 2).Value = "Nombres";
                ws.Cell(1, 3).Value = "Apellidos";
                ws.Cell(1, 4).Value = "DUI";
                ws.Cell(1, 5).Value = "Teléfono";
                ws.Cell(1, 6).Value = "Cargo";
                ws.Cell(1, 7).Value = "Comunidad";
                ws.Cell(1, 8).Value = "Departamento";
                ws.Cell(1, 9).Value = "Distrito";

                int fila = 2;

                foreach (var item in lista)
                {
                    ws.Cell(fila, 1).Value = item.id;
                    ws.Cell(fila, 2).Value = item.nombres;
                    ws.Cell(fila, 3).Value = item.apellidos;
                    ws.Cell(fila, 4).Value = item.dui;
                    ws.Cell(fila, 5).Value = item.telefono;
                    ws.Cell(fila, 6).Value = item.cargo;
                    ws.Cell(fila, 7).Value = item.comunidad;
                    ws.Cell(fila, 8).Value = item.departamento;
                    ws.Cell(fila, 9).Value = item.distrito;

                    fila++;
                }

                ws.Columns().AdjustToContents();

                using var stream = new MemoryStream();

                workbook.SaveAs(stream);

                stream.Position = 0;

                return File(
                    stream.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "registros.xlsx"
                );
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al exportar Excel",
                    error = ex.Message
                });
            }
        }
    }
}