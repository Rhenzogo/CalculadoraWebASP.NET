using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using CalculadoraWeb.Models;

namespace CalculadoraWeb.Controllers
{
    public class CalculadoraController : Controller
    {
        private const string SessionKeyHistorial = "HistorialCalculadora";

        // GET: Calculadora
        [HttpGet]
        public IActionResult Index()
        {
            var model = new CalculadoraViewModel
            {
                Historial = ObtenerHistorial()
            };
            return View(model);
        }

        // POST: Calculadora/Calcular
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Calcular(CalculadoraViewModel model)
        {
            var historial = ObtenerHistorial();
            model.Historial = historial;

            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            if (model.Numero1 == null || model.Numero2 == null)
            {
                model.MensajeError = "Debe ingresar ambos números para realizar la operación.";
                return View("Index", model);
            }

            // Instancia del modelo Calculadora según el diagrama UML
            var calculadora = new Calculadora(model.Numero1.Value, model.Numero2.Value);
            double resultado = 0;
            string simbolo = "+";

            try
            {
                switch (model.Operacion)
                {
                    case "Suma":
                        resultado = calculadora.Sumar();
                        simbolo = "+";
                        break;
                    case "Resta":
                        resultado = calculadora.Restar();
                        simbolo = "-";
                        break;
                    case "Multiplicacion":
                        resultado = calculadora.Multiplicar();
                        simbolo = "x";
                        break;
                    case "Division":
                        simbolo = "/";
                        // Validación de división entre cero según requerimiento 6
                        if (calculadora.Numero2 == 0)
                        {
                            model.MensajeError = "No se puede dividir entre cero.";
                            return View("Index", model);
                        }
                        resultado = calculadora.Dividir();
                        break;
                    default:
                        model.MensajeError = "Operación no válida.";
                        return View("Index", model);
                }

                model.Resultado = resultado;
                model.MensajeError = null;

                // Crear el registro de la operación en el historial (Ej: 19:08:50 -> 4 x 3 = 12)
                var registro = new RegistroOperacion
                {
                    Hora = DateTime.Now.ToString("HH:mm:ss"),
                    Numero1 = calculadora.Numero1,
                    Operacion = model.Operacion,
                    Simbolo = simbolo,
                    Numero2 = calculadora.Numero2,
                    Resultado = resultado
                };

                // Insertar al inicio para que el historial muestre las más recientes primero
                historial.Insert(0, registro);
                GuardarHistorial(historial);
                model.Historial = historial;
            }
            catch (DivideByZeroException ex)
            {
                model.MensajeError = ex.Message;
            }
            catch (Exception ex)
            {
                model.MensajeError = $"Error al realizar el cálculo: {ex.Message}";
            }

            return View("Index", model);
        }

        // POST: Calculadora/AllClear
        // Requerimiento 3: Botón AC que limpia Número 1, Número 2 y borra el historial completo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AllClear()
        {
            HttpContext.Session.Remove(SessionKeyHistorial);
            TempData["MensajeExito"] = "Calculadora e historial reiniciados con éxito (All Clear).";
            return RedirectToAction(nameof(Index));
        }

        // GET: Calculadora/ExportarCSV
        // Requerimiento 4: Guardar el historial en un archivo .csv
        [HttpGet]
        public IActionResult ExportarCSV()
        {
            var historial = ObtenerHistorial();

            var sb = new StringBuilder();
            // Encabezados del archivo CSV
            sb.AppendLine("Hora,Numero1,Operacion,Simbolo,Numero2,Resultado,FormatoDetallado");

            foreach (var item in historial)
            {
                // Escapar campos por seguridad CSV
                string hora = EscapeCsv(item.Hora);
                string num1 = item.Numero1.ToString(System.Globalization.CultureInfo.InvariantCulture);
                string operacion = EscapeCsv(item.Operacion);
                string simbolo = EscapeCsv(item.Simbolo);
                string num2 = item.Numero2.ToString(System.Globalization.CultureInfo.InvariantCulture);
                string res = item.Resultado.ToString(System.Globalization.CultureInfo.InvariantCulture);
                string formato = EscapeCsv(item.FormatoVisual);

                sb.AppendLine($"{hora},{num1},{operacion},{simbolo},{num2},{res},{formato}");
            }

            // Usar UTF-8 con BOM para que aplicaciones como Microsoft Excel muestren acentos y caracteres correctamente
            var encoding = Encoding.UTF8;
            byte[] preamble = encoding.GetPreamble();
            byte[] content = encoding.GetBytes(sb.ToString());
            byte[] fileBytes = new byte[preamble.Length + content.Length];
            Buffer.BlockCopy(preamble, 0, fileBytes, 0, preamble.Length);
            Buffer.BlockCopy(content, 0, fileBytes, preamble.Length, content.Length);

            string nombreArchivo = $"Historial_Calculadora_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            return File(fileBytes, "text/csv; charset=utf-8", nombreArchivo);
        }

        #region Métodos Auxiliares
        private List<RegistroOperacion> ObtenerHistorial()
        {
            var json = HttpContext.Session.GetString(SessionKeyHistorial);
            if (string.IsNullOrEmpty(json))
            {
                return new List<RegistroOperacion>();
            }

            try
            {
                return JsonSerializer.Deserialize<List<RegistroOperacion>>(json) ?? new List<RegistroOperacion>();
            }
            catch
            {
                return new List<RegistroOperacion>();
            }
        }

        private void GuardarHistorial(List<RegistroOperacion> historial)
        {
            var json = JsonSerializer.Serialize(historial);
            HttpContext.Session.SetString(SessionKeyHistorial, json);
        }

        private static string EscapeCsv(string valor)
        {
            if (string.IsNullOrEmpty(valor)) return "\"\"";
            return $"\"{valor.Replace("\"", "\"\"")}\"";
        }
        #endregion
    }
}
