namespace WebApplication55.model
{
    public class EventMeetingDetails
    {
        public int EventMeetingId { get; set; }
        public string CreatedByUserId { get; set; }
        public string CreatedByUserType { get; set; }
        public string SellerUserId { get; set; }
        public string BuyerUserID { get; set; }
        public string PartyName { get; set; }
        public string OrganizationRole { get; set; }
        public string OrganizationLogo { get; set; }
        public string OrganizationWebsite { get; set; }
        public string OrganizationSocialLink { get; set; }
        public string OrganizationTypeName01 { get; set; }
        public string OrganizationTypeName02 { get; set; }
        public string OrganizationTypeName03 { get; set; }
        public string OrganizationCategoryDescription { get; set; }
        public string OrganizationName { get; set; }
        public string BoothNumber { get; set; }
        public string OrganizationCity { get; set; }
        public string OrganizationCountry { get; set; }
        public int SupplierTypeId { get; set; }
        public string SupplierTypeName { get; set; }
        public string SupplierCategoryDescription { get; set; }
        public string PartyDesignation { get; set; }
        public string EventDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedByRole { get; set; }
        public string SlotKey { get; set; }
        public string Status { get; set; }
        public string ConfirmedOn { get; set; }
        public string RejectReason { get; set; }
        public string MeetingType { get; set; }
        public string InternalNotes { get; set; }
        public bool RequiredToCollectLead { get; set; }
        public bool HasVerifiedMeeting { get; set; }
       }
}
