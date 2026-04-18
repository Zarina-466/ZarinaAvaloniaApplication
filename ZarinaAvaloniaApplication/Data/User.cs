using System;
using System.Collections.Generic;

namespace ZarinaAvaloniaApplication.Data;

public partial class User
{
    public int UserId { get; set; }

    public int RoleId { get; set; }

    public int? QualificationId { get; set; }

    public string FullName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public decimal Balance { get; set; }

    public bool IsActive { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<Appointment> AppointmentClients { get; set; } = new List<Appointment>();

    public virtual ICollection<Appointment> AppointmentMasters { get; set; } = new List<Appointment>();

    public virtual ICollection<MasterService> MasterServices { get; set; } = new List<MasterService>();

    public virtual Qualification? Qualification { get; set; }

    public virtual ICollection<QualificationRequest> QualificationRequestMasters { get; set; } = new List<QualificationRequest>();

    public virtual ICollection<QualificationRequest> QualificationRequestModerators { get; set; } = new List<QualificationRequest>();

    public virtual ICollection<Review> ReviewAuthorUsers { get; set; } = new List<Review>();

    public virtual ICollection<Review> ReviewMasters { get; set; } = new List<Review>();

    public virtual Role Role { get; set; } = null!;
}
