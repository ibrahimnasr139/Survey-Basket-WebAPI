using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SurveyBasketApi.Contract.RolesDTO;
using System.Threading.Tasks;

namespace SurveyBasketApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            this._roleService = roleService;
        }

        [HttpGet("")]
        [HasPermission(Permissions.GetRoles)]
        public async Task<IActionResult> GetAll([FromQuery] bool includeDisabled)
        {
            var roles = await _roleService.GetAllAsync(includeDisabled);
            return Ok(roles); 
        }


        [HttpGet("{id}")]
        [HasPermission(Permissions.GetRoles)]
        public async Task<IActionResult> GetById([FromRoute] string id)
        {
           var result = await _roleService.GetByIdAsync(id);
            return result.IsT0
                ? Ok(result.Value)
                : Problem(statusCode: StatusCodes.Status404NotFound, title: result.AsT1.Code, detail: result.AsT1.Description);
        }


        [HttpPost("")]
        [HasPermission(Permissions.AddRoles)]
        public async Task<IActionResult> AddRole([FromBody] RoleRequest request)
        {
            var result = await _roleService.AddRoleAsync(request);
            return result.IsT0
                ? CreatedAtAction(nameof(GetById), new {result.AsT0.Id},result.Value)
                : Problem(statusCode: StatusCodes.Status400BadRequest, title: result.AsT1.Code, detail: result.AsT1.Description);
        }


        [HttpPut("{roleId}")]
        [HasPermission(Permissions.UpdateRoles)]
        public async Task<IActionResult> UpdateRole([FromRoute] string roleId ,[FromBody] RoleRequest request)
        {
            var result = await _roleService.UpdateRoleAsync(roleId, request);
            return result.IsT0
                ? NoContent()
                : Problem(statusCode: StatusCodes.Status400BadRequest, title: result.AsT1.Code, detail: result.AsT1.Description);
        }


        [HttpPut("{roleId}/toggle-status")]
        [HasPermission(Permissions.UpdateRoles)]
        public async Task<IActionResult> ToggleStatus([FromRoute] string roleId)
        {
            var result = await _roleService.ToggleStatusAsync(roleId);
            return result.IsT0
                ? NoContent()
                : Problem(statusCode: StatusCodes.Status400BadRequest, title: result.AsT1.Code, detail: result.AsT1.Description);
        }
    }
}
