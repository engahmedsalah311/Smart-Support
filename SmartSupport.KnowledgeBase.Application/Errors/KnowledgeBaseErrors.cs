using SmartSupport.BuildingBlocks.Results;

namespace SmartSupport.KnowledgeBase.Application.Errors
{
    public static class KnowledgeBaseErrors
    {
        public static readonly Error TenantRequired = Error.Unauthorized(
            "KnowledgeBase.TenantRequired",
            "An authenticated tenant context is required.");

        public static readonly Error AdminRequired = Error.Forbidden(
            "KnowledgeBase.AdminRequired",
            "Only tenant administrators can manage documents.");

        public static readonly Error DocumentNotFound = Error.NotFound(
            "KnowledgeBase.DocumentNotFound",
            "Document was not found.");

        public static readonly Error FileRequired = Error.Validation(
            "KnowledgeBase.FileRequired",
            "File content is required.");

        public static readonly Error OnlyPdfSupported = Error.Validation(
            "KnowledgeBase.OnlyPdfSupported",
            "Only PDF files are supported.");

        public static readonly Error EmptyFile = Error.Validation(
            "KnowledgeBase.EmptyFile",
            "File is empty.");

        public static readonly Error FileTooLarge = Error.Validation(
            "KnowledgeBase.FileTooLarge",
            "Maximum file size is 20 MB.");

        public static readonly Error TooManyPages = Error.Validation(
            "KnowledgeBase.TooManyPages",
            "Maximum page count is 500.");

        public static readonly Error InvalidPdf = Error.Validation(
            "KnowledgeBase.InvalidPdf",
            "The uploaded file is not a valid PDF document.");

        public static readonly Error DocumentBeingProcessed = Error.Conflict(
            "KnowledgeBase.DocumentBeingProcessed",
            "The document is currently being processed.");
    }
}
