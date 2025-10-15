using Backend.DTOs;
using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskItemController(ICommonService<TaskItemDTO, TaskItemInsertDTO, TaskItemUpdateDTO> service) : ControllerBase
    {
        private ICommonService<TaskItemDTO, TaskItemInsertDTO, TaskItemUpdateDTO> _service = service;

        [HttpGet("tasks")]
        public async Task<IEnumerable<TaskItemDTO>> Get()
        {
            return await _service.Get();
        }
        [HttpPost("tasks")]
        public async Task<ActionResult<TaskItemDTO>> AddTaskItem([FromBody]TaskItemInsertDTO taskItemInsert)
        {

            var taskItemDTO = await _service.Add(taskItemInsert);

            //return CreatedAtAction("AddTaskItem", new { id = taskItemDTO.Id }, taskItemDTO);
            return Created("", taskItemDTO);
        }
    }
}