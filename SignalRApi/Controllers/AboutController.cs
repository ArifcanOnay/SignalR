using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SignalR.Businnes.Layer.Abstract;
using SignalR.Dto.Layer.AboutDto;
using SignalR.Entitiy.Layer.Entities;

namespace SignalRApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutController : ControllerBase
    {
        private readonly IGenericService<About> _aboutService;

        public AboutController(IAboutService aboutService)
        {
            _aboutService = aboutService;
        }
        [HttpGet]
        public IActionResult AboutList()
        {

            var abouts = _aboutService.TGetAll();
            return Ok(abouts);
        }
        [HttpPost]
        public IActionResult CreateAbout(CreateAboutDto createAboutDto)
        {
            //Diyecem ki burda AutoMapper kullanarak CreateAboutDto yu About a çeviricem ama kullanmıyorum.
            if (createAboutDto == null)
            {
                return BadRequest("Geçersiz About verisi.");
            }
            About about = new About()
            {
                Name = createAboutDto.Name,
                Description = createAboutDto.Description,
                ImageUrl = createAboutDto.ImageUrl,
            };
_aboutService.TAdd(about);
            return Ok("Hakkında bilgisi basariyla eklendi.");

        }
        [HttpDelete]
        public IActionResult DeleteAbout(int id)
        {
            var about = _aboutService.TGetById(id);
            if (about == null)
            {
                return NotFound();
            }
            _aboutService.TDelete(about);
            return Ok("Hakkında bilgisi  basariyla silindi.");
        }
        [HttpPut]
        public IActionResult UpdateAbout(UpdateAboutDto updateAboutDto)
        {
            //Diyecem ki burda AutoMapper kullanarak UpdateAboutDto yu About a çeviricem ama kullanmıyorum.
            About about = new About()
            {
                AboutId = updateAboutDto.AboutId,
                Name = updateAboutDto.Name,
                Description = updateAboutDto.Description,
                ImageUrl = updateAboutDto.ImageUrl,

            };
            _aboutService.TUpdate(about);
            return Ok("Hakkında bilgisi basariyla güncellendi.");
        }
        [HttpGet("GetAbout")]
        public IActionResult GetAbout(int id)
        {
            var about = _aboutService.TGetById(id);
            if (about == null)
            {
                return NotFound();
            }
            return Ok(about);
        }
    }

}
