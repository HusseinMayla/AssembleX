using AssembleX.Core.DTOs;
using AssembleX.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssembleX.Web.Controllers.Api
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class ComponentsController : ControllerBase
    {
        private readonly IComponentManager _componentManager;

        public ComponentsController(IComponentManager componentManager)
        {
            _componentManager = componentManager;
        }

        /// <summary>
        /// Retrieves filtered hardware components with pagination.
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Get([FromQuery] ComponentFilterDto filter)
        {
            var result = await _componentManager.GetFilteredComponentsAsync(filter);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves detailed information for a specific component including retailer listings and reviews.
        /// </summary>
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var component = await _componentManager.GetComponentDetailsByIdAsync(id);
            if (component == null) return NotFound(new { message = $"Component with ID {id} not found." });
            return Ok(component);
        }
    }

    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class BuildsController : ControllerBase
    {
        private readonly IPcBuildManager _buildManager;

        public BuildsController(IPcBuildManager buildManager)
        {
            _buildManager = buildManager;
        }

        /// <summary>
        /// Retrieves public community PC builds with pagination.
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetPublic([FromQuery] int page = 1, [FromQuery] int pageSize = 9, [FromQuery] string? search = null)
        {
            var result = await _buildManager.GetPublicBuildsAsync(page, pageSize, search);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves a PC build by its unique share code (e.g. BX-9941A2).
        /// </summary>
        [HttpGet("share/{shareCode}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetByShareCode(string shareCode)
        {
            var build = await _buildManager.GetBuildByShareCodeAsync(shareCode);
            if (build == null) return NotFound(new { message = $"Build with ShareCode '{shareCode}' not found." });
            return Ok(build);
        }

        /// <summary>
        /// Creates a new PC build.
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Create([FromBody] PcBuildCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _buildManager.CreateBuildAsync(dto, null, "API Client");
            return CreatedAtAction(nameof(GetByShareCode), new { shareCode = created.ShareCode }, created);
        }
    }

    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryManager _categoryManager;

        public CategoriesController(ICategoryManager categoryManager)
        {
            _categoryManager = categoryManager;
        }

        /// <summary>
        /// Retrieves all hardware component categories.
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _categoryManager.GetAllCategoriesAsync();
            return Ok(categories);
        }
    }
}
