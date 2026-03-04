namespace FirebirdSql.Data.Common;

internal interface IServiceManager
{
	int Handle { get; }

	void Attach(ServiceParameterBuffer spb, string dataSource, int port, string service);

	void Detach();

	void Start(ServiceParameterBuffer spb);

	void Query(ServiceParameterBuffer spb, int requestLength, byte[] requestBuffer, int bufferLength, byte[] buffer);
}
