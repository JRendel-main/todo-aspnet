using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Todo.Application.Shared.Response;
using Todo.Persistence.Context;
using TODO.APPLICATION.Dashboard.Models;

namespace TODO.APPLICATION.Dashboard.Queries
{
    public class Query : IRequest<Response>
    {
        public Guid UserId { get; set; }
    }

    public class QueryHandler : IRequestHandler<Query, Response>
    {
        private readonly TodoDbContext _context;
        private readonly IMapper _mapper;
        public QueryHandler(TodoDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<Response> Handle(Query request, CancellationToken cancellationToken)
        {
            try
            {
                var query = _context.TodoItems.Where(x => x.UserId == request.UserId);

                var totalTodos = await query.CountAsync(cancellationToken);
                var totalDoneTodos = await query.CountAsync(x => x.IsDone, cancellationToken);
                var totalPendingTodos = totalTodos - totalDoneTodos;

                var totalHighPriority = await query.CountAsync(x => x.PriorityLevel == 2, cancellationToken); // Using enum values
                var totalImmediatePriority = await query.CountAsync(x => x.PriorityLevel == 3, cancellationToken);
                var totalLowPriority = await query.CountAsync(x => x.PriorityLevel == 1, cancellationToken);

                var completionPercentage = totalTodos > 0 ? (double)totalDoneTodos / totalTodos * 100 : 0;

                var recentTodos = await query
                    .OrderByDescending(x => x.CreatedAt)
                    .Take(5)
                    .Select(x => new TodoItemSummaryModel
                    {
                        Title = x.Title,
                        IsDone = x.IsDone,
                        PriorityLevel = x.PriorityLevel
                    })
                    .ToListAsync(cancellationToken);

                return new SuccessResponse<DashboardSummaryModel>(new DashboardSummaryModel
                {
                    TotalTodos = totalTodos,
                    TotalDoneTodos = totalDoneTodos,
                    TotalPendingTodos = totalPendingTodos,
                    TotalHighPriority = totalHighPriority,
                    TotalImmediatePriority = totalImmediatePriority,
                    TotalLowPriority = totalLowPriority,
                    CompletionPercentage = Math.Round(completionPercentage, 2),
                    RecentTodos = recentTodos
                });
            }
            catch (Exception e)
            {
                return new BadRequestResponse(e.GetBaseException().Message);
            }
        }
    }
}