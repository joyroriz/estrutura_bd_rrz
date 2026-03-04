using System;
using System.Collections.Generic;
using AXONlib.Models;

namespace AXONlib.Services;

public class CommonService
{
	public SystemUnit GetCompanyData(List<AxonIntegration> axonIntegrationModelList)
	{
		AxonIntegration axonIntegrationModel = axonIntegrationModelList[0];
		return new SystemUnit
		{
			id = Convert.ToInt32(axonIntegrationModel.system_unit_id),
			name = "",
			fiscalCode = "",
			token = ""
		};
	}
}
