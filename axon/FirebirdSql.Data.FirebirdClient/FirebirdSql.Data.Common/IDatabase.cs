using System;
using System.Collections;

namespace FirebirdSql.Data.Common;

internal interface IDatabase : IDisposable
{
	WarningMessageCallback WarningMessage { get; set; }

	int Handle { get; }

	int TransactionCount { get; set; }

	string ServerVersion { get; }

	Charset Charset { get; set; }

	short PacketSize { get; set; }

	short Dialect { get; set; }

	bool HasRemoteEventSupport { get; }

	void Attach(DatabaseParameterBuffer dpb, string dataSource, int port, string database);

	void AttachWithTrustedAuth(DatabaseParameterBuffer dpb, string dataSource, int port, string database);

	void Detach();

	void CreateDatabase(DatabaseParameterBuffer dpb, string dataSource, int port, string database);

	void DropDatabase();

	TransactionBase BeginTransaction(TransactionParameterBuffer tpb);

	StatementBase CreateStatement();

	StatementBase CreateStatement(TransactionBase transaction);

	ArrayList GetDatabaseInfo(byte[] items);

	ArrayList GetDatabaseInfo(byte[] items, int bufferLength);

	void CloseEventManager();

	RemoteEvent CreateEvent();

	void QueueEvents(RemoteEvent events);

	void CancelEvents(RemoteEvent events);

	void CancelOperation(int kind);
}
