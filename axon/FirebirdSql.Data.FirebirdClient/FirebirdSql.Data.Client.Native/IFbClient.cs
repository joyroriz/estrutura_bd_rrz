using System;
using System.Runtime.InteropServices;
using FirebirdSql.Data.Client.Native.Handle;

namespace FirebirdSql.Data.Client.Native;

public interface IFbClient
{
	IntPtr isc_array_get_slice([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref DatabaseHandle dbHandle, [MarshalAs(UnmanagedType.I4)] ref TransactionHandle trHandle, ref long arrayId, IntPtr desc, byte[] destArray, ref int sliceLength);

	IntPtr isc_array_put_slice([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref DatabaseHandle dbHandle, [MarshalAs(UnmanagedType.I4)] ref TransactionHandle trHandle, ref long arrayId, IntPtr desc, byte[] sourceArray, ref int sliceLength);

	IntPtr isc_create_blob2([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref DatabaseHandle dbHandle, [MarshalAs(UnmanagedType.I4)] ref TransactionHandle trHandle, [MarshalAs(UnmanagedType.I4)] ref BlobHandle blobHandle, ref long blobId, short bpbLength, byte[] bpbAddress);

	IntPtr isc_open_blob2([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref DatabaseHandle dbHandle, [MarshalAs(UnmanagedType.I4)] ref TransactionHandle trHandle, [MarshalAs(UnmanagedType.I4)] ref BlobHandle blobHandle, ref long blobId, short bpbLength, byte[] bpbAddress);

	IntPtr isc_get_segment([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref BlobHandle blobHandle, ref short actualSegLength, short segBufferLength, byte[] segBuffer);

	IntPtr isc_put_segment([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref BlobHandle blobHandle, short segBufferLength, byte[] segBuffer);

	IntPtr isc_cancel_blob([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref BlobHandle blobHandle);

	IntPtr isc_close_blob([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref BlobHandle blobHandle);

	IntPtr isc_attach_database([In][Out] IntPtr[] statusVector, short dbNameLength, byte[] dbName, [MarshalAs(UnmanagedType.I4)] ref DatabaseHandle dbHandle, short parmBufferLength, byte[] parmBuffer);

	IntPtr isc_detach_database([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref DatabaseHandle dbHandle);

	IntPtr isc_database_info([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref DatabaseHandle dbHandle, short itemListBufferLength, byte[] itemListBuffer, short resultBufferLength, byte[] resultBuffer);

	IntPtr isc_create_database([In][Out] IntPtr[] statusVector, short dbNameLength, byte[] dbName, [MarshalAs(UnmanagedType.I4)] ref DatabaseHandle dbHandle, short parmBufferLength, byte[] parmBuffer, short dbType);

	IntPtr isc_drop_database([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref DatabaseHandle dbHandle);

	IntPtr isc_start_multiple([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref TransactionHandle trHandle, short dbHandleCount, IntPtr tebVectorAddress);

	IntPtr isc_commit_transaction([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref TransactionHandle trHandle);

	IntPtr isc_commit_retaining([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref TransactionHandle trHandle);

	IntPtr isc_rollback_transaction([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref TransactionHandle trHandle);

	IntPtr isc_rollback_retaining([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref TransactionHandle trHandle);

	IntPtr fb_cancel_operation([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref DatabaseHandle dbHandle, int option);

	IntPtr isc_dsql_allocate_statement([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref DatabaseHandle dbHandle, [MarshalAs(UnmanagedType.I4)] ref StatementHandle stmtHandle);

	IntPtr isc_dsql_describe([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref StatementHandle stmtHandle, short daVersion, IntPtr xsqlda);

	IntPtr isc_dsql_describe_bind([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref StatementHandle stmtHandle, short daVersion, IntPtr xsqlda);

	IntPtr isc_dsql_prepare([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref TransactionHandle trHandle, [MarshalAs(UnmanagedType.I4)] ref StatementHandle stmtHandle, short length, byte[] statement, short dialect, IntPtr xsqlda);

	IntPtr isc_dsql_execute([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref TransactionHandle trHandle, [MarshalAs(UnmanagedType.I4)] ref StatementHandle stmtHandle, short daVersion, IntPtr xsqlda);

	IntPtr isc_dsql_execute2([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref TransactionHandle trHandle, [MarshalAs(UnmanagedType.I4)] ref StatementHandle stmtHandle, short da_version, IntPtr inXsqlda, IntPtr outXsqlda);

	IntPtr isc_dsql_fetch([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref StatementHandle stmtHandle, short daVersion, IntPtr xsqlda);

	IntPtr isc_dsql_free_statement([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref StatementHandle stmtHandle, short option);

	IntPtr isc_dsql_sql_info([In][Out] IntPtr[] statusVector, [MarshalAs(UnmanagedType.I4)] ref StatementHandle stmtHandle, short itemsLength, byte[] items, short bufferLength, byte[] buffer);

	IntPtr isc_vax_integer(byte[] buffer, short length);

	IntPtr isc_service_attach([In][Out] IntPtr[] statusVector, short serviceLength, string service, ref int svcHandle, short spbLength, byte[] spb);

	IntPtr isc_service_start([In][Out] IntPtr[] statusVector, ref int svcHandle, ref int reserved, short spbLength, byte[] spb);

	IntPtr isc_service_detach([In][Out] IntPtr[] statusVector, ref int svcHandle);

	IntPtr isc_service_query([In][Out] IntPtr[] statusVector, ref int svcHandle, ref int reserved, short sendSpbLength, byte[] sendSpb, short requestSpbLength, byte[] requestSpb, short bufferLength, byte[] buffer);
}
