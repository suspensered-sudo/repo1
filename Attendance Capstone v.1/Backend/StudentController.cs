using Microsoft.AspNetCore.Mvc;
using AttendanceAPI.Models;
using AttendanceAPI.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AttendanceAPI.Controllers
{
    [ApiController]
    [Route("api/student")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        /// <summary>
        /// Get student profile by ID
        /// GET /api/student/STU001
        /// </summary>
        [HttpGet("{studentId}")]
        public IActionResult GetProfile(string studentId)
        {
            try
            {
                if (string.IsNullOrEmpty(studentId))
                    return BadRequest(new { message = "Student ID is required" });

                var profile = _studentService.GetStudentProfile(studentId);
                if (profile == null)
                    return NotFound(new { message = "Student not found" });

                return Ok(new
                {
                    id = profile.Id,
                    studentId = profile.StudentId,
                    fullName = profile.FullName,
                    email = profile.Email,
                    program = profile.Program ?? "",
                    yearLevel = profile.YearLevel ?? ""
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetProfile: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Update student profile
        /// PUT /api/student/STU001
        /// </summary>
        [HttpPut("{studentId}")]
        public IActionResult UpdateProfile(string studentId, [FromBody] StudentDTO studentDTO)
        {
            try
            {
                if (string.IsNullOrEmpty(studentId))
                    return BadRequest(new { message = "Student ID is required" });

                if (studentDTO == null)
                    return BadRequest(new { message = "Student data is required" });

                if (string.IsNullOrWhiteSpace(studentDTO.FullName) || string.IsNullOrWhiteSpace(studentDTO.Email))
                    return BadRequest(new { message = "Full Name and Email are required" });

                var updated = _studentService.UpdateStudentProfile(studentId, studentDTO);
                if (updated == null)
                    return NotFound(new { message = "Student not found" });

                return Ok(new
                {
                    message = "Profile updated successfully",
                    id = updated.Id,
                    studentId = updated.StudentId,
                    fullName = updated.FullName,
                    email = updated.Email,
                    program = updated.Program ?? "",
                    yearLevel = updated.YearLevel ?? ""
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateProfile: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Record new attendance
        /// POST /api/student/attendance
        /// </summary>
        [HttpPost("attendance")]
        public IActionResult RecordAttendance([FromBody] AttendanceDTO attendanceDTO)
        {
            try
            {
                var studentId = Request.Headers["StudentId"].FirstOrDefault() ?? "STU001";

                if (attendanceDTO == null)
                    return BadRequest(new { message = "Attendance data is required" });

                var record = _studentService.RecordAttendance(studentId, attendanceDTO);
                if (record == null)
                    return BadRequest(new { message = "Failed to record attendance" });

                return Ok(new { message = "Attendance recorded", data = record });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Get attendance records for student
        /// GET /api/student/attendance/records
        /// </summary>
        [HttpGet("attendance/records")]
        public IActionResult GetAttendanceRecords()
        {
            try
            {
                var studentId = Request.Headers["StudentId"].FirstOrDefault() ?? "STU001";

                var records = _studentService.GetStudentAttendanceRecords(studentId);
                return Ok(records ?? new List<Attendance>());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Get attendance statistics
        /// GET /api/student/stats
        /// </summary>
        [HttpGet("stats")]
        public IActionResult GetAttendanceStats()
        {
            try
            {
                var studentId = Request.Headers["StudentId"].FirstOrDefault() ?? "STU001";

                var stats = _studentService.GetAttendanceStatistics(studentId);
                return Ok(new
                {
                    total = stats?.total ?? 0,
                    present = stats?.present ?? 0,
                    absent = stats?.absent ?? 0,
                    late = stats?.late ?? 0,
                    excused = stats?.excused ?? 0,
                    attendancePercentage = stats?.attendancePercentage ?? 0,
                    rate = stats?.rate ?? 0,
                    streak = stats?.streak ?? 0
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAttendanceStats: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Delete attendance record
        /// DELETE /api/student/attendance/1
        /// </summary>
        [HttpDelete("attendance/{recordId}")]
        public IActionResult DeleteAttendance(int recordId)
        {
            try
            {
                var deleted = _studentService.DeleteAttendanceRecord(recordId);
                if (!deleted)
                    return NotFound(new { message = "Attendance record not found" });

                return Ok(new { message = "Attendance record deleted" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Get student courses
        /// GET /api/student/courses
        /// </summary>
        [HttpGet("courses")]
        public IActionResult GetCourses()
        {
            try
            {
                var studentId = Request.Headers["StudentId"].FirstOrDefault() ?? "STU001";

                var courses = _studentService.GetStudentCourses(studentId);
                return Ok(courses ?? new List<Course>());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Add course for student
        /// POST /api/student/courses
        /// </summary>
        [HttpPost("courses")]
        public IActionResult AddCourse([FromBody] CourseDTO courseDTO)
        {
            try
            {
                var studentId = Request.Headers["StudentId"].FirstOrDefault() ?? "STU001";

                if (courseDTO == null)
                    return BadRequest(new { message = "Course data is required" });

                var course = _studentService.AddCourse(studentId, courseDTO);
                if (course == null)
                    return BadRequest(new { message = "Failed to add course" });

                return Ok(new { message = "Course added", data = course });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Remove course
        /// DELETE /api/student/courses/1
        /// </summary>
        [HttpDelete("courses/{courseId}")]
        public IActionResult RemoveCourse(int courseId)
        {
            try
            {
                var removed = _studentService.RemoveCourse(courseId);
                if (!removed)
                    return NotFound(new { message = "Course not found" });

                return Ok(new { message = "Course removed" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Get weekly report
        /// GET /api/student/reports/weekly
        /// </summary>
        [HttpGet("reports/weekly")]
        public IActionResult GetWeeklyReport()
        {
            try
            {
                var studentId = Request.Headers["StudentId"].FirstOrDefault() ?? "STU001";

                var report = _studentService.GetWeeklyReport(studentId);
                return Ok(report);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Get monthly report
        /// GET /api/student/reports/monthly
        /// </summary>
        [HttpGet("reports/monthly")]
        public IActionResult GetMonthlyReport()
        {
            try
            {
                var studentId = Request.Headers["StudentId"].FirstOrDefault() ?? "STU001";

                var report = _studentService.GetMonthlyReport(studentId);
                return Ok(report);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}