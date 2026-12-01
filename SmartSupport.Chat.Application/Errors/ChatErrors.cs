using SmartSupport.BuildingBlocks.Results;

namespace SmartSupport.Chat.Application.Errors
{
    public static class ChatErrors
    {
        public static readonly Error Unauthenticated = Error.Unauthorized(
            "Chat.Unauthenticated",
            "An authenticated user is required.");

        public static readonly Error ConversationNotFound = Error.NotFound(
            "Chat.ConversationNotFound",
            "Conversation was not found.");

        public static readonly Error EmptyMessage = Error.Validation(
            "Chat.EmptyMessage",
            "Message content is required.");

        public static readonly Error MessageTooLong = Error.Validation(
            "Chat.MessageTooLong",
            "Message content must not exceed 4000 characters.");

        public static readonly Error ConversationArchived = Error.Conflict(
            "Chat.ConversationArchived",
            "Messages cannot be sent to an archived conversation.");
    }
}
