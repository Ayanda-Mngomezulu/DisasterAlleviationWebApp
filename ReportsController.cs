using ClosedXML.Excel;
using Daf.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Linq;

namespace Daf.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class ReportsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public ReportsController(ApplicationDbContext db) { _db = db; }

        [HttpGet("export/donations")]
        public IActionResult ExportDonations()
        {
            var data = _db.Donations.Select(static d => new NewRecord(d.Id, d.ApplicationUserId, d.Amount, d.Currency, d.CreatedAt)).ToList();

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Donations");
            ws.Cell(1, 1).Value = "Id";
            ws.Cell(1, 2).Value = "UserId";
            ws.Cell(1, 3).Value = "Amount";
            ws.Cell(1, 4).Value = "Currency";
            ws.Cell(1, 5).Value = "CreatedAt";

            for (int i = 0; i < data.Count; i++)
            {
                var row = i + 2;
                ws.Cell(row, 1).Value = data[i].Id;
                ws.Cell(row, 2).Value = data[i].ApplicationUserId;
                ws.Cell(row, 3).Value = data[i].Amount;
                ws.Cell(row, 4).Value = data[i].Currency;
                ws.Cell(row, 5).Value = data[i].CreatedAt;
            }

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            ms.Position = 0;
            return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "donations.xlsx");
        }
    }

    internal record NewRecord(object Id, object ApplicationUserId, object Amount, object Currency, object CreatedAt);
}
