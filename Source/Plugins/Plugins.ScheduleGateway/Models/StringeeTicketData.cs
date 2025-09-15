using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Plugins.ScheduleGateway.Models
{
    [Serializable]
    public class StringeeTicketData
    {
        [JsonProperty("r")]
        public int ResponseCode { get; set; }
        [JsonProperty("data")]
        public Data Data { get; set; }
    }
    
    public class Portrait
    {
        [JsonProperty("file_id")]
        public string FileID { get; set; }
        [JsonProperty("file_src_upload")]
        public string FileSrcUpload { get; set; }
    }

    public class AddressEntities
    {
        public string province { get; set; }
        public string district { get; set; }
        public string ward { get; set; }
        public string street { get; set; }
    }


    public class VideoCallLog
    {
        [JsonProperty("id")]
        public string ID { get; set; }
        [JsonProperty("room")]
        public string Room { get; set; }
        [JsonProperty("call_id")]
        public string CallID { get; set; }
        [JsonProperty("is_file")]
        public int IsFile { get; set; }
        [JsonProperty("account")]
        public int Account { get; set; }
        [JsonProperty("project")]
        public int Project { get; set; }
        [JsonProperty("user_publish")]
        public string UserPublish { get; set; }
        [JsonProperty("audio")]
        public int Audio { get; set; }
        [JsonProperty("video")]
        public int Video { get; set; }
        [JsonProperty("screen")]
        public int Screen { get; set; }
        [JsonProperty("start_time")]
        public object StartTime { get; set; }
        [JsonProperty("stop_time")]
        public object StopTime { get; set; }
        [JsonProperty("recording_path_2")]
        public object RecordingPath2 { get; set; }
        [JsonProperty("recording_path")]
        public string RecordingPath { get; set; }
        [JsonProperty("user_publish_name")]
        public string UserPublishName { get; set; }
    }

    public class CallLogData
    {
        [JsonProperty("answer_time")]
        public long AnswerTime { get; set; }
        [JsonProperty("hold_duration")]
        public int HoldDuration { get; set; }
        [JsonProperty("talk_duration")]
        public int TalkDuration { get; set; }
        [JsonProperty("enqueue_time")]
        public int EnqueueTime { get; set; }
        [JsonProperty("customer_number")]
        public string CustomerNumber { get; set; }
        [JsonProperty("queue_duration")]
        public int QueueDuration { get; set; }
        [JsonProperty("ivr_duration")]
        public int IVRDuration { get; set; }
        [JsonProperty("duration")]
        public int Duration { get; set; }
        [JsonProperty("project_id")]
        public int ProjectID { get; set; }
        [JsonProperty("id")]
        public string ID { get; set; }
        [JsonProperty("portal")]
        public string Portal { get; set; }
        [JsonProperty("is_synchronized")]
        public int IsSynchronized { get; set; }
        [JsonProperty("direction")]
        public int Direction { get; set; }
        [JsonProperty("stringee_number")]
        public string StringeeNumber { get; set; }
        [JsonProperty("object_type")]
        public string ObjectType { get; set; }
        [JsonProperty("end_time")]
        public long EndTime { get; set; }
        [JsonProperty("recorded")]
        public bool Recorded { get; set; }
        [JsonProperty("have_voice_mail")]
        public bool HaveVoiceMail { get; set; }
        [JsonProperty("start_time")]
        public long StartTime { get; set; }
        [JsonProperty("end_call_reason")]
        public string EndCallReason { get; set; }
        [JsonProperty("acw_duration")]
        public int AcwDuration { get; set; }
        [JsonProperty("route_to_agent")]
        public bool RouteToAgent { get; set; }
        [JsonProperty("account")]
        public string Account { get; set; }
        [JsonProperty("_version_")]
        public object Version { get; set; }
      /*  [JsonProperty("contact_id")]
        public string ContactID { get; set; }
        [JsonProperty("answer_duration")]
        public int? AnswerDuration { get; set; }
        [JsonProperty("ticket_serial")]
        public int? TicketSerial { get; set; }*/
    }

    public class Row
    {
        [JsonProperty("id")]
        public string ID { get; set; }
        [JsonProperty("portal")]
        public string Portal { get; set; }
        [JsonProperty("is_internal_note")]
        public int IsInternalNote { get; set; }
        [JsonProperty("ticket_id")]
        public string TicketID { get; set; }
        [JsonProperty("note")]
        public string Note { get; set; }
        [JsonProperty("file_id")]
        public string FileID { get; set; }
        [JsonProperty("creator")]
        public string Creator { get; set; }
        [JsonProperty("note_type")]
        public int NoteType { get; set; }
        [JsonProperty("call_log_id")]
        public string CallLogID { get; set; }
        [JsonProperty("created")]
        public long? Created { get; set; } = 0;
        [JsonProperty("updated")]
        public long? Updated { get; set; } = 0;
        [JsonProperty("task_type")]
        public int TaskType { get; set; }
        [JsonProperty("task_due_date")]
        public object TaskDueDate { get; set; }
        [JsonProperty("task_reminder_time")]
        public object TaskReminderTime { get; set; }
        [JsonProperty("email_parsered")]
        public int? EmailParsered { get; set; }
        [JsonProperty("file_path")]
        public object FilePath { get; set; }
        [JsonProperty("creator_name")]
        public string CreatorName { get; set; }
        [JsonProperty("creator_avatar")]
        public object CreatorAvatar { get; set; }
        [JsonProperty("file_name")]
        public object FileName { get; set; }
        [JsonProperty("video_call")]
        public bool VideoCall { get; set; }
        [JsonProperty("stringeecall2")]
        public bool StringeeCall2 { get; set; }
        [JsonProperty("video_call_log")]
        public List<VideoCallLog> VideoCallLog { get; set; }
        [JsonProperty("call_log_data")]
        public CallLogData CallLogData { get; set; }
    }

    public class Data
    {
        [JsonProperty("rows")]
        public List<Row> Rows { get; set; }
        [JsonProperty("totalPages")]
        public int TotalPages { get; set; }
        [JsonProperty("totalCount")]
        public string TotalCount { get; set; }
    }

    public class IdcardFront
    {
        [JsonProperty("file_id")]
        public string FileID { get; set; }
        [JsonProperty("file_src_upload")]
        public string FileSrcUpload { get; set; }
    }

    public class IdcardBack
    {
        [JsonProperty("file_id")]
        public string FileID { get; set; }
        [JsonProperty("file_src_upload")]
        public string FileSrcUpload { get; set; }
    }

    public class Images
    {
        [JsonProperty("portrait")]
        public Portrait Portrait { get; set; }
        [JsonProperty("idcard_front")]
        public IdcardFront IDCardFront { get; set; }
        [JsonProperty("idcard_back")]
        public IdcardBack IDCardBack { get; set; }
    }

    public class Note
    {
        [JsonProperty("endCallCause")]
        public string EndCallCause { get; set; }
        [JsonProperty("internalQueueCall")]
        public bool? InternalQueueCall { get; set; } = false;
        [JsonProperty("actorType")]
        public string ActorType { get; set; }
        [JsonProperty("original")]
        public bool? Original { get; set; } = false;
        [JsonProperty("peerToPeer")]
        public bool? PeerToPeer { get; set; } = false;
        [JsonProperty("timestamp_ms")]
        public long TimestampMS { get; set; }
        [JsonProperty("customData")]
        public string CustomData { get; set; }
        [JsonProperty("endedBy")]
        public string EndedBy { get; set; }
        [JsonProperty("type")]
        public string Type { get; set; }
        [JsonProperty("callType")]
        public string CallType { get; set; }
        [JsonProperty("call_id")]
        public string CallID { get; set; }
        [JsonProperty("actor")]
        public string Actor { get; set; }
        [JsonProperty("duration")]
        public int Duration { get; set; }
        [JsonProperty("callCreatedReason")]
        public string CallCreatedReason { get; set; }
        [JsonProperty("call_status")]
        public string CallStatus { get; set; }
        [JsonProperty("project_id")]
        public int ProjectID { get; set; }
        [JsonProperty("serial")]
        public int Serial { get; set; }
        [JsonProperty("answerDuration")]
        public int AnswerDuration { get; set; }
        [JsonProperty("request_from_user_id")]
        public string RequestFromUserID { get; set; }
        [JsonProperty("account_sid")]
        public string AccountSID { get; set; }
        [JsonProperty("from")]
        public From From { get; set; }
        [JsonProperty("images")]
        public Images Images { get; set; }
    }
    public class From
    {
        [JsonProperty("number")]
        public string Number { get; set; }
        [JsonProperty("alias")]
        public string Alias { get; set; }
        [JsonProperty("is_online")]
        public bool? IsOnline { get; set; } = false;
        [JsonProperty("type")]
        public string Type { get; set; }
        [JsonProperty("account_name")]
        public string AccountName { get; set; }
    }
}
