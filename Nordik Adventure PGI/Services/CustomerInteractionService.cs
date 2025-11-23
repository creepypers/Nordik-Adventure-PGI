using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Data;

namespace Nordik_Adventure_PGI.Services
{
    public static class CustomerInteractionService
    {
        public static List<CustomerInteraction> GetAllInteractions()
        {
            using var context = new NordikContext();
            return context.CustomerInteractions.ToList();
        }

        public static List<CustomerInteraction> GetInteractionsByCustomer(int customerId)
        {
            using var context = new NordikContext();
            return context.CustomerInteractions.Where(i => i.CustomerId == customerId).ToList();
        }

        public static void AddInteraction(CustomerInteraction interaction)
        {
            using var context = new NordikContext();
            interaction.InteractionId = 0;
            context.CustomerInteractions.Add(interaction);
            context.SaveChanges();
        }

        public static void DeleteInteraction(int interactionId)
        {
            using var context = new NordikContext();
            var interaction = context.CustomerInteractions.Find(interactionId);
            if (interaction != null)
            {
                context.CustomerInteractions.Remove(interaction);
                context.SaveChanges();
            }
        }
    }
}
