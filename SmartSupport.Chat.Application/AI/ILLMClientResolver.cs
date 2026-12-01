namespace SmartSupport.Chat.Application.AI
{
    public interface ILLMClientResolver
    {
        ILLMClient Resolve();
    }
}
