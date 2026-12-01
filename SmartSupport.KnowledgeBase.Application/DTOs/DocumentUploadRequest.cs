using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.KnowledgeBase.Application.DTOs
{
    public sealed record DocumentUploadRequest(
    Stream Content,
    string FileName,
    long FileSizeBytes);
}
