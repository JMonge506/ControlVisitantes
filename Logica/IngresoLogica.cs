using System;
using System.Collections.Generic;
using System.Linq;
using ControlVisitantes.Datos;
using ControlVisitantes.Modelos;

namespace ControlVisitantes.Logica
{
    public class IngresoLogica
    {
        // Permite utilizar los métodos de acceso a datos de ingresos.
        private readonly IngresoDatos ingresoDatos = new IngresoDatos();

        // Permite consultar los usuarios registrados.
        private readonly UsuarioDatos usuarioDatos = new UsuarioDatos();

        // Permite registrar las acciones realizadas en el sistema.
        private readonly BitacoraLogica bitacoraLogica = new BitacoraLogica();

        // Comprueba que el usuario tenga una cuenta activa y el rol Encargado.
        private void ValidarUsuario(Usuario usuarioActual)
        {
            if (usuarioActual == null)
            {
                throw new UnauthorizedAccessException(
                    "No hay un usuario autenticado.");
            }

            // Consulta el estado actual de la cuenta en SQL Server.
            Usuario? usuarioRegistrado = usuarioDatos.ObtenerTodos()
                .FirstOrDefault(u => u.IdUsuario == usuarioActual.IdUsuario);

            if (usuarioRegistrado == null || !usuarioRegistrado.Activo)
            {
                throw new UnauthorizedAccessException(
                    "La cuenta no está activa o no existe.");
            }

            // Comprueba que el usuario tenga el rol Encargado.
            int idRol = usuarioDatos.ObtenerIdRol("Encargado");

            if (usuarioRegistrado.IdRol != idRol)
            {
                throw new UnauthorizedAccessException(
                    "No tiene permisos para realizar esta operación.");
            }
        }

        // Obtiene los tipos de visitantes disponibles.
        public List<TipoVisitante> ObtenerTiposVisitante(
            Usuario usuarioActual)
        {
            ValidarUsuario(usuarioActual);

            return ingresoDatos.ObtenerTiposVisitante();
        }

        // Obtiene los métodos de pago disponibles.
        public List<MetodoPago> ObtenerMetodosPago(
            Usuario usuarioActual)
        {
            ValidarUsuario(usuarioActual);

            return ingresoDatos.ObtenerMetodosPago();
        }

        // Registra un ingreso después de validar la información.
        public Ingreso RegistrarIngreso(
            int idTipoVisitante,
            int cantidadPersonas,
            int idMetodoPago,
            Usuario usuarioActual)
        {
            // Comprueba que el usuario tenga autorización.
            ValidarUsuario(usuarioActual);

            // Comprueba que la cantidad de personas sea válida.
            if (cantidadPersonas <= 0)
            {
                throw new ArgumentException(
                    "La cantidad de personas debe ser mayor que cero.");
            }

            // Busca el tipo de visitante seleccionado.
            TipoVisitante? tipoVisitante = ingresoDatos.ObtenerTiposVisitante()
                .FirstOrDefault(t => t.IdTipoVisitante == idTipoVisitante);

            if (tipoVisitante == null)
            {
                throw new ArgumentException(
                    "Seleccione un tipo de visitante válido.");
            }

            // Busca el método de pago seleccionado.
            MetodoPago? metodoPago = ingresoDatos.ObtenerMetodosPago()
                .FirstOrDefault(m => m.IdMetodoPago == idMetodoPago);

            if (metodoPago == null)
            {
                throw new ArgumentException(
                    "Seleccione un método de pago válido.");
            }

            // Construye el objeto con los datos del ingreso.
            Ingreso ingreso = new Ingreso
            {
                FechaIngreso = DateTime.Now,
                IdTipoVisitante = tipoVisitante.IdTipoVisitante,
                TipoVisitante = tipoVisitante.Nombre,
                CantidadPersonas = cantidadPersonas,
                TarifaPorPersona = tipoVisitante.Tarifa,
                MontoTotal = tipoVisitante.Tarifa * cantidadPersonas,
                IdMetodoPago = metodoPago.IdMetodoPago,
                MetodoPago = metodoPago.Nombre,
                IdUsuarioRegistro = usuarioActual.IdUsuario,
                NombreUsuarioRegistro = usuarioActual.NombreCompleto,
                UsuarioRegistro = usuarioActual.NombreUsuario,
                Estado = "Activo"
            };

            // Guarda el ingreso y obtiene su identificador.
            ingreso.IdIngreso = ingresoDatos.Registrar(ingreso);

            // Registra la operación en la bitácora del sistema.
            bitacoraLogica.RegistrarAccion(
                usuarioActual.IdUsuario,
                usuarioActual.NombreUsuario,
                "IngresoRegistrado",
                "Ingresos",
                ingreso.IdIngreso,
                "Exitoso",
                "Se registró un ingreso de " +
                cantidadPersonas + " visitante(s) tipo " +
                tipoVisitante.Nombre + " por un total de ₡" +
                ingreso.MontoTotal + ".");

            return ingreso;
        }

        // Obtiene todos los ingresos registrados en el sistema.
        public List<Ingreso> ObtenerIngresos(Usuario usuarioActual)
        {
            ValidarUsuario(usuarioActual);

            return ingresoDatos.ObtenerTodos();
        }

        // Busca ingresos utilizando diferentes criterios.
        public List<Ingreso> BuscarIngresos(
            string criterio,
            DateTime? fechaDesde,
            DateTime? fechaHasta,
            int? idTipoVisitante,
            string estado,
            Usuario usuarioActual)
        {
            // Comprueba que el usuario tenga autorización.
            ValidarUsuario(usuarioActual);

            criterio = criterio.Trim();

            // Comprueba la longitud del texto de búsqueda.
            if (criterio.Length > 100)
            {
                throw new ArgumentException(
                    "El criterio de búsqueda es demasiado largo.");
            }

            // Comprueba que el intervalo de fechas sea válido.
            if (fechaDesde.HasValue &&
                fechaHasta.HasValue &&
                fechaDesde.Value.Date > fechaHasta.Value.Date)
            {
                throw new ArgumentException(
                    "La fecha inicial no puede ser posterior a la fecha final.");
            }

            // Comprueba que el estado seleccionado sea válido.
            if (estado != "Todos" &&
                estado != "Activo" &&
                estado != "Anulado")
            {
                throw new ArgumentException(
                    "Seleccione un estado válido.");
            }

            // Ejecuta la búsqueda en la capa de datos.
            return ingresoDatos.Buscar(
                criterio,
                fechaDesde,
                fechaHasta,
                idTipoVisitante,
                estado);
        }

        // Modifica los datos de un ingreso existente.
        public void ModificarIngreso(
            int idIngreso,
            int idTipoVisitante,
            int cantidadPersonas,
            int idMetodoPago,
            Usuario usuarioActual)
        {
            // Comprueba que el usuario tenga autorización.
            ValidarUsuario(usuarioActual);

            // Comprueba que el identificador sea válido.
            if (idIngreso <= 0)
            {
                throw new ArgumentException(
                    "El ingreso seleccionado no es válido.");
            }

            // Comprueba que la cantidad de personas sea válida.
            if (cantidadPersonas <= 0)
            {
                throw new ArgumentException(
                    "La cantidad de personas debe ser mayor que cero.");
            }

            // Busca el ingreso que se desea modificar.
            Ingreso? ingreso = ingresoDatos.ObtenerPorId(idIngreso);

            if (ingreso == null)
            {
                throw new InvalidOperationException(
                    "El ingreso seleccionado no existe.");
            }

            // Impide modificar ingresos que ya fueron anulados.
            if (ingreso.Estado != "Activo")
            {
                throw new InvalidOperationException(
                    "No se pueden modificar ingresos anulados.");
            }

            // Consulta la tarifa vigente del tipo de visitante.
            TipoVisitante? tipoVisitante = ingresoDatos.ObtenerTiposVisitante()
                .FirstOrDefault(t => t.IdTipoVisitante == idTipoVisitante);

            if (tipoVisitante == null)
            {
                throw new ArgumentException(
                    "Seleccione un tipo de visitante válido.");
            }

            // Comprueba que el método de pago esté habilitado.
            MetodoPago? metodoPago = ingresoDatos.ObtenerMetodosPago()
                .FirstOrDefault(m => m.IdMetodoPago == idMetodoPago);

            if (metodoPago == null)
            {
                throw new ArgumentException(
                    "Seleccione un método de pago válido.");
            }

            // Actualiza los datos del ingreso seleccionado.
            ingreso.IdTipoVisitante = tipoVisitante.IdTipoVisitante;
            ingreso.CantidadPersonas = cantidadPersonas;
            ingreso.TarifaPorPersona = tipoVisitante.Tarifa;
            ingreso.IdMetodoPago = metodoPago.IdMetodoPago;

            // Envía los cambios a SQL Server.
            int resultado = ingresoDatos.Modificar(ingreso);

            if (resultado == 0)
            {
                throw new InvalidOperationException(
                    "No se pudo modificar el ingreso.");
            }

            // Registra la modificación en la bitácora.
            bitacoraLogica.RegistrarAccion(
                usuarioActual.IdUsuario,
                usuarioActual.NombreUsuario,
                "IngresoModificado",
                "Ingresos",
                idIngreso,
                "Exitoso",
                "Se modificó el ingreso número " + idIngreso + ".");
        }

        // Anula un ingreso sin eliminarlo físicamente.
        public void AnularIngreso(
            int idIngreso,
            Usuario usuarioActual)
        {
            // Comprueba que el usuario tenga autorización.
            ValidarUsuario(usuarioActual);

            if (idIngreso <= 0)
            {
                throw new ArgumentException(
                    "El ingreso seleccionado no es válido.");
            }

            // Busca el ingreso que se desea anular.
            Ingreso? ingreso = ingresoDatos.ObtenerPorId(idIngreso);

            if (ingreso == null)
            {
                throw new InvalidOperationException(
                    "El ingreso seleccionado no existe.");
            }

            // Impide anular un ingreso que ya fue anulado.
            if (ingreso.Estado != "Activo")
            {
                throw new InvalidOperationException(
                    "Este ingreso ya se encuentra anulado.");
            }

            // Guarda la anulación y el usuario responsable.
            int resultado = ingresoDatos.Anular(
                idIngreso,
                usuarioActual.IdUsuario);

            if (resultado == 0)
            {
                throw new InvalidOperationException(
                    "No se pudo anular el ingreso.");
            }

            // Registra la anulación en la bitácora del sistema.
            bitacoraLogica.RegistrarAccion(
                usuarioActual.IdUsuario,
                usuarioActual.NombreUsuario,
                "IngresoAnulado",
                "Ingresos",
                idIngreso,
                "Exitoso",
                "El usuario " + usuarioActual.NombreUsuario +
                " anuló el ingreso número " + idIngreso + ".");
        }

        // Elimina definitivamente un ingreso que ya fue anulado.
        public void EliminarIngreso(
            int idIngreso,
            Usuario usuarioActual)
        {
            // Comprueba que el usuario tenga autorización.
            ValidarUsuario(usuarioActual);

            if (idIngreso <= 0)
            {
                throw new ArgumentException(
                    "El ingreso seleccionado no es válido.");
            }

            // Busca el ingreso que se desea eliminar.
            Ingreso? ingreso = ingresoDatos.ObtenerPorId(idIngreso);

            if (ingreso == null)
            {
                throw new InvalidOperationException(
                    "El ingreso seleccionado no existe.");
            }

            // Impide eliminar ingresos que todavía están activos.
            if (ingreso.Estado != "Anulado")
            {
                throw new InvalidOperationException(
                    "Solo se pueden eliminar ingresos que ya fueron anulados.");
            }

            // Elimina el ingreso de la base de datos.
            int resultado = ingresoDatos.Eliminar(idIngreso);

            if (resultado == 0)
            {
                throw new InvalidOperationException(
                    "No se pudo eliminar el ingreso.");
            }

            // Registra la eliminación en la bitácora del sistema.
            bitacoraLogica.RegistrarAccion(
                usuarioActual.IdUsuario,
                usuarioActual.NombreUsuario,
                "IngresoEliminado",
                "Ingresos",
                idIngreso,
                "Exitoso",
                "El usuario " + usuarioActual.NombreUsuario +
                " eliminó definitivamente el ingreso número " +
                idIngreso + ", que se encontraba anulado.");
        }

        // Obtiene el resumen de ingresos después de validar el usuario y las fechas.
        public ResumenIngresos ObtenerResumen(
            DateTime? fechaDesde,
            DateTime? fechaHasta,
            Usuario usuarioActual)
        {
            // Comprueba que el usuario tenga autorización.
            ValidarUsuario(usuarioActual);

            // Comprueba que la fecha inicial no sea posterior a la fecha final.
            if (fechaDesde.HasValue &&
                fechaHasta.HasValue &&
                fechaDesde.Value.Date > fechaHasta.Value.Date)
            {
                throw new ArgumentException(
                    "La fecha inicial no puede ser posterior a la fecha final.");
            }

            // Solicita los cálculos a la capa de datos.
            return ingresoDatos.ObtenerResumen(
                fechaDesde,
                fechaHasta);
        }
    }
}