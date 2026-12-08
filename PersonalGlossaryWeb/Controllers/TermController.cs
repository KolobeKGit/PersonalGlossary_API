using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using PersonalGlossary_API.Models.DTO;
using PersonalGlossaryWeb.Services.IServices;

namespace PersonalGlossaryWeb.Controllers
{
    public class TermController : Controller
    {
        private readonly ITermService _termService;
        private readonly IMapper _mapper;

        public TermController(ITermService termService, IMapper mapper)
        {
            _termService = termService;
            _mapper = mapper;
        }
        public async Task<IActionResult> Index()
        {
            List<TermDTO> termsList = new();
            try
            {
                var response = await _termService.GetAllAsync<ApiResponse<List<TermDTO>>>();
                if (response != null && response.Success && response.Data != null)
                {
                    termsList = response.Data;
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = $"An error occured: {ex.Message}";
            }
            return View(termsList);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TermCreateDTO createDTO)
        {
            if (!ModelState.IsValid)
            {
                return View(createDTO);
            }
            try
            {
                var response = await _termService.CreateAsync<ApiResponse<TermDTO>>(createDTO);
                if (response != null && response.Success && response.Data != null)
                {
                    TempData["success"] = "Term created successfully";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = $"An error occured: {ex.Message}";
            }
            return View(createDTO);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if(id <= 0)
            {
                TempData["error"] = "Invalid term ID";
                return RedirectToAction(nameof(Index));
            }
            try
            {
                var response = await _termService.GetAsync<ApiResponse<TermDTO>>(id);
                if (response != null && response.Success && response.Data != null )
                {
                    return View(_mapper.Map<TermUpdateDTO>(response.Data));
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = $"An error occured: {ex.Message}";
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TermUpdateDTO updateDTO)
        {
            try
            {
                var response = await _termService.UpdateAsync<ApiResponse<TermDTO>>(updateDTO);
                if(response != null && response.Success && response.Data != null)
                {
                    TempData["success"] = "Term updated successfully";
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = $"An error occured: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }

        
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                TempData["error"] = "Invalid term ID";
                return RedirectToAction(nameof(Index));
            }
            try
            {
                var response = await _termService.GetAsync<ApiResponse<TermDTO>>(id);
                if (response != null && response.Success && response.Data != null)
                {
                    return View(response.Data);
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = $"An error occured: {ex.Message}";
            }
            return View();
            
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(TermDTO termDTO)
        {
            try
            {
                var response = await _termService.DeleteAsync<ApiResponse<object>>(termDTO.Id);
                if (response != null && response.Success && response.Data != null)
                {
                    TempData["success"] = "Term deleted successfully";

                }
            }
            catch (Exception ex)
            {
                TempData["error"] = $"An error occured: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
