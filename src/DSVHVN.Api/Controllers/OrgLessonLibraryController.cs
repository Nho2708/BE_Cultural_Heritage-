using DSVHVN.Api.Common;
using DSVHVN.Api.Security;
using DSVHVN.Application.Common;
using DSVHVN.Application.Lessons;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSVHVN.Api.Controllers;

/// <summary>
/// Khu Quản trị trường: thư viện bài mẫu dùng chung mọi trường, chỉ đọc (màn hình Thư viện bài mẫu của quản trị trường). Cùng danh sách và cùng bản xem trước
/// với giáo viên: bài đã được quản trị hệ thống duyệt, đang Đã xuất bản và còn di sản đang xuất bản. Quản trị trường xem để giới thiệu cho giáo viên của trường;
/// dùng bài cho lớp là việc của giáo viên (khu Giáo viên). Giáo viên, học sinh nhận 403.
/// </summary>
[Route("api/v1/org/lesson-library")]
[Authorize(Policy = Policies.OrgAdmin)]
[ProducesResponseType<ApiResponse<object>>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ApiResponse<object>>(StatusCodes.Status403Forbidden)]
public sealed class OrgLessonLibraryController(LessonSampleService samples) : ApiControllerBase
{
    /// <summary>
    /// Thư viện bài mẫu: lọc theo cấp (<c>level</c>), khối (<c>grade</c>), di sản, chủ đề chương trình (<c>topicId</c>), từ khóa trong tiêu đề; <c>sort</c> = NEWEST (mặc định)
    /// hoặc POPULAR. Mỗi dòng có trích tóm tắt, số phần, số bài kiểm tra, người soạn, trường và số lượt dùng.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<ApiResponse<PagedResult<LessonLibraryItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<PagedResult<LessonLibraryItemDto>>>> List(
        [FromQuery] int? level, [FromQuery] int? grade, [FromQuery] long? heritageId, [FromQuery] string? keyword, [FromQuery] LessonLibrarySort? sort,
        [FromQuery] int? page, [FromQuery] int? pageSize, [FromQuery] int? topicId, CancellationToken ct)
        => OkEnvelope(await samples.ListLibraryAsync(CurrentActor, new LessonLibraryQuery(level, grade, heritageId, keyword, sort, page, pageSize, topicId), ct));

    /// <summary>Xem trước một bài mẫu: thẻ bài, bài như học sinh thấy (không mã bài học, không tên lớp) và các bài kiểm tra kèm theo. 404 khi bài không ở thư viện.</summary>
    [HttpGet("{lessonId:long}")]
    [ProducesResponseType<ApiResponse<LessonLibraryDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<LessonLibraryDetailDto>>> Get(long lessonId, CancellationToken ct)
        => OkEnvelope(await samples.GetLibraryAsync(CurrentActor, lessonId, ct));
}
