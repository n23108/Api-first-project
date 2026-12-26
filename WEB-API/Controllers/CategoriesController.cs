using DTOs;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace WEB_API.Controllers
{
    [Route("api/categories")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoriesService _categoriesService;

        public CategoriesController(ICategoriesService categoriesService)
        {
            _categoriesService = categoriesService;
        }

        // GET api/categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriesDto>>> GetAll()
        {
            return Ok(await _categoriesService.GetAllCategories());
        }

        // GET api/categories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriesDto>> GetById(int id)
        {
            var category = await _categoriesService.GetCategory(id);
            return category == null ? NotFound() : Ok(category);
        }

        // POST api/categories
        [HttpPost]
        public async Task<ActionResult<CategoriesDto>> Create([FromBody] CategoriesDto newCategory)
        {
            var createdCategory = await _categoriesService.AddCategory(newCategory);
            return CreatedAtAction(nameof(GetById), new { id = createdCategory.Id }, createdCategory);
        }

        // PUT api/categories/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CategoriesDto updatedCategory)
        {
            return this.ToNoContentResult(await _categoriesService.UpdateCategory(id, updatedCategory));
        }

        // DELETE api/categories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return this.ToNoContentResult(await _categoriesService.DeleteCategory(id));
        }
    }
}
