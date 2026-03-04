using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace FirebirdSql.Data.Entity;

internal class SqlWriter : StringWriter
{
	private int _indent = -1;

	private bool _atBeginningOfLine = true;

	internal int Indent
	{
		get
		{
			return _indent;
		}
		set
		{
			_indent = value;
		}
	}

	public SqlWriter(StringBuilder b)
		: base(b, CultureInfo.InvariantCulture)
	{
	}

	public override void Write(string value)
	{
		if (value == Environment.NewLine)
		{
			base.WriteLine();
			_atBeginningOfLine = true;
			return;
		}
		if (_atBeginningOfLine)
		{
			if (_indent > 0)
			{
				base.Write(new string('\t', _indent));
			}
			_atBeginningOfLine = false;
		}
		base.Write(value);
	}

	public override void WriteLine()
	{
		base.WriteLine();
		_atBeginningOfLine = true;
	}

	public override void WriteLine(string value)
	{
		Write(value);
		WriteLine();
	}
}
