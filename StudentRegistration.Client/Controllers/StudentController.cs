using System.Text;
using StudentRegistration.Client.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

namespace StudentRegistration.Client.Controllers
{
    public class StudentController : Controller
    {
        Uri baseAddress = new Uri("http://localhost:5038/api");
        private readonly HttpClient _client;

        public StudentController()
        {
            _client = new HttpClient();
            _client.BaseAddress = baseAddress;
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<StudentViewModel> studentList = new List<StudentViewModel>();
            HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/Student/Get").Result;

            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                studentList = JsonConvert.DeserializeObject<List<StudentViewModel>>(data);
            }
            return View(studentList);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Departments = GetDepartmentsSelectList();
            ViewBag.Statuses = GetStatusSelectList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(StudentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = GetDepartmentsSelectList();
                ViewBag.Statuses = GetStatusSelectList();
                return View(model);
            }

            string data = JsonConvert.SerializeObject(model);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = _client.PostAsync(_client.BaseAddress + "/Student/Post", content).Result;

            if (response.IsSuccessStatusCode)
            {
                TempData["successMessage"] = "Student Created.";
                return RedirectToAction("Index");
            }
            else
            {
                string errorMessage = response.Content.ReadAsStringAsync().Result;
                TempData["errorMessage"] = errorMessage;
                ViewBag.Departments = GetDepartmentsSelectList();
                ViewBag.Statuses = GetStatusSelectList();
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            StudentViewModel student = new StudentViewModel();
            HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/Student/Get/" + id).Result;

            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                student = JsonConvert.DeserializeObject<StudentViewModel>(data);
            }

            ViewBag.Departments = GetDepartmentsSelectList();
            ViewBag.Statuses = GetStatusSelectList();
            return View(student);
        }

        [HttpPost]
        public IActionResult Edit(StudentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = GetDepartmentsSelectList();
                ViewBag.Statuses = GetStatusSelectList();
                return View(model);
            }

            string data = JsonConvert.SerializeObject(model);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = _client.PutAsync(_client.BaseAddress + "/Student/Put", content).Result;

            if (response.IsSuccessStatusCode)
            {
                TempData["successMessage"] = "Student Updated.";
                return RedirectToAction("Index");
            }
            else
            {
                string errorMessage = response.Content.ReadAsStringAsync().Result;
                TempData["errorMessage"] = errorMessage;
                ViewBag.Departments = GetDepartmentsSelectList();
                ViewBag.Statuses = GetStatusSelectList();
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            StudentViewModel student = new StudentViewModel();
            HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/Student/Get/" + id).Result;

            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                student = JsonConvert.DeserializeObject<StudentViewModel>(data);
            }
            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            HttpResponseMessage response = _client.DeleteAsync(_client.BaseAddress + "/Student/Delete/" + id).Result;

            if (response.IsSuccessStatusCode)
            {
                TempData["successMessage"] = "Student deleted successfully.";
            }
            else
            {
                string errorMessage = response.Content.ReadAsStringAsync().Result;
                TempData["errorMessage"] = errorMessage;
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Search(string searchTerm)
        {
            List<StudentViewModel> studentList = new List<StudentViewModel>();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/Student/Search?searchTerm=" + Uri.EscapeDataString(searchTerm)).Result;

                if (response.IsSuccessStatusCode)
                {
                    string data = response.Content.ReadAsStringAsync().Result;
                    studentList = JsonConvert.DeserializeObject<List<StudentViewModel>>(data);
                }
            }

            ViewBag.SearchTerm = searchTerm;
            return View("Index", studentList);
        }

        [HttpGet]
        public IActionResult UpdateStatus(int id)
        {
            StudentViewModel student = new StudentViewModel();
            HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/Student/Get/" + id).Result;

            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                student = JsonConvert.DeserializeObject<StudentViewModel>(data);
            }

            ViewBag.Statuses = GetStatusSelectList();
            return View(student);
        }

        [HttpPost]
        public IActionResult UpdateStatus(int id, string status)
        {
            HttpResponseMessage response = _client.PutAsync(_client.BaseAddress + "/Student/UpdateStatus/" + id + "/" + Uri.EscapeDataString(status), null).Result;

            if (response.IsSuccessStatusCode)
            {
                TempData["successMessage"] = "Student status updated successfully.";
            }
            else
            {
                string errorMessage = response.Content.ReadAsStringAsync().Result;
                TempData["errorMessage"] = errorMessage;
            }

            return RedirectToAction("Index");
        }

        private List<SelectListItem> GetDepartmentsSelectList()
        {
            List<DepartmentViewModel> departments = new List<DepartmentViewModel>();
            HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/Department/Get").Result;

            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                departments = JsonConvert.DeserializeObject<List<DepartmentViewModel>>(data);
            }

            return departments.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.DepartmentName
            }).ToList();
        }

        private List<SelectListItem> GetStatusSelectList()
        {
            var statuses = new[] { "Active", "Inactive", "Graduated", "Suspended" };
            return statuses.Select(s => new SelectListItem
            {
                Value = s,
                Text = s
            }).ToList();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _client?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}