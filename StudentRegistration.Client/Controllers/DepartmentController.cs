using System.Text;
using StudentRegistration.Client.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace StudentRegistration.Client.Controllers
{
    public class DepartmentController : Controller
    {
        Uri baseAddress = new Uri("http://localhost:5038/api");
        private readonly HttpClient _client;

        public DepartmentController()
        {
            _client = new HttpClient();
            _client.BaseAddress = baseAddress;
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<DepartmentViewModel> departmentList = new List<DepartmentViewModel>();
            HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/Department/Get").Result;

            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                departmentList = JsonConvert.DeserializeObject<List<DepartmentViewModel>>(data);
            }
            return View(departmentList);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(DepartmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string data = JsonConvert.SerializeObject(model);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = _client.PostAsync(_client.BaseAddress + "/Department/Post", content).Result;
            
            if (response.IsSuccessStatusCode)
            {
                TempData["successMessage"] = "Department Created.";
                return RedirectToAction("Index");
            }
            else
            {
                string errorMessage = response.Content.ReadAsStringAsync().Result;
                TempData["errorMessage"] = errorMessage;
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            DepartmentViewModel department = new DepartmentViewModel();
            HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/Department/Get/" + id).Result;
            
            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                department = JsonConvert.DeserializeObject<DepartmentViewModel>(data);
            }

            return View(department);
        }

        [HttpPost]
        public IActionResult Edit(DepartmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string data = JsonConvert.SerializeObject(model);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = _client.PutAsync(_client.BaseAddress + "/Department/Put", content).Result;

            if (response.IsSuccessStatusCode)
            {
                TempData["successMessage"] = "Department Updated.";
                return RedirectToAction("Index");
            }
            else
            {
                string errorMessage = response.Content.ReadAsStringAsync().Result;
                TempData["errorMessage"] = errorMessage;
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            DepartmentViewModel department = new DepartmentViewModel();
            HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/Department/Get/" + id).Result;
            
            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                department = JsonConvert.DeserializeObject<DepartmentViewModel>(data);
            }
            return View(department);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            HttpResponseMessage response = _client.DeleteAsync(_client.BaseAddress + "/Department/Delete/" + id).Result;
            
            if (response.IsSuccessStatusCode)
            {
                TempData["successMessage"] = "Department deleted successfully.";
            }
            else
            {
                string errorMessage = response.Content.ReadAsStringAsync().Result;
                TempData["errorMessage"] = errorMessage;
            }
            
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Students(int id)
        {
            List<StudentViewModel> studentList = new List<StudentViewModel>();
            DepartmentViewModel department = new DepartmentViewModel();
            
            // Get department details
            HttpResponseMessage departmentResponse = _client.GetAsync(_client.BaseAddress + "/Department/Get/" + id).Result;
            if (departmentResponse.IsSuccessStatusCode)
            {
                string departmentData = departmentResponse.Content.ReadAsStringAsync().Result;
                department = JsonConvert.DeserializeObject<DepartmentViewModel>(departmentData);
            }
            
            // Get students in department
            HttpResponseMessage studentsResponse = _client.GetAsync(_client.BaseAddress + "/Department/GetStudents/" + id).Result;
            if (studentsResponse.IsSuccessStatusCode)
            {
                string studentsData = studentsResponse.Content.ReadAsStringAsync().Result;
                studentList = JsonConvert.DeserializeObject<List<StudentViewModel>>(studentsData);
            }
            
            ViewBag.Department = department;
            return View(studentList);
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