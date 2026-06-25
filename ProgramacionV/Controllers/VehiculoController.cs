using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ProgramacionV.Models;

namespace ProgramacionV.Controllers
{
    public class VehiculoController : Controller
    {
        private readonly IConfiguration _configuration;

        public VehiculoController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private bool UsuarioEstaLogueado()
        {
            return HttpContext.Session.GetString("UsuarioLogueado") != null;
        }

        // GET: Vehiculo
        [HttpGet]
        public IActionResult Index(string buscar)
        {
            if (!UsuarioEstaLogueado())
            {
                return RedirectToAction("Index", "Usuario");
            }

            List<VehiculoViewModel> listaVehiculos = new List<VehiculoViewModel>();

            string connectionString = _configuration.GetConnectionString("MiBaseLocal");

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query = @"
                    SELECT Id, Marca, Modelo, Patente, Anio, Color, Estado, Borrado
                    FROM Vehiculos
                    WHERE Borrado = 0
                    AND (
                        @Buscar = ''
                        OR Marca LIKE @BuscarLike
                        OR Modelo LIKE @BuscarLike
                        OR Patente LIKE @BuscarLike
                        OR Color LIKE @BuscarLike
                        OR Estado LIKE @BuscarLike
                        OR CAST(Anio AS VARCHAR(10)) LIKE @BuscarLike
                    )
                    ORDER BY Id DESC";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    string buscarValor = buscar ?? "";

                    cmd.Parameters.AddWithValue("@Buscar", buscarValor);
                    cmd.Parameters.AddWithValue("@BuscarLike", "%" + buscarValor + "%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            VehiculoViewModel vehiculo = new VehiculoViewModel
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Marca = reader["Marca"].ToString(),
                                Modelo = reader["Modelo"].ToString(),
                                Patente = reader["Patente"].ToString(),
                                Anio = Convert.ToInt32(reader["Anio"]),
                                Color = reader["Color"].ToString(),
                                Estado = reader["Estado"].ToString(),
                                Borrado = Convert.ToBoolean(reader["Borrado"])
                            };

                            listaVehiculos.Add(vehiculo);
                        }
                    }
                }
            }

            ViewBag.Buscar = buscar;
            return View(listaVehiculos);
        }

        // GET: Vehiculo/Create
        [HttpGet]
        public IActionResult Create()
        {
            if (!UsuarioEstaLogueado())
            {
                return RedirectToAction("Index", "Usuario");
            }

            return View();
        }

        // POST: Vehiculo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(VehiculoViewModel model)
        {
            if (!UsuarioEstaLogueado())
            {
                return RedirectToAction("Index", "Usuario");
            }

            if (string.IsNullOrWhiteSpace(model.Marca))
            {
                ViewBag.Error = "Debe ingresar la marca del vehículo.";
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(model.Modelo))
            {
                ViewBag.Error = "Debe ingresar el modelo del vehículo.";
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(model.Patente))
            {
                ViewBag.Error = "Debe ingresar la patente del vehículo.";
                return View(model);
            }

            if (model.Anio < 1900 || model.Anio > DateTime.Now.Year + 1)
            {
                ViewBag.Error = "Debe ingresar un año válido.";
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(model.Estado))
            {
                model.Estado = "Activo";
            }

            string connectionString = _configuration.GetConnectionString("MiBaseLocal");

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                // Verificar si la patente ya existe
                string checkQuery = "SELECT COUNT(*) FROM Vehiculos WHERE Patente = @Patente AND Borrado = 0";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, sqlConnection))
                {
                    checkCmd.Parameters.AddWithValue("@Patente", model.Patente.ToUpper());
                    int existe = (int)checkCmd.ExecuteScalar();
                    if (existe > 0)
                    {
                        ViewBag.Error = "La patente ya se encuentra registrada en el sistema.";
                        return View(model);
                    }
                }

                string query = @"
                    INSERT INTO Vehiculos (Marca, Modelo, Patente, Anio, Color, Estado, Borrado)
                    VALUES (@Marca, @Modelo, @Patente, @Anio, @Color, @Estado, 0)";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@Marca", model.Marca);
                    cmd.Parameters.AddWithValue("@Modelo", model.Modelo);
                    cmd.Parameters.AddWithValue("@Patente", model.Patente.ToUpper());
                    cmd.Parameters.AddWithValue("@Anio", model.Anio);
                    cmd.Parameters.AddWithValue("@Color", model.Color ?? "");
                    cmd.Parameters.AddWithValue("@Estado", model.Estado);

                    cmd.ExecuteNonQuery();
                }
            }

            TempData["Mensaje"] = "Vehículo creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Vehiculo/Modify
        [HttpGet]
        public IActionResult Modify(string buscar)
        {
            if (!UsuarioEstaLogueado())
            {
                return RedirectToAction("Index", "Usuario");
            }

            List<VehiculoViewModel> listaVehiculos = new List<VehiculoViewModel>();

            string connectionString = _configuration.GetConnectionString("MiBaseLocal");

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query = @"
                    SELECT Id, Marca, Modelo, Patente, Anio, Color, Estado, Borrado
                    FROM Vehiculos
                    WHERE Borrado = 0
                    AND (
                        @Buscar = ''
                        OR Marca LIKE @BuscarLike
                        OR Modelo LIKE @BuscarLike
                        OR Patente LIKE @BuscarLike
                        OR Color LIKE @BuscarLike
                        OR Estado LIKE @BuscarLike
                        OR CAST(Anio AS VARCHAR(10)) LIKE @BuscarLike
                    )
                    ORDER BY Id DESC";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    string buscarValor = buscar ?? "";

                    cmd.Parameters.AddWithValue("@Buscar", buscarValor);
                    cmd.Parameters.AddWithValue("@BuscarLike", "%" + buscarValor + "%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            VehiculoViewModel vehiculo = new VehiculoViewModel
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Marca = reader["Marca"].ToString(),
                                Modelo = reader["Modelo"].ToString(),
                                Patente = reader["Patente"].ToString(),
                                Anio = Convert.ToInt32(reader["Anio"]),
                                Color = reader["Color"].ToString(),
                                Estado = reader["Estado"].ToString(),
                                Borrado = Convert.ToBoolean(reader["Borrado"])
                            };

                            listaVehiculos.Add(vehiculo);
                        }
                    }
                }
            }

            ViewBag.Buscar = buscar;
            return View(listaVehiculos);
        }

        // GET: Vehiculo/ModifyForm/5
        [HttpGet]
        public IActionResult ModifyForm(int id)
        {
            if (!UsuarioEstaLogueado())
            {
                return RedirectToAction("Index", "Usuario");
            }

            VehiculoViewModel vehiculo = new VehiculoViewModel();

            string connectionString = _configuration.GetConnectionString("MiBaseLocal");

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query = @"
                    SELECT Id, Marca, Modelo, Patente, Anio, Color, Estado, Borrado
                    FROM Vehiculos
                    WHERE Id = @Id AND Borrado = 0";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            vehiculo.Id = Convert.ToInt32(reader["Id"]);
                            vehiculo.Marca = reader["Marca"].ToString();
                            vehiculo.Modelo = reader["Modelo"].ToString();
                            vehiculo.Patente = reader["Patente"].ToString();
                            vehiculo.Anio = Convert.ToInt32(reader["Anio"]);
                            vehiculo.Color = reader["Color"].ToString();
                            vehiculo.Estado = reader["Estado"].ToString();
                            vehiculo.Borrado = Convert.ToBoolean(reader["Borrado"]);
                        }
                        else
                        {
                            return RedirectToAction(nameof(Index));
                        }
                    }
                }
            }

            return View(vehiculo);
        }

        // POST: Vehiculo/ModifyForm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ModifyForm(VehiculoViewModel model)
        {
            if (!UsuarioEstaLogueado())
            {
                return RedirectToAction("Index", "Usuario");
            }

            if (string.IsNullOrWhiteSpace(model.Marca))
            {
                ViewBag.Error = "Debe ingresar la marca del vehículo.";
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(model.Modelo))
            {
                ViewBag.Error = "Debe ingresar el modelo del vehículo.";
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(model.Patente))
            {
                ViewBag.Error = "Debe ingresar la patente del vehículo.";
                return View(model);
            }

            if (model.Anio < 1900 || model.Anio > DateTime.Now.Year + 1)
            {
                ViewBag.Error = "Debe ingresar un año válido.";
                return View(model);
            }

            string connectionString = _configuration.GetConnectionString("MiBaseLocal");

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                // Verificar si la patente ya pertenece a otro vehículo activo
                string checkQuery = "SELECT COUNT(*) FROM Vehiculos WHERE Patente = @Patente AND Id <> @Id AND Borrado = 0";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, sqlConnection))
                {
                    checkCmd.Parameters.AddWithValue("@Patente", model.Patente.ToUpper());
                    checkCmd.Parameters.AddWithValue("@Id", model.Id);
                    int existe = (int)checkCmd.ExecuteScalar();
                    if (existe > 0)
                    {
                        ViewBag.Error = "No se puede actualizar: La patente ya pertenece a otro vehículo.";
                        return View(model);
                    }
                }

                string query = @"
                    UPDATE Vehiculos
                    SET Marca = @Marca,
                        Modelo = @Modelo,
                        Patente = @Patente,
                        Anio = @Anio,
                        Color = @Color,
                        Estado = @Estado
                    WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@Id", model.Id);
                    cmd.Parameters.AddWithValue("@Marca", model.Marca);
                    cmd.Parameters.AddWithValue("@Modelo", model.Modelo);
                    cmd.Parameters.AddWithValue("@Patente", model.Patente.ToUpper());
                    cmd.Parameters.AddWithValue("@Anio", model.Anio);
                    cmd.Parameters.AddWithValue("@Color", model.Color ?? "");
                    cmd.Parameters.AddWithValue("@Estado", model.Estado ?? "Activo");

                    cmd.ExecuteNonQuery();
                }
            }

            TempData["Mensaje"] = "Vehículo modificado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Vehiculo/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (!UsuarioEstaLogueado())
            {
                return RedirectToAction("Index", "Usuario");
            }

            string connectionString = _configuration.GetConnectionString("MiBaseLocal");

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query = "UPDATE Vehiculos SET Borrado = 1 WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }

            TempData["Mensaje"] = "Vehículo eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
