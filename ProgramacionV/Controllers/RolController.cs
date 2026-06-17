using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ProgramacionV.Models;

namespace ProgramacionV.Controllers
{
    public class RolController : Controller
    {
        private readonly IConfiguration _configuration;

        public RolController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: Rol
        [HttpGet]
        public IActionResult Index()
        {
            List<RolViewModel> listaRoles = new List<RolViewModel>();

            string connectionString = _configuration.GetConnectionString("MiBaseLocal");

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query = "SELECT Id, NombreRol, Borrado FROM Roles WHERE Borrado = 0";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            RolViewModel rol = new RolViewModel
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                NombreRol = reader["NombreRol"].ToString(),
                                Borrado = Convert.ToBoolean(reader["Borrado"])
                            };

                            listaRoles.Add(rol);
                        }
                    }
                }
            }

            return View(listaRoles);
        }

        // GET: Rol/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Rol/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(RolViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.NombreRol))
            {
                ViewBag.Error = "Debe ingresar un nombre de rol.";
                return View(model);
            }

            string connectionString = _configuration.GetConnectionString("MiBaseLocal");

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query = "INSERT INTO Roles (NombreRol, Borrado) VALUES (@NombreRol, 0)";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@NombreRol", model.NombreRol);
                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Rol/Modify
        [HttpGet]
        public IActionResult Modify()
        {
            List<RolViewModel> listaRoles = new List<RolViewModel>();

            string connectionString = _configuration.GetConnectionString("MiBaseLocal");

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query = "SELECT Id, NombreRol, Borrado FROM Roles WHERE Borrado = 0";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            RolViewModel rol = new RolViewModel
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                NombreRol = reader["NombreRol"].ToString(),
                                Borrado = Convert.ToBoolean(reader["Borrado"])
                            };

                            listaRoles.Add(rol);
                        }
                    }
                }
            }

            return View(listaRoles);
        }

        // GET: Rol/ModifyForm/5
        [HttpGet]
        public IActionResult ModifyForm(int id)
        {
            RolViewModel rol = new RolViewModel();

            string connectionString = _configuration.GetConnectionString("MiBaseLocal");

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query = "SELECT Id, NombreRol, Borrado FROM Roles WHERE Id = @Id AND Borrado = 0";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            rol.Id = Convert.ToInt32(reader["Id"]);
                            rol.NombreRol = reader["NombreRol"].ToString();
                            rol.Borrado = Convert.ToBoolean(reader["Borrado"]);
                        }
                        else
                        {
                            return RedirectToAction(nameof(Modify));
                        }
                    }
                }
            }

            return View(rol);
        }

        // POST: Rol/ModifyForm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ModifyForm(RolViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.NombreRol))
            {
                ViewBag.Error = "Debe ingresar un nombre de rol.";
                return View(model);
            }

            string connectionString = _configuration.GetConnectionString("MiBaseLocal");

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query = "UPDATE Roles SET NombreRol = @NombreRol WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@Id", model.Id);
                    cmd.Parameters.AddWithValue("@NombreRol", model.NombreRol);

                    cmd.ExecuteNonQuery();
                }
            }

            TempData["Mensaje"] = "Rol modificado correctamente.";
            return RedirectToAction(nameof(Modify));
        }

        // POST: Rol/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            string connectionString = _configuration.GetConnectionString("MiBaseLocal");

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query = "UPDATE Roles SET Borrado = 1 WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }

            TempData["Mensaje"] = "Rol eliminado correctamente.";
            return RedirectToAction(nameof(Modify));
        }
    }
}