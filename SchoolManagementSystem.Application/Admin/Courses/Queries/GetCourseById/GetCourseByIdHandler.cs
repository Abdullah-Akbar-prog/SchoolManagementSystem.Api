using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SchoolManagementSystem.Application.Common.Responses;
using SchoolManagementSystem.Application.DTO_s.Course;
using SchoolManagementSystem.Domain.Enums;
using SchoolManagementSystem.Domain.Models;
using SchoolManagementSystem.Domain.RepositoryContract;

namespace SchoolManagementSystem.Application.Admin.Courses.Queries.GetCourseById
{
    class GetCourseByIdHandler : IRequestHandler<GetCourseByIdQuery, ResponseDto<CourseDto>>
    {
        private readonly IGenericRepository<Course> genericRepository;
        private readonly IMapper mapper;
        private readonly ILogger<GetCourseByIdHandler> logger;

        public GetCourseByIdHandler(IGenericRepository<Course> genericRepository, IMapper mapper, ILogger<GetCourseByIdHandler> logger)
        {
            this.genericRepository = genericRepository;
            this.mapper = mapper;
            this.logger = logger;
        }

        public async Task<ResponseDto<CourseDto>> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var course = await genericRepository
                .GetAllAsNoTracking()
                .Where(c => c.Id == request.Id)
                .ProjectTo<CourseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);

                if (course == null)
                {
                    logger.LogWarning("Course With Id {courseId} not found", request.Id);
                    return ResponseDto<CourseDto>.Error(ErrorCode.NotFound, $"Course with Id {request.Id} not Found");
                }
                logger.LogInformation("Course with ID {CourseId} retrieved successfully", request.Id);
                return ResponseDto<CourseDto>.Success(course, $"Course with id {request.Id} retrieved successfully");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to retrive course with Id {CourseId}", request.Id);
                return ResponseDto<CourseDto>.Error(ErrorCode.DatabaseError, "Failed to retrive course.");
            }
        }
    }
}