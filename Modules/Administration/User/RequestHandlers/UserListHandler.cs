using MyRequest = _adminPanel.Administration.UserListRequest;
using MyResponse = Serenity.Services.ListResponse<_adminPanel.Administration.UserRow>;
using MyRow = _adminPanel.Administration.UserRow;

namespace _adminPanel.Administration;
public interface IUserListHandler : IListHandler<MyRow, MyRequest, MyResponse> { }

public class UserListHandler : ListRequestHandler<MyRow, MyRequest, MyResponse>, IUserListHandler
{
    public UserListHandler(IRequestContext context)
         : base(context)
    {
    }
}