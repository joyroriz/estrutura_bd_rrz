using System;

namespace AXONlib;

public static class Constant
{
	public static readonly int DbFileldMaxLength = 255;

	public static readonly string OtimaAuthBasic = "";

	public static readonly string ZenviaAuthBasic = "evolucaosistemas:XmvFfKT1";

	public static readonly string SigsApiTablePrefix = "W_";

	public static readonly string WhatsAppSymbol = "$w";

	public static readonly string FbDataSource = "localhost";

	public static readonly string FbDataBase = AppDomain.CurrentDomain.BaseDirectory.ToString() + "AXON.FDB";

	public static readonly string FbUser = "SYSDBA";

	public static readonly string FbPass = "masterkey";

	public static readonly string intEndpoint = "https://manager.axonsoul.com/rest.php";

	public static readonly string intAuth = "Basic c487654508a85f9a0d2023f393e617a0ab0f881e8adee37c98f49ea258cc";

	public static readonly string notificEndpoint = "https://app.axonsoul.com/rest.php";

	public static readonly string notificAuth = "Basic e18cdd10eadadbfd8464a369fd4b3d2f8f71c7f277a752aaf130a4cd78ce";
}
