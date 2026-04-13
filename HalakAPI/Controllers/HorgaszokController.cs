using HalakAPI.Models;
using HalakAPI.Models.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HalakAPI.Models.Dtos;

namespace HalakAPI.Controllers
{
    [Route("Horgaszok")]
    [ApiController]
    public class HorgaszokController : ControllerBase
    {
        [HttpGet("All")]
        public async Task<IActionResult> GetAllHorgaszok()
        {
            try
            {
                using (var context = new HalakContext())
                {
                    return StatusCode(200, new { message = "Sikeres lekérdsezés", result = context.Horgaszoks.ToList() });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(400, "Hiba történt a lekérdezés során: " + ex.Message);
            }
        }
        [HttpGet("ById/{id}")]
        public async Task<IActionResult> GetHorgaszById(int id)
        {
            try
            {
                using (var context = new HalakContext())
                {
                    var horgasz = context.Horgaszoks.FirstOrDefault(h => h.Id == id);
                    if (horgasz !=null)
                    {
                        return StatusCode(200, new { message = "Sikeres lekérdsezés", result = horgasz });
                    }
                    return StatusCode(404, "Nincs ilyen azonosítójú horgász");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(400, "Hiba történt a lekérdezés során: " + ex.Message);
            }
        }
    }
}
