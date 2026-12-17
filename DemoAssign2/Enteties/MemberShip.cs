using System.ComponentModel.DataAnnotations.Schema;

namespace DemoAssign2.Enteties
{
    public class MemberShip:BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; } = default;
        public int PlanId { get; set; }
        public Plans Plan { get; set; } = default;
        
        [NotMapped]
        public string status => StartDate > DateTime.Now ? "Upcoming"
                              : EndDate > DateTime.Now ? "Active" : "Expired";
    }
}
