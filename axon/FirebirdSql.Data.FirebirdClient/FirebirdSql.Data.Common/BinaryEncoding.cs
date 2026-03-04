using System;
using System.Text;

namespace FirebirdSql.Data.Common;

internal class BinaryEncoding : Encoding
{
	public static string BytesToString(byte[] byteArray)
	{
		char[] charArray = new char[byteArray.GetLength(0)];
		Array.Copy(byteArray, charArray, byteArray.Length);
		return new string(charArray);
	}

	private static void Validate(object data, int dataLength, int index, int count)
	{
		if (data == null)
		{
			throw new ArgumentNullException();
		}
		if (index < 0 || count < 0 || dataLength - index < count)
		{
			throw new ArgumentOutOfRangeException();
		}
	}

	public override int GetByteCount(char[] chars, int index, int count)
	{
		Validate(chars, chars.Length, index, count);
		return count;
	}

	public override int GetByteCount(string chars)
	{
		return chars.Length;
	}

	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int index)
	{
		Validate(chars, chars.Length, charIndex, charCount);
		if (index < 0 || index > bytes.Length)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (bytes.Length - index < charCount)
		{
			throw new ArgumentException();
		}
		int charEnd = charIndex + charCount;
		while (charIndex < charEnd)
		{
			bytes[index++] = (byte)chars[charIndex++];
		}
		return charCount;
	}

	public override int GetBytes(string chars, int charIndex, int charCount, byte[] bytes, int index)
	{
		Validate(chars, chars.Length, charIndex, charCount);
		if (index < 0 || index > bytes.Length)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (bytes.Length - index < charCount)
		{
			throw new ArgumentException();
		}
		int charEnd = charIndex + charCount;
		while (charIndex < charEnd)
		{
			bytes[index++] = (byte)chars[charIndex++];
		}
		return charCount;
	}

	public override int GetCharCount(byte[] bytes, int index, int count)
	{
		Validate(bytes, bytes.Length, index, count);
		return count;
	}

	public override int GetChars(byte[] bytes, int index, int count, char[] chars, int charIndex)
	{
		Validate(bytes, bytes.Length, index, count);
		if (charIndex < 0 || charIndex > chars.Length)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (chars.Length - charIndex < count)
		{
			throw new ArgumentException();
		}
		int byteEnd = index + count;
		while (index < byteEnd)
		{
			chars[charIndex++] = (char)bytes[index++];
		}
		return count;
	}

	public override string GetString(byte[] bytes)
	{
		return BytesToString(bytes);
	}

	public override string GetString(byte[] bytes, int index, int count)
	{
		Validate(bytes, bytes.Length, index, count);
		return BytesToString(bytes);
	}

	public override int GetMaxByteCount(int charCount)
	{
		return charCount;
	}

	public override int GetMaxCharCount(int count)
	{
		return count;
	}
}
