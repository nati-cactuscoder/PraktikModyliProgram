using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebModl.Models
{
    [Table("classroom")]
    public class Classroom
    {
        [Column("classroom_id")]
        public int ClassroomId { get; set; }
        [Column("building_id")]
        public int BuildingId { get; set; }
        [ForeignKey("BuildingId")]
        public Building Building { get; set; } = null!;
        [Column("room_number")]
        [Required]
        public string RoomNumber { get; set; } = null!;
    }
}
