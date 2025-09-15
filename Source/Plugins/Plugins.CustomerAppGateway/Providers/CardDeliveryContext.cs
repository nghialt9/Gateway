using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Providers;

namespace Plugins.CustomerAppGateway.Providers
{
    public class CardDeliveryContext : DataContext
    {
        public CardDeliveryContext() : base(ConnectionEnum.Application)
        {

        }
        public DbSet<CardDeliveryData> CardDeliveies { get; set; }
        public static List<CardDeliveryData> QueryCardDelivery(string phoneNumber)
        {
            using (CardDeliveryContext context = new CardDeliveryContext())
            {
                return context.CardDeliveies.Where(item => item.PhoneNumber == phoneNumber && item.Status != "CHUATAO" && item.Status != "HUYTIEPNHAN")
                                                .OrderByDescending(s => s.UpdatedAt).ToList();
            }
        }

        public static bool CardDeliveryUpdateRating(string orderCode, string ratingValue, string ratingNote)
        {
            using (CardDeliveryContext context = new CardDeliveryContext())
            {
                CardDeliveryData cardDeliveryData = context.CardDeliveies.FirstOrDefault(item => item.ExternalCode == orderCode);
                if (cardDeliveryData == null)
                {
                    return false;
                }
                else
                {
                    cardDeliveryData.RatingValue = ratingValue;
                    cardDeliveryData.RatingNote = ratingNote;
                    cardDeliveryData.UpdatedAt = System.DateTime.Now;
                }
                context.SaveChanges();
                return true;
            }
        }

        public static bool CardDeliveryUpdateStatus(string orderCode, string status)
        {
            using (CardDeliveryContext context = new CardDeliveryContext())
            {
                CardDeliveryData cardDeliveryData = context.CardDeliveies.FirstOrDefault(item => item.ExternalCode == orderCode);
                if (cardDeliveryData == null)
                {
                    return false;
                }
                else
                {
                    cardDeliveryData.Status = status;
                }
                context.SaveChanges();
                return true;
            }
        }

        public static CardDeliveryData GetCardDeliveryByOrderCode(string orderCode)
        {
            using (CardDeliveryContext context = new CardDeliveryContext())
            {
                return context.CardDeliveies.FirstOrDefault(item => item.ExternalCode == orderCode);
            }
        }
    }
}