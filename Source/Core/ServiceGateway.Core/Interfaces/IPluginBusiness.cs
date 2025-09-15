namespace ServiceGateway.Core.Interfaces
{
    public interface IPluginBusiness
    {
        void Initialize();
        bool TryStop();
    }
}