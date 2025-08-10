using Serenity;
using Serenity.Data;
using Serenity.Services;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using _adminPanel.souq;
using _adminPanel.Administration;

namespace adminPanel.Modules.Common.Dashboard
{
    [Route("services/Common/Dashboard/[action]")]
    public class DashboardEndpoint : ServiceEndpoint
    {
        private readonly IDbConnection _connection;

        public DashboardEndpoint(IDbConnection connection)
        {
            _connection = connection;
        }

        [HttpGet]
        public DashboardResponse GetDashboardData()
        {
            var orderCount = _connection.Count<OrderRow>();
            var customerCount = _connection.Count<UserRow>(); // عدليها حسب جدول المستخدمين الحقيقي عندك

            return new DashboardResponse
            {
                OrderCount = orderCount,
                CustomerCount = customerCount
            };
        }

        public class DashboardResponse
        {
            public int OrderCount { get; set; }
            public int CustomerCount { get; set; }
        }
    }
}
