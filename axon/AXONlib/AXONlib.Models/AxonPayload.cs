namespace AXONlib.Models;

public class AxonPayload<T>
{
	public string status { get; set; }

	public T data { get; set; }
}
