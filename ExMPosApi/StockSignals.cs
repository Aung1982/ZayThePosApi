#nullable enable
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace ExMPosApi
{
    // Use the same canonical tenant values for joining and notifying.
    internal sealed record StockScope(string Database, string RegKey)
    {
        internal string Group => JsonSerializer.Serialize(new[] { Database, RegKey });
    }

    public sealed class StockHub : Hub
    {
        public const string Path = "/hubs/stock";
        public const string Changed = "getStockChanges";

        public override async Task OnConnectedAsync()
        {
            var http = Context.GetHttpContext();
            if (http == null || http.Items[typeof(ApiSession)] is not ApiSession session)
            {
                Context.Abort();
                return;
            }

         

            var scope = new StockScope(session.DbName, session.RegKey);
            await Groups.AddToGroupAsync(Context.ConnectionId, scope.Group, Context.ConnectionAborted);

            await Groups.AddToGroupAsync(Context.ConnectionId, GlobalClass.GetSqliteGroup(session.DbName, session.RegKey));//New group for sqlite changes
            await base.OnConnectedAsync();
        }
    }

    public sealed class StockNotifier
    {
        private readonly IHubContext<StockHub> _hub;
        private readonly ILogger<StockNotifier> _log;

        public StockNotifier(IHubContext<StockHub> hub, ILogger<StockNotifier> log)
        {
            _hub = hub;
            _log = log;
        }

        // Call once after the voucher commits. Each client checks the sender's RegAcNo.
        public async Task PurchaseCommittedAsync(string db, string regKey, string senderRegAcNo)
        {
            try
            {
                var scope = new StockScope(db, regKey);
                using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(2));
                await _hub.Clients.Group(scope.Group).SendAsync(
                    StockHub.Changed, senderRegAcNo, deadline.Token);
            }
            catch (Exception ex)
            {
                // A notification failure must not turn a committed purchase into a failed save.
                _log.LogWarning(ex, "Stock notification failed after purchase commit in {Database}", db);
            }
        }
    }
}
