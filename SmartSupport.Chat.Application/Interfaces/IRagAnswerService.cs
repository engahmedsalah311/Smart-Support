using SmartSupport.Chat.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.Chat.Application.Interfaces
{
    public interface IRagAnswerService
    {
        Task<RagAnswer> AnswerAsync(
            Guid tenantId,
            string question,
            CancellationToken cancellationToken = default);
    }
}
