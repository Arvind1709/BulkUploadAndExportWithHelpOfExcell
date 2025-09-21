using BulkUploadAndExportWithHelpOfExcell.Models;
using BulkUploadAndExportWithHelpOfExcell.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using OfficeOpenXml;
using System.Data;
using OfficeOpenXml;
using OfficeOpenXml;
//using OfficeOpenXml.LicenseContext;

namespace BulkUploadAndExportWithHelpOfExcell.Controllers
{
    public class ClientController : Controller
    {
        private readonly ClientDAL _dal;
        private readonly BulkUploadService _bulkUploadService;
        private readonly IWebHostEnvironment _env;
        private const int PageSize = 10;
        public ClientController(ClientDAL dal, BulkUploadService bulkUploadService, IWebHostEnvironment env)
        {
            _dal = dal;
            _bulkUploadService = bulkUploadService;
            _env = env;

            // ✅ Set EPPlus 8+ license for non-commercial use
            // ExcelPackage.License = LicenseContext.NonCommercial;
        }

        //public IActionResult Index()
        //{
        //    var clients = _dal.GetAllClients();
        //    return View(clients);
        //}

        public IActionResult Index(int pageNumber = 1)
        {
            var result = _dal.GetClientsPaged(pageNumber, PageSize);
            var totalPages = (int)Math.Ceiling((double)result.TotalCount / PageSize);

            ViewBag.PageNumber = pageNumber;
            ViewBag.TotalPages = totalPages;

            return View(result.Clients);
        }

        // GET: Client/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Client/Create
        [HttpPost]
        public IActionResult Create(ClientModel client)
        {
            if (ModelState.IsValid)
            {
                _dal.AddClient(client);
                TempData["Message"] = "Client created successfully!";
                return RedirectToAction("Create");
            }
            return View(client);
        }




        // GET: Client/Upload
        public IActionResult Upload()
        {
            return View();
        }

        // POST: Client/Upload
        [HttpPost]
        public IActionResult Upload(IFormFile excelFile)
        {
            if (excelFile != null && excelFile.Length > 0)
            {
                // 1. Save file temporarily
                string uploadPath = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                string filePath = Path.Combine(uploadPath, excelFile.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    excelFile.CopyTo(stream);
                }

                try
                {
                    // 2. Call service to bulk insert
                    _bulkUploadService.BulkInsertClientsFromExcel(filePath);
                    TempData["Message"] = "Clients uploaded successfully!";
                }
                catch (Exception ex)
                {
                    TempData["Message"] = "Error: " + ex.Message;
                }
                finally
                {
                    // Optional: Delete file after processing
                    if (System.IO.File.Exists(filePath))
                        System.IO.File.Delete(filePath);
                }
            }
            else
            {
                TempData["Message"] = "Please select an Excel file to upload.";
            }

            return RedirectToAction("Upload");
        }

        // GET: Client/Export
        public IActionResult Export()
        {
            DataTable dt = new DataTable();

            // 1. Read data from Clients table
            using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-US2RJ9L;Initial Catalog=BulkUploadWithExcelAndExportWithExcel;Integrated Security=True;Trust Server Certificate=True"))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Clients", conn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            // 2. Create Excel file using EPPlus
            // ✅ Set license context for EPPlus
            //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (ExcelPackage package = new ExcelPackage())
            {
                ExcelWorksheet ws = package.Workbook.Worksheets.Add("Clients");

                // Load DataTable into worksheet starting from cell A1
                ws.Cells["A1"].LoadFromDataTable(dt, true);

                // Auto-fit columns for readability
                ws.Cells[ws.Dimension.Address].AutoFitColumns();

                // Return file as download
                var fileBytes = package.GetAsByteArray();
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Clients.xlsx");
            }
        }
    }
}
