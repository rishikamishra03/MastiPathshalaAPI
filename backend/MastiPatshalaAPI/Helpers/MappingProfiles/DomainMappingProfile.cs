using AutoMapper;
using MastiPatshalaAPI.DTOs.Badges;
using MastiPatshalaAPI.DTOs.Children;
using MastiPatshalaAPI.DTOs.Courses;
using MastiPatshalaAPI.DTOs.GameScores;
using MastiPatshalaAPI.DTOs.Lessons;
using MastiPatshalaAPI.DTOs.Progress;
using MastiPatshalaAPI.DTOs.QuizQuestions;
using MastiPatshalaAPI.DTOs.Quizzes;
using MastiPatshalaAPI.DTOs.Rewards;
using MastiPatshalaAPI.DTOs.Users;
using MastiPatshalaAPI.Models;

namespace MastiPatshalaAPI.Helpers.MappingProfiles;

public class DomainMappingProfile : Profile
{
    public DomainMappingProfile()
    {
        // Users
        CreateMap<User, UserDto>();

        // Courses
        CreateMap<Course, CourseDto>();
        CreateMap<CreateCourseDto, Course>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.UpdatedAt, opt => opt.Ignore())
            .ForMember(d => d.CreatedById, opt => opt.Ignore())
            .ForMember(d => d.Lessons, opt => opt.Ignore())
            .ForMember(d => d.Quizzes, opt => opt.Ignore())
            .ForMember(d => d.ProgressRecords, opt => opt.Ignore());
        CreateMap<UpdateCourseDto, Course>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.UpdatedAt, opt => opt.Ignore())
            .ForMember(d => d.CreatedById, opt => opt.Ignore())
            .ForMember(d => d.Lessons, opt => opt.Ignore())
            .ForMember(d => d.Quizzes, opt => opt.Ignore())
            .ForMember(d => d.ProgressRecords, opt => opt.Ignore());

        // Lessons
        CreateMap<Lesson, LessonDto>();
        CreateMap<CreateLessonDto, Lesson>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.UpdatedAt, opt => opt.Ignore())
            .ForMember(d => d.Course, opt => opt.Ignore())
            .ForMember(d => d.Quizzes, opt => opt.Ignore())
            .ForMember(d => d.ProgressRecords, opt => opt.Ignore());
        CreateMap<UpdateLessonDto, Lesson>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CourseId, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.UpdatedAt, opt => opt.Ignore())
            .ForMember(d => d.Course, opt => opt.Ignore())
            .ForMember(d => d.Quizzes, opt => opt.Ignore())
            .ForMember(d => d.ProgressRecords, opt => opt.Ignore());

        // Quizzes
        CreateMap<Quiz, QuizDto>();
        CreateMap<CreateQuizDto, Quiz>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.UpdatedAt, opt => opt.Ignore())
            .ForMember(d => d.Course, opt => opt.Ignore())
            .ForMember(d => d.Lesson, opt => opt.Ignore())
            .ForMember(d => d.Questions, opt => opt.Ignore())
            .ForMember(d => d.Attempts, opt => opt.Ignore());
        CreateMap<UpdateQuizDto, Quiz>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CourseId, opt => opt.Ignore())
            .ForMember(d => d.LessonId, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.UpdatedAt, opt => opt.Ignore())
            .ForMember(d => d.Course, opt => opt.Ignore())
            .ForMember(d => d.Lesson, opt => opt.Ignore())
            .ForMember(d => d.Questions, opt => opt.Ignore())
            .ForMember(d => d.Attempts, opt => opt.Ignore());

        // Quiz questions
        CreateMap<QuizQuestion, QuizQuestionDto>();
        CreateMap<CreateQuizQuestionDto, QuizQuestion>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.UpdatedAt, opt => opt.Ignore())
            .ForMember(d => d.Quiz, opt => opt.Ignore());
        CreateMap<UpdateQuizQuestionDto, QuizQuestion>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.QuizId, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.UpdatedAt, opt => opt.Ignore())
            .ForMember(d => d.Quiz, opt => opt.Ignore());

        // Progress
        CreateMap<Progress, ProgressDto>();
        CreateMap<CreateProgressDto, Progress>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.PercentComplete, opt => opt.Ignore())
            .ForMember(d => d.LastAccessedAt, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.UpdatedAt, opt => opt.Ignore())
            .ForMember(d => d.Child, opt => opt.Ignore())
            .ForMember(d => d.Course, opt => opt.Ignore())
            .ForMember(d => d.Lesson, opt => opt.Ignore());
        CreateMap<UpdateProgressDto, Progress>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.ChildId, opt => opt.Ignore())
            .ForMember(d => d.CourseId, opt => opt.Ignore())
            .ForMember(d => d.LessonId, opt => opt.Ignore())
            .ForMember(d => d.LastAccessedAt, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.UpdatedAt, opt => opt.Ignore())
            .ForMember(d => d.Child, opt => opt.Ignore())
            .ForMember(d => d.Course, opt => opt.Ignore())
            .ForMember(d => d.Lesson, opt => opt.Ignore());

        // Rewards
        CreateMap<Reward, RewardDto>();
        CreateMap<CreateRewardDto, Reward>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.UpdatedAt, opt => opt.Ignore());
        CreateMap<UpdateRewardDto, Reward>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.UpdatedAt, opt => opt.Ignore());

        // Badges
        CreateMap<Badge, BadgeDto>();
        CreateMap<CreateBadgeDto, Badge>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.UpdatedAt, opt => opt.Ignore());
        CreateMap<UpdateBadgeDto, Badge>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.UpdatedAt, opt => opt.Ignore());

        // Game scores
        CreateMap<GameScore, GameScoreDto>();
        CreateMap<CreateGameScoreDto, GameScore>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.AchievedAt, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.UpdatedAt, opt => opt.Ignore())
            .ForMember(d => d.Child, opt => opt.Ignore())
            .ForMember(d => d.MetadataJson, opt => opt.Ignore());
        CreateMap<UpdateGameScoreDto, GameScore>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.ChildId, opt => opt.Ignore())
            .ForMember(d => d.GameName, opt => opt.Ignore())
            .ForMember(d => d.AchievedAt, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.UpdatedAt, opt => opt.Ignore())
            .ForMember(d => d.Child, opt => opt.Ignore())
            .ForMember(d => d.MetadataJson, opt => opt.Ignore());

        // Children
        CreateMap<Child, ChildDto>();
        CreateMap<CreateChildDto, Child>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.UserId, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.UpdatedAt, opt => opt.Ignore())
            .ForMember(d => d.User, opt => opt.Ignore())
            .ForMember(d => d.Parent, opt => opt.Ignore())
            .ForMember(d => d.QuizAttempts, opt => opt.Ignore())
            .ForMember(d => d.ProgressRecords, opt => opt.Ignore())
            .ForMember(d => d.GameScores, opt => opt.Ignore());
        CreateMap<UpdateChildDto, Child>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.UserId, opt => opt.Ignore())
            .ForMember(d => d.ParentId, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.UpdatedAt, opt => opt.Ignore())
            .ForMember(d => d.User, opt => opt.Ignore())
            .ForMember(d => d.Parent, opt => opt.Ignore())
            .ForMember(d => d.QuizAttempts, opt => opt.Ignore())
            .ForMember(d => d.ProgressRecords, opt => opt.Ignore())
            .ForMember(d => d.GameScores, opt => opt.Ignore());
    }
}

