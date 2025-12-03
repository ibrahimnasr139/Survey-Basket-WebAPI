using SurveyBasketApi.Contract.Common;
using SurveyBasketApi.Contract.QuestionsDTO;
using SurveyBasketApi.Contract.RolesDTO;

namespace SurveyBasketApi.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Map PollRequest → Poll
            CreateMap<PollRequest, Poll>();


            // Map Poll → PollResponse
            CreateMap<Poll, PollResponce>();


            // Map QuestionRequest → Question
            CreateMap<QuestionRequest, Question>()
                .ForMember(dest => dest.Answers, opt => opt.MapFrom(src => src.Answers.Select(a => new Answer
                {
                    Content = a,
                    IsActive = true
                })));


            // Map Question → QuestionResponce
            CreateMap<Question, QuestionResponce>();


            // Map Answer → AnswerResponce
            CreateMap<Answer, AnswerResponce>();


            // Map VoteAnswerRequest → VoteAnswer
            CreateMap<VoteAnswerRequest, VoteAnswer>();


            // Map RegisterRequest → ApplicationUser
            CreateMap<RegisterRequest, ApplicationUser>();


            // Map ApplicationRole → RoleResponce
            CreateMap<ApplicationRole, RolesResponce>();


            // Map PaginatedList<T> → PaginatedResponse<T>
            CreateMap(typeof(PaginatedList<>), typeof(PaginatedResponse<>));
        }
    }
}
