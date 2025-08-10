
namespace _adminPanel;

public interface IDirectoryService
{
    AppServices.DirectoryEntry Validate(string username, string password);
}