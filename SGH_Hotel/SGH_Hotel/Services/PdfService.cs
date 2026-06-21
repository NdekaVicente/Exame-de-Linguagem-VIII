using iTextSharp.text;
using iTextSharp.text.pdf;
using SGH_Hotel.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System;
using System.IO;
using WinFont = System.Drawing.Font;
using PdfFont = iTextSharp.text.Font;

namespace SGH_Hotel.Services
{
    public class PdfService
    {
        public void GerarFactura(
            Factura factura,
            Cliente cliente,
            Quarto quarto,
            int noites)
        {
            //  Validação básica para evitar erros
            if (factura == null || cliente == null || quarto == null)
                throw new ArgumentNullException("Dados da factura incompletos.");

            string pasta = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "FacturasHotel");

            if (!Directory.Exists(pasta))
                Directory.CreateDirectory(pasta);

            string caminho = Path.Combine(
                pasta,
                $"Factura_{factura.IdFactura}.pdf");

            Document documento = new Document(PageSize.A4);

            PdfWriter.GetInstance(documento,
                new FileStream(caminho, FileMode.Create));

            documento.Open();

           

            // FONTES (SEM AMBIGUIDADE TOTAL)
            iTextSharp.text.Font titulo = FontFactory.GetFont(
                FontFactory.HELVETICA_BOLD,
                20,
                BaseColor.BLACK);

            iTextSharp.text.Font normal = FontFactory.GetFont(
                FontFactory.HELVETICA,
                12,
                BaseColor.BLACK);

            // ===== CONTEÚDO DO PDF =====
            documento.Add(new Paragraph("HOTEL KUILO", titulo));

            documento.Add(new Paragraph(" "));
            documento.Add(new Paragraph("FACTURA", titulo));
            documento.Add(new Paragraph(" "));

            documento.Add(new Paragraph($"Data: {DateTime.Now:dd/MM/yyyy}", normal));
            documento.Add(new Paragraph($"Cliente: {cliente.Nome}", normal));
            documento.Add(new Paragraph($"Quarto: {quarto.Numero}", normal));
            documento.Add(new Paragraph($"Tipo: {quarto.Tipo}", normal));
            documento.Add(new Paragraph($"Noites: {noites}", normal));

            documento.Add(new Paragraph(" "));

            documento.Add(new Paragraph($"Hospedagem: {factura.TotalNoites:N2} Kz", normal));
            documento.Add(new Paragraph($"Serviços: {factura.TotalServicos:N2} Kz", normal));
            documento.Add(new Paragraph($"IVA: {factura.IVA:N2} Kz", normal));

            documento.Add(new Paragraph($"TOTAL: {factura.TotalPagar:N2} Kz", titulo));

            documento.Close();

            // Abrir PDF automaticamente
            Process.Start(new ProcessStartInfo
            {
                FileName = caminho,
                UseShellExecute = true
            });
        }
    }
}