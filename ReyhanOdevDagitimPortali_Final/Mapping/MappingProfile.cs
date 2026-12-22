using AutoMapper;
using ReyhanOdevDagitimPortali.Models;
using ReyhanOdevDagitimPortali.ViewModels;

namespace ReyhanOdevDagitimPortali.Mapping
{
    /// <summary>
    /// AutoMapper Profil Sınıfı: Entity (Model) ve ViewModel nesneleri arasındaki dönüşümleri yönetir.
    /// </summary>
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Course <-> CourseViewModel
            CreateMap<Course, CourseViewModel>()
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Teacher != null ? src.Teacher.FullName : "Atanmadı"))
                .ForMember(dest => dest.AssignmentCount, opt => opt.MapFrom(src => src.Assignments.Count));

            CreateMap<CourseViewModel, Course>()
                .ForMember(dest => dest.Teacher, opt => opt.Ignore())
                .ForMember(dest => dest.Assignments, opt => opt.Ignore());

            // Classroom <-> ClassroomViewModel
            CreateMap<Classroom, ClassroomViewModel>()
                .ForMember(dest => dest.StudentCount, opt => opt.MapFrom(src => src.Students.Count))
                .ForMember(dest => dest.AssignmentCount, opt => opt.MapFrom(src => src.AssignmentClassrooms.Count));

            CreateMap<ClassroomViewModel, Classroom>()
                .ForMember(dest => dest.Students, opt => opt.Ignore())
                .ForMember(dest => dest.AssignmentClassrooms, opt => opt.Ignore());

            // Assignment <-> AssignmentViewModel
            CreateMap<Assignment, AssignmentViewModel>()
                .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Course != null ? src.Course.CourseName : string.Empty))
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Teacher != null ? src.Teacher.FullName : string.Empty))
                .ForMember(dest => dest.ExistingAttachmentPath, opt => opt.MapFrom(src => src.AttachmentPath))
                .ForMember(dest => dest.SubmissionCount, opt => opt.MapFrom(src => src.Submissions.Count))
                .ForMember(dest => dest.SelectedClassroomIds, opt => opt.MapFrom(src => src.AssignmentClassrooms.Select(ac => ac.ClassroomId).ToList()))
                .ForMember(dest => dest.ClassroomNames, opt => opt.MapFrom(src => src.AssignmentClassrooms
                    .Where(ac => ac.Classroom != null)
                    .Select(ac => ac.Classroom!.ClassName)
                    .ToList()))
                .ForMember(dest => dest.SelectedStudentIds, opt => opt.MapFrom(src => src.AssignmentStudents.Select(ast => ast.StudentId).ToList()))
                .ForMember(dest => dest.StudentNames, opt => opt.MapFrom(src => src.AssignmentStudents
                    .Where(ast => ast.Student != null)
                    .Select(ast => ast.Student!.FullName)
                    .ToList()));

            CreateMap<AssignmentViewModel, Assignment>()
                .ForMember(dest => dest.Course, opt => opt.Ignore())
                .ForMember(dest => dest.Teacher, opt => opt.Ignore())
                .ForMember(dest => dest.Submissions, opt => opt.Ignore())
                .ForMember(dest => dest.AssignmentClassrooms, opt => opt.Ignore())
                .ForMember(dest => dest.AssignmentStudents, opt => opt.Ignore())
                .ForMember(dest => dest.AttachmentPath, opt => opt.Ignore())
                .ForMember(dest => dest.TeacherId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore());

            // Submission -> SubmissionReviewViewModel
            CreateMap<Submission, SubmissionReviewViewModel>()
                .ForMember(dest => dest.AssignmentTitle, opt => opt.MapFrom(src => src.Assignment != null ? src.Assignment.Title : string.Empty))
                .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Assignment != null && src.Assignment.Course != null ? src.Assignment.Course.CourseName : string.Empty))
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student != null ? src.Student.FullName : string.Empty));

            // AppUser <-> UserViewModel
            CreateMap<AppUser, UserViewModel>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Password, opt => opt.Ignore());

            CreateMap<UserViewModel, AppUser>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(_ => true));
        }
    }
}
