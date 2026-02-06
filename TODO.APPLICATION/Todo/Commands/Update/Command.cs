using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Todo.Application.Shared.Response;
using Todo.Persistence.Context;

namespace TODO.APPLICATION.Todo.Commands.Update
{
    public class Command : IRequest<Response>
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public bool IsDone { get; set; }
    }

    public class CommandHandler(TodoDbContext context) : IRequestHandler<Command, Response>
    {
        public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
        {
            var entity = await context.TodoItems
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.UserId == request.UserId, cancellationToken);

            if (entity == null) return new NotFoundResponse("Todo not found!");

            entity.IsDone = request.IsDone;
            entity.DateDone = request.IsDone ? DateTime.UtcNow : DateTime.MinValue;

            await context.SaveChangesAsync(cancellationToken);

            return new SuccessResponse<bool>(true);
        }
    }
}