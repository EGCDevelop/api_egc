using api_egc.Models;
using api_egc.Models.Uniforms;
using api_egc.Models.Uniforms.DTO;
using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace api_egc.Utils
{
    public class StatementAccount
    {
        private const string Dark = "#1f2937";
        private const string Muted = "#6b7280";
        private const string Soft = "#f3f4f6";
        private const string Border = "#d1d5db";
        private const string Green = "#15803d";
        private const string Amber = "#b45309";

        private static readonly (int Value, Func<PaymentHistoryDetails, int> Get)[] Bills =
        [
            (1, d => d.NumberOneBills),
            (5, d => d.NumberFiveBills),
            (10, d => d.NumberTenBills),
            (20, d => d.NumberTwentyBills),
            (50, d => d.NumberFiftyBills),
            (100, d => d.NumberOneHundredBills),
            (200, d => d.TwoHundredBills),
        ];

        static StatementAccount()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        /* ---------- Utilidades ---------- */
        private static string Money(decimal value) =>
            "Q" + value.ToString("N2", CultureInfo.InvariantCulture);

        // Replica describeCash del front: "2 × Q100.00 = Q200.00, ..."
        private static string DescribeCash(IEnumerable<PaymentHistoryDetails> details, int typeMovement)
        {
            var rows = details.Where(d => d.TypeMovement == typeMovement).ToList();
            var parts = Bills
                .Select(b => (b.Value, Qty: rows.Sum(r => b.Get(r))))
                .Where(x => x.Qty > 0)
                .Select(x => $"{x.Qty} × {Money(x.Value)} = {Money(x.Value * x.Qty)}");
            return string.Join(", ", parts);
        }

        private static string PaymentStatus(decimal paid, decimal total) =>
        paid == 0 ? "PENDIENTE DE PAGO" : paid >= total ? "PAGADO" : "PAGO PARCIAL";

        private static string DeliveryStatus(List<OrderDetailSummary> details)
        {
            int delivered = details.Count(d => d.EstadoEntrega == 2);
            return delivered == 0 ? "PENDIENTE DE ENTREGA"
                 : delivered == details.Count ? "ENTREGA COMPLETA"
                 : "ENTREGA PARCIAL";
        }

        /* ---------- Método principal ---------- */
        public static byte[] CreatePdf(
            UniformOrder order,
            IntegranteFullDTO member,
            List<OrderDetailSummary> details,
            List<PaymentHistoryDTO> paymentHistory,
            string filePath)
        {
            string logoPath = filePath;
            byte[]? logo = File.Exists(logoPath) ? File.ReadAllBytes(logoPath) : null;

            string fullName = $"{member.Nombres} {member.Apellidos}";
            string paymentStatus = PaymentStatus(order.AmountPaid, order.GrandTotal);
            string deliveryStatus = DeliveryStatus(details);
            string? establishmentName = member.IdEstablecimiento == 3 ? member.OtroEstablecimientoNombre : member.NombreEstablecimiento;
            string? careerName = member.IdCarrera == 6 ? member.OtroCarreraNombre : member.NombreCarrera;

            return Document.Create(doc =>
            {
                doc.Page(page =>
                {
                    page.Size(PageSizes.Letter);
                    page.Margin(36);
                    page.DefaultTextStyle(t => t.FontSize(10).FontColor(Dark));

                    /* Encabezado */
                    page.Header().PaddingBottom(10).BorderBottom(2).BorderColor(Dark).Row(row =>
                    {
                        if (logo != null)
                            row.ConstantItem(70).Height(70).Image(logo).FitArea();

                        row.RelativeItem().PaddingLeft(14).Column(col =>
                        {
                            col.Item().Text("ESTADO DE CUENTA").FontSize(20).Bold();
                            col.Item().Text("DE UNIFORME").FontSize(13).Bold();
                            col.Item().Text("DOCUMENTO ADMINISTRATIVO").FontSize(8).FontColor(Muted);
                        });

                        row.ConstantItem(150).AlignRight().Text(
                            $"Guatemala: {DateTime.Now:dd/MM/yyyy · HH:mm}")
                            .FontSize(8).FontColor(Muted);
                    });

                    /* Contenido */
                    page.Content().PaddingVertical(12).Column(col =>
                    {
                        col.Spacing(12);

                        // Datos del integrante
                        col.Item().Element(c => SectionTitle(c, "DATOS DEL INTEGRANTE"));
                        col.Item().Border(1).BorderColor(Border).Padding(10).Column(info =>
                        {
                            info.Spacing(6);
                            info.Item().Row(r =>
                            {
                                r.RelativeItem().Element(c => Field(c, "NOMBRE COMPLETO", fullName, true));
                                r.RelativeItem().Element(c => Field(c, "ESCUADRA", member.NombreEscuadra));
                            });
                            info.Item().Row(r =>
                            {
                                r.RelativeItem().Element(c => Field(c, "ESTABLECIMIENTO", establishmentName));
                                r.RelativeItem().Element(c => Field(c, "CARRERA", careerName));
                            });
                            info.Item().Row(r =>
                            {
                                r.RelativeItem().Element(c => Field(c, "PUESTO", member.NombrePuesto));
                                r.RelativeItem().Element(c => Field(c, "ESTADO", member.EsNuevo == 1 ? "Nuevo" : "Antiguo"));
                            });
                        });

                        // Resumen de cuenta
                        col.Item().Element(c => SectionTitle(c, "RESUMEN DE CUENTA"));
                        col.Item().Row(r =>
                        {
                            r.Spacing(8);
                            r.RelativeItem().Element(c => Card(c, "TOTAL SOLICITADO", Money(order.GrandTotal)));
                            r.RelativeItem().Element(c => Card(c, "TOTAL PAGADO", Money(order.AmountPaid)));
                            r.RelativeItem().Element(c => Card(c, "SALDO PENDIENTE", Money(order.AmountPending)));
                            r.RelativeItem().Element(c => Card(c, "ESTADO DE PAGO", paymentStatus));
                        });
                        col.Item().Column(c =>
                        {
                            c.Item().Text("ESTADO DE ENTREGA").FontSize(8).FontColor(Muted);
                            c.Item().Text(deliveryStatus).Bold();
                        });

                        // Detalle de uniforme (solo precio y estado de entrega)
                        col.Item().Element(c => SectionTitle(c, "DETALLE DE UNIFORME"));
                        foreach (var rowItems in details.Chunk(3))
                        {
                            col.Item().ShowEntire().Row(r =>
                            {
                                r.Spacing(8);
                                foreach (var item in rowItems)
                                {
                                    bool delivered = item.EstadoEntrega == 2;
                                    r.RelativeItem().Border(1).BorderColor(Border).Padding(8).Column(c =>
                                    {
                                        c.Item().Text(item.Nombre).Bold().FontSize(11);
                                        c.Item().PaddingTop(4).Text("PRECIO").FontSize(8).FontColor(Muted);
                                        c.Item().Text(Money(item.Precio));
                                        c.Item().PaddingTop(6).Text(delivered ? "ENTREGADO" : "PENDIENTE")
                                            .Bold().FontSize(9).LetterSpacing(0.15f)
                                            .FontColor(delivered ? Green : Amber);
                                    });
                                }
                                // Relleno para que las tarjetas mantengan el mismo ancho
                                for (int i = rowItems.Length; i < 3; i++)
                                    r.RelativeItem();
                            });
                        }

                        // Historial de pagos
                        col.Item().EnsureSpace(120).Element(c => SectionTitle(c, "HISTORIAL DE PAGOS"));
                        foreach (var payment in paymentHistory)
                        {
                            col.Item().ShowEntire().Border(1).BorderColor(Border).Padding(8).Column(c =>
                            {
                                c.Item().Row(r =>
                                {
                                    r.RelativeItem().Text($"PAGO #{payment.NumeroPago} · {payment.FechaPagado:dd/MM/yyyy}").Bold();
                                    r.ConstantItem(90).AlignRight().Text(Money(payment.MontoPagado)).Bold();
                                });
                                c.Item().Text(
                                    $"EFECTIVO RECIBIDO {Money(payment.EfectivoRecibido)} · VUELTO {Money(payment.Vuelto)}")
                                    .FontSize(9).FontColor(Muted);

                                string received = DescribeCash(payment.Details, 1);
                                if (received.Length > 0)
                                    c.Item().Text($"RECIBIDO: {received}").FontSize(9);

                                string change = DescribeCash(payment.Details, 2);
                                if (change.Length > 0)
                                    c.Item().Text($"VUELTO: {change}").FontSize(9);
                            });
                        }

                        // Control de entregas
                        int deliveredCount = details.Count(d => d.EstadoEntrega == 2);
                        col.Item().EnsureSpace(120).Element(c => SectionTitle(c, "CONTROL DE ENTREGAS"));
                        col.Item().Row(r =>
                        {
                            r.Spacing(8);
                            r.RelativeItem().Element(c => Card(c, "SOLICITADOS", details.Count.ToString()));
                            r.RelativeItem().Element(c => Card(c, "ENTREGADOS", deliveredCount.ToString()));
                            r.RelativeItem().Element(c => Card(c, "PENDIENTES", (details.Count - deliveredCount).ToString()));
                        });
                        foreach (var item in details)
                        {
                            bool delivered = item.EstadoEntrega == 2;
                            string line = delivered
                                ? $"ENTREGADO · {item.Nombre.ToUpper()} · {item.FechaEntrega:dd/MM/yyyy}"
                                : $"PENDIENTE · {item.Nombre.ToUpper()}";
                            col.Item().Text(line).FontSize(9).FontColor(delivered ? Green : Amber);
                        }

                        // Resumen final
                        col.Item().ShowEntire().Column(c =>
                        {
                            c.Item().Element(x => SectionTitle(x, "RESUMEN FINAL"));
                            c.Item().PaddingTop(6).Element(x => SummaryLine(x, "TOTAL SOLICITADO", Money(order.GrandTotal)));
                            c.Item().Element(x => SummaryLine(x, "TOTAL PAGADO", Money(order.AmountPaid)));
                            c.Item().Element(x => SummaryLine(x, "SALDO PENDIENTE", Money(order.AmountPending)));
                            c.Item().Element(x => SummaryLine(x, "ESTADO DE PAGO", paymentStatus));
                            c.Item().Element(x => SummaryLine(x, "ESTADO DE ENTREGA", deliveryStatus));
                        });
                    });

                    /* Pie de página (un solo formato) */
                    page.Footer().BorderTop(1).BorderColor(Border).PaddingTop(4).Row(row =>
                    {
                        row.RelativeItem().Text("DOCUMENTO GENERADO POR EL SISTEMA DE ADMINISTRACIÓN.")
                            .FontSize(7).FontColor(Muted);
                        row.ConstantItem(90).AlignRight().Text(t =>
                        {
                            t.DefaultTextStyle(s => s.FontSize(7).FontColor(Muted));
                            t.Span("Página ");
                            t.CurrentPageNumber();
                            t.Span(" de ");
                            t.TotalPages();
                        });
                    });
                });
            }).GeneratePdf();
        }

        /* ---------- Componentes ---------- */
        private static void SectionTitle(IContainer c, string text) =>
            c.Background(Soft).Padding(6).Text(text).Bold().FontSize(10);

        private static void Field(IContainer c, string label, string? value, bool bold = false) =>
            c.Column(col =>
            {
                col.Item().Text(label).FontSize(8).FontColor(Muted);
                var t = col.Item().Text(value ?? "—");
                if (bold) t.Bold();
            });

        private static void Card(IContainer c, string label, string value) =>
            c.Border(1).BorderColor(Border).BorderLeft(4).BorderColor(Dark)
             .Padding(8).Column(col =>
             {
                 col.Item().Text(label).FontSize(8).FontColor(Muted);
                 col.Item().PaddingTop(4).Text(value).Bold().FontSize(13);
             });

        private static void SummaryLine(IContainer c, string label, string value) =>
            c.PaddingVertical(2).Row(r =>
            {
                r.RelativeItem().Text(label).FontColor(Muted);
                r.ConstantItem(150).AlignRight().Text(value).Bold();
            });
    }
}
