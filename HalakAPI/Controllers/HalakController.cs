using HalakAPI.Models;
using HalakAPI.Models.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HalakAPI.Controllers
{
    [Route("Halak")]
    [ApiController]
    public class HalakController : ControllerBase
    {
        [HttpGet("FajMeretTo")]
        public async Task<IActionResult> GetFajMeretTo()
        {
            using (var context = new HalakContext())
            {
                try
                {
                    var fajMeretToList = context.Halaks
                        .Include(h => h.To)
                        .Select(h => new HalAdatDto
                        {
                            faj = h.Faj,
                            meretCm = (decimal)h.MeretCm,
                            ToNeve = h.To.Nev == null ? "Ismeretlen" : h.To.Nev.ToString()
                        })
                        .ToList();

                    return StatusCode(200, fajMeretToList);
                }
                catch (Exception ex)
                {
                    return StatusCode(400, $"Hiba a feldolgozás közben: {ex.Message}");
                }
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddNewHal(AddNewHalDto addNewHalDto)
        {
            using (var context = new HalakContext())
            {
                try
                {
                    var newhal = new Halak
                    {
                        Nev = addNewHalDto.Nev,
                        Faj = addNewHalDto.Faj,
                        MeretCm = addNewHalDto.MeretCm
                    };
                    if (newhal != null)
                    {
                        context.Halaks.Add(newhal);
                        context.SaveChanges();
                        return StatusCode(200, "Sikeres rögzítés");
                    }
                    return StatusCode(400, "Üres objektum nem rögzíthető!");
                }
                catch (Exception ex)
                {
                    return StatusCode(400, $"Hiba a feldolgozás közben: {ex.Message}");
                }
            }
        }
        [HttpPut]
        public async Task<IActionResult> UpdateHal(UpdateHalDto updateHalDto)
        {
            using (var context = new HalakContext())
            {
                try
                {
                    var halToUpdate = context.Halaks.FirstOrDefault(h => h.Id == updateHalDto.Id);
                    if (halToUpdate != null)
                    {
                        halToUpdate.Nev = updateHalDto.Nev;
                        halToUpdate.Faj = updateHalDto.Faj;
                        halToUpdate.MeretCm = updateHalDto.MeretCm;

                        context.SaveChanges();
                        return StatusCode(200, "Sikeres módosítás");
                    }
                    return StatusCode(404, "Nincs ilyen azonosítójú hal");
                }
                catch (Exception ex)
                {
                    return StatusCode(400, $"Hiba a feldolgozás közben: {ex.Message}");
                }
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            using (var context = new HalakContext())
            {
                try
                {
                    var halToDelete = context.Halaks.FirstOrDefault(h => h.Id == id);
                    if (halToDelete != null)
                    {
                        context.Halaks.Remove(halToDelete);
                        context.SaveChanges();
                        return StatusCode(200, "Sikeres törlés");
                    }
                    return StatusCode(404, "Nincs ilyen azonosítójú hal");
                }
                catch (Exception ex)
                {
                    return StatusCode(400, $"Hiba a feldolgozás közben: {ex.Message}");
                }
            }
        }
    }
}
