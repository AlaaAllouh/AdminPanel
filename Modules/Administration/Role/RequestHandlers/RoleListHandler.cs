using MyRequest = Serenity.Services.ListRequest;
using MyResponse = Serenity.Services.ListResponse<_adminPanel.Administration.RoleRow>;
using MyRow = _adminPanel.Administration.RoleRow;


namespace _adminPanel.Administration;
public interface IRoleListHandler : IListHandler<MyRow, MyRequest, MyResponse> { }

public class RoleListHandler : ListRequestHandler<MyRow, MyRequest, MyResponse>, IRoleListHandler
{
    public RoleListHandler(IRequestContext context)
         : base(context)
    {
    }
}