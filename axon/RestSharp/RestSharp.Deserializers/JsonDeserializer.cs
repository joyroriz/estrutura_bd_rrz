using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Xml;
using RestSharp.Extensions;

namespace RestSharp.Deserializers;

public class JsonDeserializer : IDeserializer
{
	public string RootElement { get; set; }

	public string Namespace { get; set; }

	public string DateFormat { get; set; }

	public CultureInfo Culture { get; set; }

	public JsonDeserializer()
	{
		Culture = CultureInfo.InvariantCulture;
	}

	public T Deserialize<T>(IRestResponse response)
	{
		object value = FindRoot(response.Content);
		return (T)ConvertValue(typeof(T), value);
	}

	private object FindRoot(string content)
	{
		object obj = SimpleJson.DeserializeObject(content);
		if (RootElement.HasValue() && obj is IDictionary<string, object> dictionary && dictionary.TryGetValue(RootElement, out var value))
		{
			return value;
		}
		return obj;
	}

	private object Map(object target, IDictionary<string, object> data)
	{
		Type type = target.GetType();
		List<PropertyInfo> list = (from p in type.GetProperties()
			where p.CanWrite
			select p).ToList();
		foreach (PropertyInfo item in list)
		{
			Type propertyType = item.PropertyType;
			object[] customAttributes = item.GetCustomAttributes(typeof(DeserializeAsAttribute), inherit: false);
			string name;
			if (customAttributes.Length > 0)
			{
				DeserializeAsAttribute deserializeAsAttribute = (DeserializeAsAttribute)customAttributes[0];
				name = deserializeAsAttribute.Name;
			}
			else
			{
				name = item.Name;
			}
			string[] array = name.Split('.');
			IDictionary<string, object> dictionary = data;
			object obj = null;
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].GetNameVariants(Culture).FirstOrDefault(dictionary.ContainsKey);
				if (text == null)
				{
					break;
				}
				if (i == array.Length - 1)
				{
					obj = dictionary[text];
				}
				else
				{
					dictionary = (IDictionary<string, object>)dictionary[text];
				}
			}
			if (obj != null)
			{
				item.SetValue(target, ConvertValue(propertyType, obj), null);
			}
		}
		return target;
	}

	private IDictionary BuildDictionary(Type type, object parent)
	{
		IDictionary dictionary = (IDictionary)Activator.CreateInstance(type);
		Type type2 = type.GetGenericArguments()[0];
		Type type3 = type.GetGenericArguments()[1];
		foreach (KeyValuePair<string, object> item in (IDictionary<string, object>)parent)
		{
			object key = ((type2 != typeof(string)) ? Convert.ChangeType(item.Key, type2, CultureInfo.InvariantCulture) : item.Key);
			object value = ((!type3.IsGenericType || !(type3.GetGenericTypeDefinition() == typeof(List<>))) ? ConvertValue(type3, item.Value) : BuildList(type3, item.Value));
			dictionary.Add(key, value);
		}
		return dictionary;
	}

	private IList BuildList(Type type, object parent)
	{
		IList list = (IList)Activator.CreateInstance(type);
		Type type2 = type.GetInterfaces().First((Type x) => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IList<>));
		Type type3 = type2.GetGenericArguments()[0];
		if (parent is IList)
		{
			foreach (object item in (IList)parent)
			{
				if (type3.IsPrimitive)
				{
					object value = ConvertValue(type3, item);
					list.Add(value);
				}
				else if (type3 == typeof(string))
				{
					if (item == null)
					{
						list.Add(null);
					}
					else
					{
						list.Add(item.ToString());
					}
				}
				else if (item == null)
				{
					list.Add(null);
				}
				else
				{
					object value2 = ConvertValue(type3, item);
					list.Add(value2);
				}
			}
			return list;
		}
		list.Add(ConvertValue(type3, parent));
		return list;
	}

	private object ConvertValue(Type type, object value)
	{
		string text = Convert.ToString(value, Culture);
		if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			type = type.GetGenericArguments()[0];
		}
		if (type == typeof(object))
		{
			if (value == null)
			{
				return null;
			}
			type = value.GetType();
		}
		if (type.IsPrimitive)
		{
			return value.ChangeType(type, Culture);
		}
		if (type.IsEnum)
		{
			return type.FindEnumValue(text, Culture);
		}
		if (type == typeof(Uri))
		{
			return new Uri(text, UriKind.RelativeOrAbsolute);
		}
		if (type == typeof(string))
		{
			return text;
		}
		if (!(type == typeof(DateTime)) && !(type == typeof(DateTimeOffset)))
		{
			if (type == typeof(decimal))
			{
				if (value is double)
				{
					return (decimal)(double)value;
				}
				if (text.Contains("e"))
				{
					return decimal.Parse(text, NumberStyles.Float, Culture);
				}
				return decimal.Parse(text, Culture);
			}
			if (type == typeof(Guid))
			{
				return string.IsNullOrEmpty(text) ? Guid.Empty : new Guid(text);
			}
			if (type == typeof(TimeSpan))
			{
				if (TimeSpan.TryParse(text, out var result))
				{
					return result;
				}
				return XmlConvert.ToTimeSpan(text);
			}
			if (type.IsGenericType)
			{
				Type genericTypeDefinition = type.GetGenericTypeDefinition();
				if (genericTypeDefinition == typeof(List<>))
				{
					return BuildList(type, value);
				}
				if (genericTypeDefinition == typeof(Dictionary<, >))
				{
					return BuildDictionary(type, value);
				}
				return CreateAndMap(type, value);
			}
			if (type.IsSubclassOfRawGeneric(typeof(List<>)))
			{
				return BuildList(type, value);
			}
			if (type == typeof(JsonObject))
			{
				return BuildDictionary(typeof(Dictionary<string, object>), value);
			}
			return CreateAndMap(type, value);
		}
		DateTime dateTime = ((!DateFormat.HasValue()) ? text.ParseJsonDate(Culture) : DateTime.ParseExact(text, DateFormat, Culture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal));
		if (type == typeof(DateTime))
		{
			return dateTime;
		}
		if (type == typeof(DateTimeOffset))
		{
			return (DateTimeOffset)dateTime;
		}
		return null;
	}

	private object CreateAndMap(Type type, object element)
	{
		object obj = Activator.CreateInstance(type);
		Map(obj, (IDictionary<string, object>)element);
		return obj;
	}
}
