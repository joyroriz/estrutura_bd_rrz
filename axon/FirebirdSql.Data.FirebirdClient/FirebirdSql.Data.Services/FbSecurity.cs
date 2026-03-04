using System;
using System.Collections.Generic;
using System.Linq;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Services;

public sealed class FbSecurity : FbService
{
	public FbSecurity(string connectionString = null)
		: base(connectionString)
	{
	}

	public void AddUser(FbUserData user)
	{
		if (string.IsNullOrEmpty(user.UserName))
		{
			throw new InvalidOperationException("Invalid user name.");
		}
		StartSpb = new ServiceParameterBuffer();
		StartSpb.Append(4);
		StartSpb.Append(7, user.UserName);
		StartSpb.Append(8, user.UserPassword);
		string firstName = user.FirstName;
		if (firstName != null && firstName.Length != 0)
		{
			StartSpb.Append(10, user.FirstName);
		}
		string middleName = user.MiddleName;
		if (middleName != null && middleName.Length != 0)
		{
			StartSpb.Append(11, user.MiddleName);
		}
		string lastName = user.LastName;
		if (lastName != null && lastName.Length != 0)
		{
			StartSpb.Append(12, user.LastName);
		}
		if (user.UserID != 0)
		{
			StartSpb.Append(5, user.UserID);
		}
		if (user.GroupID != 0)
		{
			StartSpb.Append(6, user.GroupID);
		}
		string groupName = user.GroupName;
		if (groupName != null && groupName.Length != 0)
		{
			StartSpb.Append(9, user.GroupName);
		}
		string roleName = user.RoleName;
		if (roleName != null && roleName.Length != 0)
		{
			StartSpb.Append(60, user.RoleName);
		}
		Open();
		StartTask();
		Close();
	}

	public void DeleteUser(FbUserData user)
	{
		if (string.IsNullOrEmpty(user.UserName))
		{
			throw new InvalidOperationException("Invalid user name.");
		}
		StartSpb = new ServiceParameterBuffer();
		StartSpb.Append(5);
		StartSpb.Append(7, user.UserName);
		string roleName = user.RoleName;
		if (roleName != null && roleName.Length != 0)
		{
			StartSpb.Append(60, user.RoleName);
		}
		Open();
		StartTask();
		Close();
	}

	public void ModifyUser(FbUserData user)
	{
		if (string.IsNullOrEmpty(user.UserName))
		{
			throw new InvalidOperationException("Invalid user name.");
		}
		StartSpb = new ServiceParameterBuffer();
		StartSpb.Append(6);
		StartSpb.Append(7, user.UserName);
		string userPassword = user.UserPassword;
		if (userPassword != null && userPassword.Length != 0)
		{
			StartSpb.Append(8, user.UserPassword);
		}
		string firstName = user.FirstName;
		if (firstName != null && firstName.Length != 0)
		{
			StartSpb.Append(10, user.FirstName);
		}
		string middleName = user.MiddleName;
		if (middleName != null && middleName.Length != 0)
		{
			StartSpb.Append(11, user.MiddleName);
		}
		string lastName = user.LastName;
		if (lastName != null && lastName.Length != 0)
		{
			StartSpb.Append(12, user.LastName);
		}
		StartSpb.Append(5, user.UserID);
		StartSpb.Append(6, user.GroupID);
		string groupName = user.GroupName;
		if (groupName != null && groupName.Length != 0)
		{
			StartSpb.Append(9, user.GroupName);
		}
		string roleName = user.RoleName;
		if (roleName != null && roleName.Length != 0)
		{
			StartSpb.Append(60, user.RoleName);
		}
		Open();
		StartTask();
		Close();
	}

	public FbUserData DisplayUser(string userName)
	{
		StartSpb = new ServiceParameterBuffer();
		StartSpb.Append(7);
		StartSpb.Append(7, userName);
		Open();
		StartTask();
		IList<object> source = Query(new byte[1] { 68 });
		Close();
		return ((FbUserData[])source.FirstOrDefault())?.FirstOrDefault();
	}

	public FbUserData[] DisplayUsers()
	{
		StartSpb = new ServiceParameterBuffer();
		StartSpb.Append(7);
		Open();
		StartTask();
		IList<object> source = Query(new byte[1] { 68 });
		Close();
		return (FbUserData[])source.FirstOrDefault();
	}

	public string GetUsersDbPath()
	{
		IList<object> info = Query(new byte[1] { 58 });
		if (info.Count == 0)
		{
			return null;
		}
		return (string)info[0];
	}
}
