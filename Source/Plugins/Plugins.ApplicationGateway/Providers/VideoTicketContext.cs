using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;

using ConnectionEnum = Plugins.ApplicationGateway.Enum.ConnectionEnum;

namespace Plugins.ApplicationGateway.Providers
{
    public class VideoTicketContext : DataContext
    {
        private VideoTicketContext() : base(ConnectionEnum.Application)
        {
        }

        public DbSet<VideoTicketData> VideoTickets { get; set; }


        public static VideoTicketData GetTicket(string ticketUniqueID)
        {
            VideoTicketData ticketInfo;
            using (VideoTicketContext context = new VideoTicketContext())
            {
                ticketInfo = context.VideoTickets
                    .FirstOrDefault(item => item.TicketUniqueID == ticketUniqueID);
            }

            return ticketInfo;
        }

        public static VideoTicketData GetTicket(string phoneNumber, string code)
        {
            VideoTicketData ticketInfo;
            using (VideoTicketContext context = new VideoTicketContext())
            {
                ticketInfo = context.VideoTickets
                    .Where(item => item.PhoneNumber == phoneNumber && item.Code == code)
                    .OrderByDescending(item => item.DateTimeExpire)
                    .FirstOrDefault();
            }

            return ticketInfo;
        }

        public static VideoTicketData GetValidTicket(string ticketUniqueID)
        {
            VideoTicketData ticketInfo;
            long currentDateTime = FunctionBase.GetDateTimeModify();
            List<string> stages = new List<string>
            {
                VideoTicketStateEnum.New,
                VideoTicketStateEnum.Processing
            };

            using (VideoTicketContext context = new VideoTicketContext())
            {
                ticketInfo = context.VideoTickets
                    .FirstOrDefault(item =>
                        stages.Contains(item.TicketStatus) &&
                        item.DateTimeExpire >= currentDateTime &&
                        (item.TicketUniqueID == ticketUniqueID || item.ApplicationNumber == ticketUniqueID));
            }

            return ticketInfo;
        }

        public static bool IsAllowCreateTicket(string applicationNumber, long nextDateTimeCreate)
        {
            int result;
            using (VideoTicketContext context = new VideoTicketContext())
            {
                result = context.VideoTickets.Count(item =>
                    item.ApplicationNumber == applicationNumber &&
                    item.DateTimeCreate > nextDateTimeCreate);
            }

            return result == 0;
        }

        public static bool InsertTicket(VideoTicketData ticket)
        {
            long currentDateTime = FunctionBase.GetDateTimeModify();
            using (VideoTicketContext context = new VideoTicketContext())
            {
                ticket.DateTimeCreate = currentDateTime;
                ticket.DateTimeModify = currentDateTime;

                context.VideoTickets.Add(ticket);
                context.SaveChanges();
            }

            return true;
        }

        public static List<VideoTicketData> CloseTickets(string applicationNumber)
        {
            List<VideoTicketData> tickets;
            using (VideoTicketContext context = new VideoTicketContext())
            {
                tickets = context.VideoTickets
                    .Where(item =>
                        item.ApplicationNumber == applicationNumber &&
                        item.TicketStatus != VideoTicketStateEnum.Closed)
                    .ToList();

                if (tickets.Count == 0)
                {
                    return tickets;
                }

                long currentDateTime = FunctionBase.GetDateTimeModify();
                foreach (VideoTicketData source in tickets)
                {
                    source.TicketPreviousStatus = source.TicketStatus;
                    source.TicketStatus = VideoTicketStateEnum.Closed;
                    source.DateTimeModify = currentDateTime;
                }

                context.SaveChanges();
            }

            return tickets;
        }

        public static bool UpdateTicketStatus(VideoTicketData ticket)
        {
            using (VideoTicketContext context = new VideoTicketContext())
            {
                long currentDateTime = FunctionBase.GetDateTimeModify();
                VideoTicketData source = context.VideoTickets
                    .FirstOrDefault(item => item.TicketUniqueID == ticket.TicketUniqueID);

                if (source == null ||
                    source.TicketStatus == ticket.TicketStatus)
                {
                    return false;
                }

                source.TicketPreviousStatus = source.TicketStatus;
                source.TicketStatus = ticket.TicketStatus;
                source.DateTimeModify = currentDateTime;
                context.SaveChanges();
            }

            return true;
        }


        public static bool UpdateTicketValidateStatus(VideoTicketData ticket, bool isAllowUpdateStatus)
        {
            using (VideoTicketContext context = new VideoTicketContext())
            {
                long currentDateTime = FunctionBase.GetDateTimeModify();
                VideoTicketData source = context.VideoTickets.FirstOrDefault(item => item.TicketUniqueID == ticket.TicketUniqueID);

                if (source == null)
                {
                    return false;
                }

                if (isAllowUpdateStatus &&
                    source.TicketStatus != ticket.TicketStatus)
                {
                    source.TicketPreviousStatus = source.TicketStatus;
                    source.TicketStatus = ticket.TicketStatus;
                }

                source.DateTimeModify = currentDateTime;
                source.FailPhoneCount = ticket.FailPhoneCount;
                source.FailCodeCount = ticket.FailCodeCount;
                source.CountLinkClick = ticket.CountLinkClick;
                source.DateTimeLinkLastClick = ticket.DateTimeLinkLastClick;
                source.DateTimeLinkFirstClick = ticket.DateTimeLinkFirstClick;
                source.IsGoodFeedBack = ticket.IsGoodFeedBack;

                context.SaveChanges();
            }

            return true;
        }

        public static bool UpdateTicketCallStatus(VideoTicketUpdateRequestData ticket)
        {
            using (VideoTicketContext context = new VideoTicketContext())
            {
                VideoTicketData source = context.VideoTickets.FirstOrDefault(item => item.TicketUniqueID == ticket.TicketUniqueID);

                if (source == null)
                {
                    return false;
                }

                if (string.IsNullOrWhiteSpace(ticket.TicketStatus) == false &&
                    source.TicketStatus != ticket.TicketStatus)
                {
                    source.TicketPreviousStatus = source.TicketStatus;
                    source.TicketStatus = ticket.TicketStatus;
                }

                if (ticket.IsInCall)
                {
                    source.IsHasCall = true;
                }

                if (ticket.IsReconnectCall)
                {
                    int sourceLostConnectCount = source.LostConnectCount ?? 0;
                    source.LostConnectCount = sourceLostConnectCount + 1;
                }

                if (FunctionBase.IsNullOrWhiteSpace(
                    ticket.Latitude,
                    ticket.Longitude) == false)
                {
                    source.UserAddress = ticket.Address;
                    source.UserLatitude = ticket.Latitude;
                    source.UserLongitude = ticket.Longitude;
                }

                source.DateTimeModify = FunctionBase.GetDateTimeModify();
                context.SaveChanges();
            }

            return true;
        }

        public static bool UpdateTicketComplete(VideoTicketCompleteRequestData ticket)
        {
            using (VideoTicketContext context = new VideoTicketContext())
            {
                VideoTicketData source = context.VideoTickets.FirstOrDefault(item => item.TicketUniqueID == ticket.TicketUniqueID);

                if (source == null ||
                    ticket.Status != VideoTicketStateEnum.Success)
                {
                    return false;
                }

                source.IsGoodFeedBack = ticket.Feedback;
                source.DateTimeModify = FunctionBase.GetDateTimeModify();
                context.SaveChanges();
                return true;
            }
        }

        public static bool IsAllowCall(string userName, string agentID)
        {
            VideoTicketData result;
            long currentDateTime = FunctionBase.GetDateTimeModify();

            using (VideoTicketContext context = new VideoTicketContext())
            {
                result = context.VideoTickets
                    .FirstOrDefault(item =>
                        item.UserName == userName &&
                        item.AgentID == agentID &&
                        item.DateTimeExpire >= currentDateTime);
            }

            return result != null;
        }
    }
}