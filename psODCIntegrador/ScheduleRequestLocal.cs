using System;

namespace psODCIntegrador;

public class ScheduleRequestLocal
{
	public string AccountId { get; set; }

	public string PersonId { get; set; }

	public string ReferenceId { get; set; }

	public string Responsible { get; set; }

	public DateTime ScheduledDate { get; set; }

	public DateTime? ClinicDateModification { get; set; }
}
