namespace net_app.Management;

public interface IManageCommand
{
    Task RunAsync(IServiceProvider services, string[] args);
}
