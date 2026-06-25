using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ProgramacionV.Models;
using BCrypt.Net;

namespace ProgramacionV.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly IConfiguration _configuration;

        public UsuarioController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: Usuario
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // POST: Usuario
        [HttpPost]
        public IActionResult Index(UsuarioViewModel model)
        {
            string connectionString = _configuration.GetConnectionString("MiBaseLocal");

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query = "SELECT Contrasena, Borrado FROM Usuarios WHERE Usuario = @Usuario";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@Usuario", model.UserName);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            bool borrado = Convert.ToBoolean(reader["Borrado"]);
                            if (borrado)
                            {
                                ViewBag.Error = "El usuario se encuentra inactivo.";
                                return View(model);
                            }

                            string storedHash = reader["Contrasena"].ToString();

                            if (BCrypt.Net.BCrypt.Verify(model.Password, storedHash))
                            {
                                HttpContext.Session.SetString("UsuarioLogueado", model.UserName);
                                return RedirectToAction("Index", "Home");
                            }
                        }
                    }
                }
            }

            ViewBag.Error = "Usuario o Contraseña incorrecta";
            return View(model);
        }

        // GET: Usuario/Create
        [HttpGet]
        public IActionResult Create()
        {
            var usuario = HttpContext.Session.GetString("UsuarioLogueado");

            if (usuario == null)
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        // POST: Usuario/Create
        [HttpPost]
        public IActionResult Create(UsuarioViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.UserName))
            {
                ViewBag.Error = "Debe ingresar un usuario.";
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(model.Password))
            {
                ViewBag.Error = "Debe ingresar una contraseña.";
                return View(model);
            }

            string passwordCrypt = BCrypt.Net.BCrypt.HashPassword(model.Password);

            string connectionString = _configuration.GetConnectionString("MiBaseLocal");

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query = "INSERT INTO Usuarios (Usuario, Contrasena, Borrado) VALUES (@Usuario, @Password, 0)";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@Usuario", model.UserName);
                    cmd.Parameters.AddWithValue("@Password", passwordCrypt);

                    int count = cmd.ExecuteNonQuery();

                    if (count > 0)
                    {
                        HttpContext.Session.SetString("UsuarioInsertado", model.UserName);
                        TempData["Mensaje"] = "Usuario creado correctamente.";
                        return RedirectToAction("Create");
                    }
                }
            }

            return View(model);
        }

        // GET: Usuario/VisualizarUsuario
        [HttpGet]
        public IActionResult VisualizarUsuario()
        {
            var usuarioLogueado = HttpContext.Session.GetString("UsuarioLogueado");

            if (usuarioLogueado == null)
            {
                return RedirectToAction("Index");
            }

            List<UsuarioViewModel> listaUsuarios = new List<UsuarioViewModel>();

            string connectionString = _configuration.GetConnectionString("MiBaseLocal");

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query = "SELECT Id, Usuario, Contrasena, Borrado FROM Usuarios";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            UsuarioViewModel usuario = new UsuarioViewModel
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                UserName = reader["Usuario"].ToString(),
                                Password = reader["Contrasena"].ToString(),
                                Borrado = Convert.ToBoolean(reader["Borrado"])
                            };

                            listaUsuarios.Add(usuario);
                        }
                    }
                }
            }

            return View(listaUsuarios);
        }

        // GET: Usuario/ModificarUsuario
        [HttpGet]
        public IActionResult ModificarUsuario(string buscar)
        {
            var usuarioLogueado = HttpContext.Session.GetString("UsuarioLogueado");

            if (usuarioLogueado == null)
            {
                return RedirectToAction("Index");
            }

            List<UsuarioViewModel> listaUsuarios = new List<UsuarioViewModel>();

            string connectionString = _configuration.GetConnectionString("MiBaseLocal");

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query = @"
                    SELECT Id, Usuario, Contrasena, Borrado 
                    FROM Usuarios 
                    WHERE Borrado = 0
                    AND (
                        @Buscar = '' 
                        OR Usuario LIKE @BuscarLike
                        OR CAST(Id AS VARCHAR(20)) LIKE @BuscarLike
                    )";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    string buscarValor = buscar ?? "";

                    cmd.Parameters.AddWithValue("@Buscar", buscarValor);
                    cmd.Parameters.AddWithValue("@BuscarLike", "%" + buscarValor + "%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            UsuarioViewModel usuario = new UsuarioViewModel
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                UserName = reader["Usuario"].ToString(),
                                Password = reader["Contrasena"].ToString(),
                                Borrado = Convert.ToBoolean(reader["Borrado"])
                            };

                            listaUsuarios.Add(usuario);
                        }
                    }
                }
            }

            ViewBag.Buscar = buscar;

            return View(listaUsuarios);
        }

        // GET: Usuario/ModifyForm/5
        [HttpGet]
        public IActionResult ModifyForm(int id)
        {
            var usuarioLogueado = HttpContext.Session.GetString("UsuarioLogueado");

            if (usuarioLogueado == null)
            {
                return RedirectToAction("Index");
            }

            UsuarioViewModel usuario = new UsuarioViewModel();

            string connectionString = _configuration.GetConnectionString("MiBaseLocal");

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query = "SELECT Id, Usuario, Contrasena, Borrado FROM Usuarios WHERE Id = @Id AND Borrado = 0";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            usuario.Id = Convert.ToInt32(reader["Id"]);
                            usuario.UserName = reader["Usuario"].ToString();

                            // No mostramos el hash guardado en pantalla.
                            usuario.Password = "";

                            usuario.Borrado = Convert.ToBoolean(reader["Borrado"]);
                        }
                        else
                        {
                            return RedirectToAction(nameof(ModificarUsuario));
                        }
                    }
                }
            }

            return View(usuario);
        }

        // POST: Usuario/ModifyForm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ModifyForm(UsuarioViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.UserName))
            {
                ViewBag.Error = "Debe ingresar un nombre de usuario.";
                return View(model);
            }

            string connectionString = _configuration.GetConnectionString("MiBaseLocal");

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query;
                bool cambiarContrasena = !string.IsNullOrWhiteSpace(model.Password);

                if (cambiarContrasena)
                {
                    query = "UPDATE Usuarios SET Usuario = @Usuario, Contrasena = @Contrasena WHERE Id = @Id";
                }
                else
                {
                    query = "UPDATE Usuarios SET Usuario = @Usuario WHERE Id = @Id";
                }

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@Id", model.Id);
                    cmd.Parameters.AddWithValue("@Usuario", model.UserName);

                    if (cambiarContrasena)
                    {
                        string passwordCrypt = BCrypt.Net.BCrypt.HashPassword(model.Password);
                        cmd.Parameters.AddWithValue("@Contrasena", passwordCrypt);
                    }

                    cmd.ExecuteNonQuery();
                }
            }

            TempData["Mensaje"] = "Usuario modificado correctamente.";
            return RedirectToAction(nameof(ModificarUsuario));
        }

        // POST: Usuario/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            string connectionString = _configuration.GetConnectionString("MiBaseLocal");

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                string query = "UPDATE Usuarios SET Borrado = 1 WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }

            TempData["Mensaje"] = "Usuario eliminado correctamente.";
            return RedirectToAction(nameof(ModificarUsuario));
        }

        // GET: Usuario/Logout
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}