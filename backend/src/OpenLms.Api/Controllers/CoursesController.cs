using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenLms.Api.Extensions;
using OpenLms.Application.Common;
using OpenLms.Application.Courses;

namespace OpenLms.Api.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController(CourseService courses) : ControllerBase
{
    private const string Staff = "Instructor,Admin";
    private CurrentUser Me => User.ToCurrentUser();

    [HttpGet]
    public async Task<IActionResult> GetPublished() =>
        Ok(await courses.GetPublishedAsync());

    [HttpGet("mine"), Authorize(Roles = Staff)]
    public async Task<IActionResult> GetManaged() =>
        Ok(await courses.GetManagedAsync(Me));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var course = await courses.GetByIdAsync(id, Me);
        return course is null ? NotFound() : Ok(course);
    }

    [HttpPost, Authorize(Roles = Staff)]
    public async Task<IActionResult> Create(CourseRequest request)
    {
        var id = await courses.CreateAsync(request, Me);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:guid}"), Authorize(Roles = Staff)]
    public async Task<IActionResult> Update(Guid id, CourseRequest request) =>
        await courses.UpdateAsync(id, request, Me) ? NoContent() : NotFound();

    [HttpDelete("{id:guid}"), Authorize(Roles = Staff)]
    public async Task<IActionResult> Delete(Guid id) =>
        await courses.DeleteAsync(id, Me) ? NoContent() : NotFound();

    [HttpPost("{id:guid}/lessons"), Authorize(Roles = Staff)]
    public async Task<IActionResult> AddLesson(Guid id, LessonRequest request)
    {
        var lessonId = await courses.AddLessonAsync(id, request, Me);
        return lessonId is null ? NotFound() : Ok(new { id = lessonId });
    }

    [HttpPut("{id:guid}/lessons/{lessonId:guid}"), Authorize(Roles = Staff)]
    public async Task<IActionResult> UpdateLesson(Guid id, Guid lessonId, LessonRequest request) =>
        await courses.UpdateLessonAsync(id, lessonId, request, Me) ? NoContent() : NotFound();

    [HttpDelete("{id:guid}/lessons/{lessonId:guid}"), Authorize(Roles = Staff)]
    public async Task<IActionResult> DeleteLesson(Guid id, Guid lessonId) =>
        await courses.DeleteLessonAsync(id, lessonId, Me) ? NoContent() : NotFound();

    [HttpPost("{id:guid}/enroll"), Authorize]
    public async Task<IActionResult> Enroll(Guid id) =>
        await courses.EnrollAsync(id, Me) ? NoContent() : NotFound();
}