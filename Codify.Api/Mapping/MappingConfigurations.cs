using Codify.Api.Contracts.AssessmentAttempts;
using Codify.Api.Contracts.Assessments;
using Codify.Api.Contracts.Lessons;
using Codify.Api.Contracts.Units;

namespace Codify.Api.Mapping;

public class MappingConfigurations : IRegister
{
	public void Register(TypeAdapterConfig config)
	{
		config.NewConfig<RegisterRequest, ApplicationUser>()
			.Map(dest => dest.UserName, src => src.Email);

		config.NewConfig<(ApplicationUser user, IList<string> roles), UserResponse>()
				.Map(dest => dest, src => src.user)
				.Map(dest => dest.Roles, src => src.roles);

		config.NewConfig<CreateUserRequest, ApplicationUser>()
			.Map(dest => dest.UserName, src => src.Email);

		config.NewConfig<Lesson, UnitLessonResponse>()
			.Map(dest => dest.HasVideo, src => src.VideoUrl != null)
			.Map(dest => dest.MaterialsCount, src => src.Materials.Count);

		config.NewConfig<Lesson, LessonSummaryResponse>()
			.Map(dest => dest.HasVideo, src => src.VideoUrl != null)
			.Map(dest => dest.MaterialsCount, src => src.Materials.Count);

        config.NewConfig<Assessment, AssessmentResponse>()
            .Map(dest => dest.UnitIds, src => src.AssessmentUnits.Select(au => au.UnitId));

        config.NewConfig<Assessment, AssessmentSummaryResponse>()
            .Map(dest => dest.QuestionsCount, src => src.Questions.Count);

        config.NewConfig<AssessmentAttempt, AttemptHistoryResponse>()
            .Map(dest => dest.AttemptId, src => src.Id);

    }
}