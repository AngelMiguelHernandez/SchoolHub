using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Datos;
using ProyectoWeb.Models;
using SelectPdf;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoWeb.Pages.Boletin
{
    public class BoletinModel : PageModel
    {
        private readonly Contexto _context;

        public BoletinModel(Contexto context)
        {
            _context = context;
        }

        [BindProperty]
        public int EstudianteSeleccionadoId { get; set; }

        public string GradoSeleccionado { get; set; }

        public List<string> GradosDisponibles { get; set; } = new List<string>();

        public List<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();
        public Estudiante Estudiante { get; set; }
        public List<Asignatura> Asignaturas { get; set; } = new List<Asignatura>();
        public List<Calificacion> Calificaciones { get; set; } = new List<Calificacion>();

        // Propiedades de la Situación Final
        public string SituacionFinal { get; set; }
        public string CondicionFinal { get; set; }

        public async Task OnGetAsync()
        {
            GradosDisponibles = await _context.Estudiantes
                .Select(e => e.Grado)
                .Distinct()
                .OrderBy(g => g)
                .ToListAsync();

            Estudiantes = await _context.Estudiantes
                .OrderBy(e => e.Nombre)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            GradosDisponibles = await _context.Estudiantes
                .Select(e => e.Grado)
                .Distinct()
                .OrderBy(g => g)
                .ToListAsync();

            // Filtrar estudiantes por grado si se selecciona uno
            if (!string.IsNullOrEmpty(GradoSeleccionado))
            {
                Estudiantes = await _context.Estudiantes
                    .Where(e => e.Grado == GradoSeleccionado)
                    .OrderBy(e => e.Nombre)
                    .ToListAsync();
            }
            else
            {
                Estudiantes = await _context.Estudiantes
                    .OrderBy(e => e.Nombre)
                    .ToListAsync();
            }

            if (EstudianteSeleccionadoId != 0)
            {
                Estudiante = await _context.Estudiantes.FindAsync(EstudianteSeleccionadoId);
                if (Estudiante != null)
                {
                    Asignaturas = await _context.Asignaturas.OrderBy(a => a.Nombre).ToListAsync();
                    Calificaciones = await _context.Calificaciones
                        .Where(c => c.ID_Estudiante == EstudianteSeleccionadoId)
                        .ToListAsync();
                    DeterminarSituacionFinal();
                }
            }

            return Page();
        }

        public string ObtenerNota(int asignaturaId, string periodo)
        {
            var cal = Calificaciones.FirstOrDefault(c => c.ID_Asignatura == asignaturaId && c.Periodo == periodo);
            return cal != null ? cal.Nota.ToString("0") : "-";
        }

        public string ObtenerPromedio(int asignaturaId)
        {
            var notas = Calificaciones
                .Where(c => c.ID_Asignatura == asignaturaId && (c.Periodo == "1" || c.Periodo == "2" || c.Periodo == "3"))
                .Select(c => c.Nota)
                .ToList();
            if (notas.Count == 0) return "-";
            decimal promedio = notas.Average();
            return promedio.ToString("0");
        }

        private void DeterminarSituacionFinal()
        {
            const int NOTA_MINIMA_APROBACION = 70;
            int asignaturasReprobadas = 0;

            foreach (var asignatura in Asignaturas)
            {
                string notaFinalString = ObtenerNota(asignatura.Id, "4");

                if (int.TryParse(notaFinalString, out int notaFinal) || notaFinalString == "-")
                {
                    if (notaFinal < NOTA_MINIMA_APROBACION)
                    {
                        asignaturasReprobadas++;
                    }
                }
            }

            if (asignaturasReprobadas == 0)
            {
                SituacionFinal = "Promovido";
                CondicionFinal = "Aprobó satisfactoriamente todas las asignaturas.";
            }
            else if (asignaturasReprobadas >= 1 && asignaturasReprobadas <= 2)
            {
                SituacionFinal = "Promovido";
                CondicionFinal = $"Pendiente en {asignaturasReprobadas} asignatura(s). Debe completar el proceso de recuperación.";
            }
            else
            {
                SituacionFinal = "Repitente";
                CondicionFinal = $"Reprobó {asignaturasReprobadas} asignaturas. Debe cursar el grado nuevamente.";
            }
        }

        // Generar PDF de un estudiante individual
        public async Task<IActionResult> OnGetPdfAsync(int estudianteId)
        {
            // Obtener estudiante
            Estudiante = await _context.Estudiantes.FindAsync(estudianteId);
            if (Estudiante == null) return NotFound();

            // Obtener asignaturas y calificaciones
            Asignaturas = await _context.Asignaturas.OrderBy(a => a.Nombre).ToListAsync();
            Calificaciones = await _context.Calificaciones
                .Where(c => c.ID_Estudiante == estudianteId)
                .ToListAsync();

            // Determinar situación final
            DeterminarSituacionFinal();
            bool esPromovido = SituacionFinal == "Promovido";
            string nombreCompleto = $"{Estudiante.Nombre} {Estudiante.Apellido}";
            string curso = Estudiante.Grado;
            string numero = Estudiante.Id.ToString();
            string condicionFinal = CondicionFinal;

            // Construir HTML para el PDF (SIN MEDIA QUERIES)
            var sb = new StringBuilder();
            sb.Append(@"
    <html>
    <head>
        <meta charset='utf-8'>
        <style>
            * { box-sizing: border-box; }
            body { font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; font-size:13px; margin:0; padding:15px; background:#f8fafc; line-height:1.4; }
            .document-container { max-width:100%; width:100%; margin:0 auto; background:white; padding:25px; border-radius:8px; border:1px solid #e2e8f0; }
            .header { display:flex; justify-content:space-between; align-items:flex-start; margin-bottom:25px; padding:20px; border:1px solid #e2e8f0; border-radius:6px; background:#fafbfc; gap:20px; }
            .header-left { display:flex; align-items:center; gap:20px; flex:1; min-width:300px; }
            .logo img { width:70px; height:70px; border-radius:50%; border:2px solid #e2e8f0; object-fit:cover; }
            .info-block { line-height:1.6; min-width:200px; }
            .info-block span { font-size:12px; font-weight:500; color:#6b7280; text-transform:uppercase; letter-spacing:0.5px; }
            .data-underline { font-weight:600; font-size:14px; color:#1f2937; border-bottom:1px solid #3b82f6; padding:2px 0; margin:3px 0 10px 0; display:inline-block; }
            .situacion-final { border:1px solid #e2e8f0; border-radius:6px; min-width:220px; background:white; }
            .situacion-final table { width:100%; border-collapse:collapse; font-size:12px; }
            .situacion-final th, .situacion-final td { border:1px solid #e2e8f0; padding:8px; text-align:center; vertical-align:middle; }
            .situacion-final .header-sf { background:#f3f4f6; font-weight:600; color:#374151; }
            .situacion-final .promovido-check { background:#d1fae5; color:#065f46; font-weight:bold; }
            .main-content { width:100%; }
            .main-content table { width:100%; border-collapse:collapse; }
            .main-content td { vertical-align:top; padding:10px; }
            .calificaciones-wrapper { width:70%; }
            .calificaciones-table { width:100%; border-collapse:collapse; font-size:11px; border:1px solid #e2e8f0; border-radius:6px; overflow:hidden; background:white; }
            .calificaciones-table th { border:1px solid #d1d5db; padding:10px 6px; text-align:center; background:#f9fafb; color:#374151; font-weight:600; font-size:10px; }
            .calificaciones-table td { border:1px solid #e5e7eb; padding:8px 6px; text-align:center; background:white; font-size:11px; font-weight:400; }
            .asignatura-column { text-align:left !important; padding-left:10px !important; font-weight:500; color:#1f2937; background:#f8fafc !important; width:35%; min-width:180px; }
            .rotated-header { writing-mode: vertical-rl; text-orientation:mixed; height:70px; width:30px; font-size:9px; padding:4px 2px; font-weight:600; }
            .periodo-header { width:35px; background:#eff6ff !important; color:#1d4ed8; }
            .final-column { background:#ecfdf5 !important; font-weight:600; color:#065f46; width:45px; }
            .extraordinaria-column { background:#fef3c7 !important; color:#92400e; font-weight:500; width:40px; }
            .situacion-column { background:#f0f9ff !important; color:#1e40af; font-weight:600; width:40px; }
            .referencias-wrapper { width:28%; }
            .referencias { width:100%; border-collapse:collapse; font-size:11px; border:1px solid #e2e8f0; border-radius:6px; overflow:hidden; background:white; }
            .referencias th, .referencias td { border:1px solid #e5e7eb; padding:8px 10px; text-align:left; }
            .referencias th { background:#f9fafb; font-weight:600; text-align:center; color:#374151; font-size:10px; }
            .referencias td:first-child { font-weight:600; color:#3b82f6; background:#f8fafc; text-align:center; width:60px; }
        </style>
    </head>
    <body>
    <div class='document-container'>
");

            // Logo path
            var logoPath = new Uri(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/R.jpg")).AbsoluteUri;

            sb.Append($@"
        <div class='header'>
            <div class='header-left'>
                <div class='logo'><img src='{logoPath}' alt='Logo'></div>
                <div class='info-block'>
                    <span>Curso:</span>
                    <p class='data-underline'>{curso}</p>
                    <span>Nombre(s) y apellido(s):</span>
                    <p class='data-underline'>{nombreCompleto}</p>
                </div>
                <div class='info-block'>
                    <span>Número:</span>
                    <p class='data-underline'>{numero}</p>
                </div>
            </div>
            <div class='situacion-final'>
                <table>
                    <thead>
                        <tr><th colspan='2' class='header-sf'>Situación Final</th></tr>
                        <tr><td class='header-sf'>Promovido/a</td><td class='header-sf'>Repitente</td></tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td class='data-sf {(esPromovido ? "promovido-check" : "")}'>{(esPromovido ? "✓" : "")}</td>
                            <td class='data-sf {(!esPromovido ? "promovido-check" : "")}'>{(!esPromovido ? "✓" : "")}</td>
                        </tr>
                        <tr><td colspan='2' class='header-sf'>Condición Final</td></tr>
                        <tr><td colspan='2' class='data-sf'>{condicionFinal}</td></tr>
                    </tbody>
                </table>
            </div>
        </div>
");

            // Usar tabla tradicional en lugar de grid
            sb.Append(@"
        <div class='main-content'>
            <table>
                <tr>
                    <td class='calificaciones-wrapper'>
                        <table class='calificaciones-table'>
                            <thead>
                                <tr>
                                    <th rowspan='2' class='asignatura-column'>Asignaturas Académicas</th>
                                    <th colspan='4'>Calificación por Períodos</th>
                                    <th rowspan='2' class='rotated-header final-column'>Calificación Final</th>
                                    <th rowspan='2' class='rotated-header extraordinaria-column'>Calificación Extraordinaria</th>
                                    <th rowspan='2' class='rotated-header extraordinaria-column'>Calificación Extraordinaria 2</th>
                                    <th rowspan='2' class='rotated-header situacion-column'>Situación Final</th>
                                </tr>
                                <tr>
                                    <th class='rotated-header periodo-header'>P1</th>
                                    <th class='rotated-header periodo-header'>P2</th>
                                    <th class='rotated-header periodo-header'>P3</th>
                                    <th class='rotated-header periodo-header'>P4</th>
                                </tr>
                            </thead>
                            <tbody>");

            foreach (var asignatura in Asignaturas)
            {
                sb.Append($@"
                                <tr>
                                    <td class='asignatura-column'>{asignatura.Nombre}</td>
                                    <td>{ObtenerNota(asignatura.Id, "1")}</td>
                                    <td>{ObtenerNota(asignatura.Id, "2")}</td>
                                    <td>{ObtenerNota(asignatura.Id, "3")}</td>
                                    <td>{ObtenerNota(asignatura.Id, "4")}</td>
                                    <td class='final-column'>{ObtenerPromedio(asignatura.Id)}</td>
                                    <td class='extraordinaria-column'></td>
                                    <td class='extraordinaria-column'></td>
                                    <td class='situacion-column'></td>
                                </tr>");
            }

            sb.Append(@"
                            </tbody>
                        </table>
                    </td>
                    <td class='referencias-wrapper'>
                        <table class='referencias'>
                            <thead><tr><th>Sigla</th><th>Descripción</th></tr></thead>
                            <tbody>
                                <tr><td>P1</td><td>Primer Período</td></tr>
                                <tr><td>P2</td><td>Segundo Período</td></tr>
                                <tr><td>P3</td><td>Tercer Período</td></tr>
                                <tr><td>P4</td><td>Cuarto Período</td></tr>
                                <tr><td>A</td><td>Aprobado</td></tr>
                                <tr><td>R</td><td>Reprobado</td></tr>
                                <tr><td>C.E.</td><td>Calificación Especial</td></tr>
                                <tr><td>% A.A.</td><td>% Asistencia Anual</td></tr>
                                <tr><td>C.G.</td><td>Calificación General</td></tr>
                                <tr><td>R.P.</td><td>Recuperación Pedagógica</td></tr>
                                <tr><td>N.C.</td><td>No Completado</td></tr>
                                <tr><td>C.F.</td><td>Calificación Final</td></tr>
                                <tr><td>C.E.1</td><td>Cal. Extraordinaria 1</td></tr>
                                <tr><td>C.E.2</td><td>Cal. Extraordinaria 2</td></tr>
                                <tr><td>S.F.</td><td>Situación Final</td></tr>
                            </tbody>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
    </div></body></html>");

            // Convertir HTML a PDF
            HtmlToPdf converter = new HtmlToPdf();
            converter.Options.PdfPageSize = PdfPageSize.A4;
            converter.Options.PdfPageOrientation = PdfPageOrientation.Landscape;
            PdfDocument doc = converter.ConvertHtmlString(sb.ToString());
            byte[] pdf = doc.Save();
            doc.Close();

            return File(pdf, "application/pdf", $"Boletin_{nombreCompleto}.pdf");
        }

        // Generar PDF de todo un grado
        public async Task<IActionResult> OnGetPdfGradoAsync(string grado)
        {
            if (string.IsNullOrEmpty(grado))
                return RedirectToPage();

            var estudiantesDelGrado = await _context.Estudiantes
                .Where(e => e.Grado == grado)
                .OrderBy(e => e.Nombre)
                .ToListAsync();

            if (!estudiantesDelGrado.Any())
                return RedirectToPage();

            var sb = new StringBuilder();

            // Estilos CSS compartidos (SIN MEDIA QUERIES)
            sb.Append(@"
    <html>
    <head>
        <meta charset='utf-8'>
        <style>
            * { box-sizing: border-box; }
            body { font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; font-size:13px; margin:0; padding:15px; background:#f8fafc; line-height:1.4; }
            .document-container { max-width:100%; width:100%; margin:0 auto; background:white; padding:25px; border-radius:8px; border:1px solid #e2e8f0; page-break-after: always; }
            .header { display:flex; justify-content:space-between; align-items:flex-start; margin-bottom:25px; padding:20px; border:1px solid #e2e8f0; border-radius:6px; background:#fafbfc; gap:20px; }
            .header-left { display:flex; align-items:center; gap:20px; flex:1; min-width:300px; }
            .logo img { width:70px; height:70px; border-radius:50%; border:2px solid #e2e8f0; object-fit:cover; }
            .info-block { line-height:1.6; min-width:200px; }
            .info-block span { font-size:12px; font-weight:500; color:#6b7280; text-transform:uppercase; letter-spacing:0.5px; }
            .data-underline { font-weight:600; font-size:14px; color:#1f2937; border-bottom:1px solid #3b82f6; padding:2px 0; margin:3px 0 10px 0; display:inline-block; }
            .situacion-final { border:1px solid #e2e8f0; border-radius:6px; min-width:220px; background:white; }
            .situacion-final table { width:100%; border-collapse:collapse; font-size:12px; }
            .situacion-final th, .situacion-final td { border:1px solid #e2e8f0; padding:8px; text-align:center; vertical-align:middle; }
            .situacion-final .header-sf { background:#f3f4f6; font-weight:600; color:#374151; }
            .situacion-final .promovido-check { background:#d1fae5; color:#065f46; font-weight:bold; }
            .main-content { width:100%; }
            .main-content table { width:100%; border-collapse:collapse; }
            .main-content td { vertical-align:top; padding:10px; }
            .calificaciones-wrapper { width:70%; }
            .calificaciones-table { width:100%; border-collapse:collapse; font-size:11px; border:1px solid #e2e8f0; border-radius:6px; overflow:hidden; background:white; }
            .calificaciones-table th { border:1px solid #d1d5db; padding:10px 6px; text-align:center; background:#f9fafb; color:#374151; font-weight:600; font-size:10px; }
            .calificaciones-table td { border:1px solid #e5e7eb; padding:8px 6px; text-align:center; background:white; font-size:11px; font-weight:400; }
            .asignatura-column { text-align:left !important; padding-left:10px !important; font-weight:500; color:#1f2937; background:#f8fafc !important; width:35%; min-width:180px; }
            .rotated-header { writing-mode: vertical-rl; text-orientation:mixed; height:70px; width:30px; font-size:9px; padding:4px 2px; font-weight:600; }
            .periodo-header { width:35px; background:#eff6ff !important; color:#1d4ed8; }
            .final-column { background:#ecfdf5 !important; font-weight:600; color:#065f46; width:45px; }
            .extraordinaria-column { background:#fef3c7 !important; color:#92400e; font-weight:500; width:40px; }
            .situacion-column { background:#f0f9ff !important; color:#1e40af; font-weight:600; width:40px; }
            .referencias-wrapper { width:28%; }
            .referencias { width:100%; border-collapse:collapse; font-size:11px; border:1px solid #e2e8f0; border-radius:6px; overflow:hidden; background:white; }
            .referencias th, .referencias td { border:1px solid #e5e7eb; padding:8px 10px; text-align:left; }
            .referencias th { background:#f9fafb; font-weight:600; text-align:center; color:#374151; font-size:10px; }
            .referencias td:first-child { font-weight:600; color:#3b82f6; background:#f8fafc; text-align:center; width:60px; }
        </style>
    </head>
    <body>
");

            var logoPath = new Uri(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/R.jpg")).AbsoluteUri;
            string curso = "6to En Desarrollo y Administración de Aplicaciones Informáticas";

            // Generar un boletín por cada estudiante
            foreach (var est in estudiantesDelGrado)
            {
                // Obtener asignaturas y calificaciones
                var asignaturas = await _context.Asignaturas.OrderBy(a => a.Nombre).ToListAsync();
                var calificaciones = await _context.Calificaciones
                    .Where(c => c.ID_Estudiante == est.Id)
                    .ToListAsync();

                // Calcular situación final
                const int NOTA_MINIMA_APROBACION = 70;
                int asignaturasReprobadas = 0;

                foreach (var asignatura in asignaturas)
                {
                    var notaFinal = calificaciones.FirstOrDefault(c => c.ID_Asignatura == asignatura.Id && c.Periodo == "4");
                    if (notaFinal != null && notaFinal.Nota < NOTA_MINIMA_APROBACION)
                    {
                        asignaturasReprobadas++;
                    }
                }

                string situacionFinal, condicionFinal;
                if (asignaturasReprobadas == 0)
                {
                    situacionFinal = "Promovido";
                    condicionFinal = "Aprobó satisfactoriamente todas las asignaturas.";
                }
                else if (asignaturasReprobadas >= 1 && asignaturasReprobadas <= 2)
                {
                    situacionFinal = "Promovido";
                    condicionFinal = $"Pendiente en {asignaturasReprobadas} asignatura(s). Debe completar el proceso de recuperación.";
                }
                else
                {
                    situacionFinal = "Repitente";
                    condicionFinal = $"Reprobó {asignaturasReprobadas} asignaturas. Debe cursar el grado nuevamente.";
                }

                bool esPromovido = situacionFinal == "Promovido";
                string nombreCompleto = $"{est.Nombre} {est.Apellido}";

                // Header del boletín
                sb.Append($@"
    <div class='document-container'>
        <div class='header'>
            <div class='header-left'>
                <div class='logo'><img src='{logoPath}' alt='Logo'></div>
                <div class='info-block'>
                    <span>Curso:</span>
                    <p class='data-underline'>{curso}</p>
                    <span>Nombre(s) y apellido(s):</span>
                    <p class='data-underline'>{nombreCompleto}</p>
                </div>
                <div class='info-block'>
                    <span>Número:</span>
                    <p class='data-underline'>{est.Id}</p>
                </div>
            </div>
            <div class='situacion-final'>
                <table>
                    <thead>
                        <tr><th colspan='2' class='header-sf'>Situación Final</th></tr>
                        <tr><td class='header-sf'>Promovido/a</td><td class='header-sf'>Repitente</td></tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td class='data-sf {(esPromovido ? "promovido-check" : "")}'>{(esPromovido ? "✓" : "")}</td>
                            <td class='data-sf {(!esPromovido ? "promovido-check" : "")}'>{(!esPromovido ? "✓" : "")}</td>
                        </tr>
                        <tr><td colspan='2' class='header-sf'>Condición Final</td></tr>
                        <tr><td colspan='2' class='data-sf'>{condicionFinal}</td></tr>
                    </tbody>
                </table>
            </div>
        </div>
");

                // Usar tabla tradicional
                sb.Append(@"
        <div class='main-content'>
            <table>
                <tr>
                    <td class='calificaciones-wrapper'>
                        <table class='calificaciones-table'>
                            <thead>
                                <tr>
                                    <th rowspan='2' class='asignatura-column'>Asignaturas Académicas</th>
                                    <th colspan='4'>Calificación por Períodos</th>
                                    <th rowspan='2' class='rotated-header final-column'>Calificación Final</th>
                                    <th rowspan='2' class='rotated-header extraordinaria-column'>Calificación Extraordinaria</th>
                                    <th rowspan='2' class='rotated-header extraordinaria-column'>Calificación Extraordinaria 2</th>
                                    <th rowspan='2' class='rotated-header situacion-column'>Situación Final</th>
                                </tr>
                                <tr>
                                    <th class='rotated-header periodo-header'>P1</th>
                                    <th class='rotated-header periodo-header'>P2</th>
                                    <th class='rotated-header periodo-header'>P3</th>
                                    <th class='rotated-header periodo-header'>P4</th>
                                </tr>
                            </thead>
                            <tbody>");

                foreach (var asig in asignaturas)
                {
                    var n1 = calificaciones.FirstOrDefault(c => c.ID_Asignatura == asig.Id && c.Periodo == "1")?.Nota.ToString("0") ?? "-";
                    var n2 = calificaciones.FirstOrDefault(c => c.ID_Asignatura == asig.Id && c.Periodo == "2")?.Nota.ToString("0") ?? "-";
                    var n3 = calificaciones.FirstOrDefault(c => c.ID_Asignatura == asig.Id && c.Periodo == "3")?.Nota.ToString("0") ?? "-";
                    var n4 = calificaciones.FirstOrDefault(c => c.ID_Asignatura == asig.Id && c.Periodo == "4")?.Nota.ToString("0") ?? "-";

                    var parciales = calificaciones
                        .Where(c => c.ID_Asignatura == asig.Id && (c.Periodo == "1" || c.Periodo == "2" || c.Periodo == "3"))
                        .Select(c => c.Nota).ToList();
                    var promedio = parciales.Count > 0 ? parciales.Average().ToString("0") : "-";

                    sb.Append($@"
                                <tr>
                                    <td class='asignatura-column'>{asig.Nombre}</td>
                                    <td>{n1}</td>
                                    <td>{n2}</td>
                                    <td>{n3}</td>
                                    <td>{n4}</td>
                                    <td class='final-column'>{promedio}</td>
                                    <td class='extraordinaria-column'></td>
                                    <td class='extraordinaria-column'></td>
                                    <td class='situacion-column'></td>
                                </tr>");
                }

                sb.Append(@"
                            </tbody>
                        </table>
                    </td>
                    <td class='referencias-wrapper'>
                        <table class='referencias'>
                            <thead><tr><th>Sigla</th><th>Descripción</th></tr></thead>
                            <tbody>
                                <tr><td>P1</td><td>Primer Período</td></tr>
                                <tr><td>P2</td><td>Segundo Período</td></tr>
                                <tr><td>P3</td><td>Tercer Período</td></tr>
                                <tr><td>P4</td><td>Cuarto Período</td></tr>
                                <tr><td>A</td><td>Aprobado</td></tr>
                                <tr><td>R</td><td>Reprobado</td></tr>
                                <tr><td>C.E.</td><td>Calificación Especial</td></tr>
                                <tr><td>% A.A.</td><td>% Asistencia Anual</td></tr>
                                <tr><td>C.G.</td><td>Calificación General</td></tr>
                                <tr><td>R.P.</td><td>Recuperación Pedagógica</td></tr>
                                <tr><td>N.C.</td><td>No Completado</td></tr>
                                <tr><td>C.F.</td><td>Calificación Final</td></tr>
                                <tr><td>C.E.1</td><td>Cal. Extraordinaria 1</td></tr>
                                <tr><td>C.E.2</td><td>Cal. Extraordinaria 2</td></tr>
                                <tr><td>S.F.</td><td>Situación Final</td></tr>
                            </tbody>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
    </div>");
            }

            sb.Append("</body></html>");

            // Convertir HTML a PDF
            HtmlToPdf converter = new HtmlToPdf();
            converter.Options.PdfPageSize = PdfPageSize.A4;
            converter.Options.PdfPageOrientation = PdfPageOrientation.Landscape;
            PdfDocument doc = converter.ConvertHtmlString(sb.ToString());
            byte[] pdf = doc.Save();
            doc.Close();

            return File(pdf, "application/pdf", $"Boletines_Grado_{grado}.pdf");
        }
    }
}