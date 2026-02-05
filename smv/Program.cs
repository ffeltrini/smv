using LogicaDatos.Interfaces;
using LogicaDatos.Datos;
using LogicaAplicacion.CasosDeUso.CURol;
using LogicaAplicacion.CasosDeUso.CUCliente;
using LogicaAplicacion.CasosDeUso.CUEmpleado;
using LogicaAplicacion.CasosDeUso.CUUsuario;

namespace smv
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30); // Tiempo de expiración de la sesión
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });
            builder.Services.AddHttpContextAccessor();

            //registar la interfaz con su implementación (registro de dependencia)
            builder.Services.AddScoped<Conexion>();
            builder.Services.AddScoped<IRolDatos, RolDatos>();
            builder.Services.AddScoped<ICUListarRoles, CUListarRoles>();
            builder.Services.AddScoped<ICUCrearRol, CUCrearRol>();

            builder.Services.AddScoped<IClienteDatos, ClienteDatos>();
            builder.Services.AddScoped<ICUListarClientes, CUListarClientes>();
            builder.Services.AddScoped<ICUCrearCliente, CUCrearCliente>();

            builder.Services.AddScoped<IEmpleadoDatos,  EmpleadoDatos>();
            builder.Services.AddScoped<ICUListarEmpleados, CUListarEmpleados>();

            builder.Services.AddScoped<IUsuarioDatos, UsuarioDatos>();
            builder.Services.AddScoped<ICUAutenticarUsuario, CUAutenticarUsuario>();
            builder.Services.AddScoped<ICUCrearUsuario, CUCrearUsuario>();



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();

            app.UseRouting();

            //Habilitar Session (tiene que ir antes de Authorization y después de Routing)
            app.UseSession();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Auth}/{action=Login}/{id?}");

            app.Run();
        }
    }
}
