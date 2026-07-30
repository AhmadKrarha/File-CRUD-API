using Serilog;
using NotificationService.Models;

namespace NotificationService.Handlers
{
    public class CrmEventHandler
    {
        public void Handle(CrmEventMessage message)
        {
            switch (message.Event)
            {
                case "CustomerCreated":
                    var name = message.Data?.ContainsKey("Name") == true ? message.Data["Name"] : "Unknown";
                    var email = message.Data?.ContainsKey("Email") == true ? message.Data["Email"] : "Unknown";
                    Log.Information(" NOTIFICATION: Welcome email queued for new customer '{Name}' ({Email}) [ID: {Id}]",
                        name, email, message.EntityId);
                    break;

                case "CustomerUpdated":
                    Log.Information(" NOTIFICATION: Profile update confirmation for customer [ID: {Id}]",
                        message.EntityId);
                    break;

                case "CustomerDeleted":
                    Log.Information(" NOTIFICATION: Account deactivation notice for customer [ID: {Id}]",
                        message.EntityId);
                    break;

                case "SubscriptionCreated":
                    var msisdn = message.Data?.ContainsKey("MSISDN") == true ? message.Data["MSISDN"] : "Unknown";
                    Log.Information(" NOTIFICATION: Line activation confirmation for MSISDN {MSISDN} [Subscription ID: {Id}]",
                        msisdn, message.EntityId);
                    break;

                case "SubscriptionTerminated":
                    Log.Information(" NOTIFICATION: Line termination notice for subscription [ID: {Id}]",
                        message.EntityId);
                    break;

                default:
                    Log.Warning(" Received unknown event type: {Event} for {EntityType} [ID: {Id}]",
                        message.Event, message.EntityType, message.EntityId);
                    break;
            }
        }
    }
}
