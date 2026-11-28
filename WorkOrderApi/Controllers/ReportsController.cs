using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Reporting.NETCore;
using WorkOrderApi.Data;

namespace WorkOrderApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController(AppDbContext db, IWebHostEnvironment env) : ControllerBase
{
    [HttpGet("work-orders/pdf")]
    public async Task<IActionResult> ExportWorkOrdersPdf()
    {
        var rdlcPath = Path.Combine(env.ContentRootPath, "Reports", "Report1.rdlc");
        if (!System.IO.File.Exists(rdlcPath))
            return NotFound("RDLC report file not found.");

        var rows = await db.WorkOrders
            .AsNoTracking()
            .OrderByDescending(w => w.CreatedAt)
            .Select(w => new
            {
                w.Id,
                w.Title,
                Status = w.Status.ToString(),
                Priority = w.Priority.ToString(),
                CreatedAt = w.CreatedAt.ToString("yyyy-MM-dd")
            })
            .ToListAsync();

        var report = new LocalReport();
        using var stream = System.IO.File.OpenRead(rdlcPath);
        report.LoadReportDefinition(stream);

        report.DataSources.Add(new ReportDataSource("WorkOrdersDataSet", rows));

        byte[] pdfBytes = report.Render("PDF");
        return File(pdfBytes, "application/pdf", "WorkOrdersReport.pdf");
    }
}