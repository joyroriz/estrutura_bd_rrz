using System.IO;

namespace FirebirdSql.Data.Common;

internal sealed class Descriptor
{
	private short _version;

	private short _count;

	private short _actualCount;

	private DbField[] _fields;

	public short Version
	{
		get
		{
			return _version;
		}
		set
		{
			_version = value;
		}
	}

	public short Count => _count;

	public short ActualCount
	{
		get
		{
			return _actualCount;
		}
		set
		{
			_actualCount = value;
		}
	}

	public DbField this[int index] => _fields[index];

	public Descriptor(short n)
	{
		_version = 1;
		_count = n;
		_actualCount = n;
		_fields = new DbField[n];
		for (int i = 0; i < n; i++)
		{
			_fields[i] = new DbField();
		}
	}

	public void ResetValues()
	{
		for (int i = 0; i < _fields.Length; i++)
		{
			_fields[i].Value = null;
		}
	}

	public byte[] ToBlrArray()
	{
		using MemoryStream blr = new MemoryStream();
		int par_count = Count * 2;
		blr.WriteByte(5);
		blr.WriteByte(2);
		blr.WriteByte(4);
		blr.WriteByte(0);
		blr.WriteByte((byte)((uint)par_count & 0xFFu));
		blr.WriteByte((byte)(par_count >> 8));
		for (int i = 0; i < _fields.Length; i++)
		{
			int dtype = _fields[i].SqlType;
			int len = _fields[i].Length;
			switch (dtype)
			{
			case 448:
				blr.WriteByte(37);
				blr.WriteByte((byte)((uint)len & 0xFFu));
				blr.WriteByte((byte)(len >> 8));
				break;
			case 452:
				blr.WriteByte(14);
				blr.WriteByte((byte)((uint)len & 0xFFu));
				blr.WriteByte((byte)(len >> 8));
				break;
			case 480:
				blr.WriteByte(27);
				break;
			case 482:
				blr.WriteByte(10);
				break;
			case 530:
				blr.WriteByte(11);
				break;
			case 570:
				blr.WriteByte(12);
				break;
			case 560:
				blr.WriteByte(13);
				break;
			case 510:
				blr.WriteByte(35);
				break;
			case 520:
				blr.WriteByte(9);
				blr.WriteByte(0);
				break;
			case 540:
				blr.WriteByte(9);
				blr.WriteByte(0);
				break;
			case 496:
				blr.WriteByte(8);
				blr.WriteByte((byte)_fields[i].NumericScale);
				break;
			case 500:
				blr.WriteByte(7);
				blr.WriteByte((byte)_fields[i].NumericScale);
				break;
			case 580:
				blr.WriteByte(16);
				blr.WriteByte((byte)_fields[i].NumericScale);
				break;
			case 550:
				blr.WriteByte(9);
				blr.WriteByte((byte)_fields[i].NumericScale);
				break;
			case 32764:
				blr.WriteByte(23);
				break;
			case 32766:
				blr.WriteByte(14);
				blr.WriteByte((byte)((uint)len & 0xFFu));
				blr.WriteByte((byte)(len >> 8));
				break;
			}
			blr.WriteByte(7);
			blr.WriteByte(0);
		}
		blr.WriteByte(byte.MaxValue);
		blr.WriteByte(76);
		return blr.ToArray();
	}
}
