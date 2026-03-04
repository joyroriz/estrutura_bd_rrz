using System;

namespace psODCIntegrador;

public class Schedule
{
	public string AccountId { get; set; }

	public string PersonId { get; set; }

	public string ReferenceId { get; set; }

	public DateTime ScheduledDate { get; set; }

	public string Responsible { get; set; }
}
