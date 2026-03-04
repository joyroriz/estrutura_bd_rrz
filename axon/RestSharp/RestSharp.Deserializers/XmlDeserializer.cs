using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Xml;
using System.Xml.Linq;
using RestSharp.Extensions;

namespace RestSharp.Deserializers;

public class XmlDeserializer : IDeserializer
{
	public string RootElement { get; set; }

	public string Namespace { get; set; }

	public string DateFormat { get; set; }

	public CultureInfo Culture { get; set; }

	public XmlDeserializer()
	{
		Culture = CultureInfo.InvariantCulture;
	}

	public virtual T Deserialize<T>(IRestResponse response)
	{
		if (string.IsNullOrEmpty(response.Content))
		{
			return default(T);
		}
		XDocument xDocument = XDocument.Parse(response.Content);
		XElement root = xDocument.Root;
		if (RootElement.HasValue() && xDocument.Root != null)
		{
			root = xDocument.Root.Element(RootElement.AsNamespaced(Namespace));
		}
		if (!Namespace.HasValue())
		{
			RemoveNamespace(xDocument);
		}
		T val = Activator.CreateInstance<T>();
		Type type = val.GetType();
		if (type.IsSubclassOfRawGeneric(typeof(List<>)))
		{
			return (T)HandleListDerivative(root, type.Name, type);
		}
		return (T)Map(val, root);
	}

	private static void RemoveNamespace(XDocument xdoc)
	{
		if (xdoc.Root == null)
		{
			return;
		}
		foreach (XElement item in xdoc.Root.DescendantsAndSelf())
		{
			if (item.Name.Namespace != XNamespace.None)
			{
				item.Name = XNamespace.None.GetName(item.Name.LocalName);
			}
			if (item.Attributes().Any((XAttribute a) => a.IsNamespaceDeclaration || a.Name.Namespace != XNamespace.None))
			{
				item.ReplaceAttributes(from a in item.Attributes()
					select (!a.IsNamespaceDeclaration) ? ((!(a.Name.Namespace != XNamespace.None)) ? a : new XAttribute(XNamespace.None.GetName(a.Name.LocalName), a.Value)) : null);
			}
		}
	}

	protected virtual object Map(object x, XElement root)
	{
		Type type = x.GetType();
		PropertyInfo[] properties = type.GetProperties();
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			Type type2 = propertyInfo.PropertyType;
			if ((!type2.IsPublic && !type2.IsNestedPublic) || !propertyInfo.CanWrite)
			{
				continue;
			}
			object[] customAttributes = propertyInfo.GetCustomAttributes(typeof(DeserializeAsAttribute), inherit: false);
			XName name;
			if (customAttributes.Length > 0)
			{
				DeserializeAsAttribute deserializeAsAttribute = (DeserializeAsAttribute)customAttributes[0];
				name = deserializeAsAttribute.Name.AsNamespaced(Namespace);
			}
			else
			{
				name = propertyInfo.Name.AsNamespaced(Namespace);
			}
			object valueFromXml = GetValueFromXml(root, name, propertyInfo);
			if (valueFromXml == null)
			{
				if (type2.IsGenericType)
				{
					Type type3 = type2.GetGenericArguments()[0];
					XElement elementByName = GetElementByName(root, type3.Name);
					IList list = (IList)Activator.CreateInstance(type2);
					if (elementByName != null && root != null)
					{
						IEnumerable<XElement> elements = root.Elements(elementByName.Name);
						PopulateListFromElements(type3, elements, list);
					}
					propertyInfo.SetValue(x, list, null);
				}
				continue;
			}
			if (type2.IsGenericType && type2.GetGenericTypeDefinition() == typeof(Nullable<>))
			{
				if (string.IsNullOrEmpty(valueFromXml.ToString()))
				{
					propertyInfo.SetValue(x, null, null);
					continue;
				}
				type2 = type2.GetGenericArguments()[0];
			}
			object result2;
			if (type2 == typeof(bool))
			{
				string s = valueFromXml.ToString().ToLower();
				propertyInfo.SetValue(x, XmlConvert.ToBoolean(s), null);
			}
			else if (type2.IsPrimitive)
			{
				propertyInfo.SetValue(x, valueFromXml.ChangeType(type2, Culture), null);
			}
			else if (type2.IsEnum)
			{
				object value = type2.FindEnumValue(valueFromXml.ToString(), Culture);
				propertyInfo.SetValue(x, value, null);
			}
			else if (type2 == typeof(Uri))
			{
				Uri value2 = new Uri(valueFromXml.ToString(), UriKind.RelativeOrAbsolute);
				propertyInfo.SetValue(x, value2, null);
			}
			else if (type2 == typeof(string))
			{
				propertyInfo.SetValue(x, valueFromXml, null);
			}
			else if (type2 == typeof(DateTime))
			{
				valueFromXml = (DateFormat.HasValue() ? DateTime.ParseExact(valueFromXml.ToString(), DateFormat, Culture) : DateTime.Parse(valueFromXml.ToString(), Culture));
				propertyInfo.SetValue(x, valueFromXml, null);
			}
			else if (type2 == typeof(DateTimeOffset))
			{
				string text = valueFromXml.ToString();
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				try
				{
					DateTimeOffset dateTimeOffset = XmlConvert.ToDateTimeOffset(text);
					propertyInfo.SetValue(x, dateTimeOffset, null);
				}
				catch (Exception)
				{
					if (TryGetFromString(text, out var result, type2))
					{
						propertyInfo.SetValue(x, result, null);
						continue;
					}
					DateTimeOffset dateTimeOffset = DateTimeOffset.Parse(text);
					propertyInfo.SetValue(x, dateTimeOffset, null);
				}
			}
			else if (type2 == typeof(decimal))
			{
				valueFromXml = decimal.Parse(valueFromXml.ToString(), Culture);
				propertyInfo.SetValue(x, valueFromXml, null);
			}
			else if (type2 == typeof(Guid))
			{
				string value3 = valueFromXml.ToString();
				valueFromXml = (string.IsNullOrEmpty(value3) ? Guid.Empty : new Guid(valueFromXml.ToString()));
				propertyInfo.SetValue(x, valueFromXml, null);
			}
			else if (type2 == typeof(TimeSpan))
			{
				TimeSpan timeSpan = XmlConvert.ToTimeSpan(valueFromXml.ToString());
				propertyInfo.SetValue(x, timeSpan, null);
			}
			else if (type2.IsGenericType)
			{
				Type t = type2.GetGenericArguments()[0];
				IList list2 = (IList)Activator.CreateInstance(type2);
				XElement elementByName2 = GetElementByName(root, propertyInfo.Name.AsNamespaced(Namespace));
				if (elementByName2.HasElements)
				{
					XElement xElement = elementByName2.Elements().FirstOrDefault();
					if (xElement != null)
					{
						IEnumerable<XElement> elements2 = elementByName2.Elements(xElement.Name);
						PopulateListFromElements(t, elements2, list2);
					}
				}
				propertyInfo.SetValue(x, list2, null);
			}
			else if (type2.IsSubclassOfRawGeneric(typeof(List<>)))
			{
				object value4 = HandleListDerivative(root, propertyInfo.Name, type2);
				propertyInfo.SetValue(x, value4, null);
			}
			else if (TryGetFromString(valueFromXml.ToString(), out result2, type2))
			{
				propertyInfo.SetValue(x, result2, null);
			}
			else if (root != null)
			{
				XElement elementByName3 = GetElementByName(root, name);
				if (elementByName3 != null)
				{
					object value5 = CreateAndMap(type2, elementByName3);
					propertyInfo.SetValue(x, value5, null);
				}
			}
		}
		return x;
	}

	private static bool TryGetFromString(string inputString, out object result, Type type)
	{
		TypeConverter converter = TypeDescriptor.GetConverter(type);
		if (converter.CanConvertFrom(typeof(string)))
		{
			result = converter.ConvertFromInvariantString(inputString);
			return true;
		}
		result = null;
		return false;
	}

	private void PopulateListFromElements(Type t, IEnumerable<XElement> elements, IList list)
	{
		foreach (object item in elements.Select((XElement element) => CreateAndMap(t, element)))
		{
			list.Add(item);
		}
	}

	private object HandleListDerivative(XElement root, string propName, Type type)
	{
		Type type2 = (type.IsGenericType ? type.GetGenericArguments()[0] : type.BaseType.GetGenericArguments()[0]);
		IList list = (IList)Activator.CreateInstance(type);
		IList<XElement> list2 = root.Descendants(type2.Name.AsNamespaced(Namespace)).ToList();
		string name = type2.Name;
		DeserializeAsAttribute attribute = type2.GetAttribute<DeserializeAsAttribute>();
		if (attribute != null)
		{
			name = attribute.Name;
		}
		if (!list2.Any())
		{
			XName name2 = name.ToLower().AsNamespaced(Namespace);
			list2 = root.Descendants(name2).ToList();
		}
		if (!list2.Any())
		{
			XName name3 = name.ToCamelCase(Culture).AsNamespaced(Namespace);
			list2 = root.Descendants(name3).ToList();
		}
		if (!list2.Any())
		{
			list2 = (from e in root.Descendants()
				where e.Name.LocalName.RemoveUnderscoresAndDashes() == name
				select e).ToList();
		}
		if (!list2.Any())
		{
			XName lowerName = name.ToLower().AsNamespaced(Namespace);
			list2 = (from e in root.Descendants()
				where e.Name.LocalName.RemoveUnderscoresAndDashes() == lowerName
				select e).ToList();
		}
		PopulateListFromElements(type2, list2, list);
		if (!type.IsGenericType)
		{
			Map(list, root.Element(propName.AsNamespaced(Namespace)) ?? root);
		}
		return list;
	}

	protected virtual object CreateAndMap(Type t, XElement element)
	{
		object obj;
		if (t == typeof(string))
		{
			obj = element.Value;
		}
		else if (t.IsPrimitive)
		{
			obj = element.Value.ChangeType(t, Culture);
		}
		else
		{
			obj = Activator.CreateInstance(t);
			Map(obj, element);
		}
		return obj;
	}

	protected virtual object GetValueFromXml(XElement root, XName name, PropertyInfo prop)
	{
		object result = null;
		if (root != null)
		{
			XElement elementByName = GetElementByName(root, name);
			if (elementByName == null)
			{
				XAttribute attributeByName = GetAttributeByName(root, name);
				if (attributeByName != null)
				{
					result = attributeByName.Value;
				}
			}
			else if (!elementByName.IsEmpty || elementByName.HasElements || elementByName.HasAttributes)
			{
				result = elementByName.Value;
			}
		}
		return result;
	}

	protected virtual XElement GetElementByName(XElement root, XName name)
	{
		XName name2 = name.LocalName.ToLower().AsNamespaced(name.NamespaceName);
		XName name3 = name.LocalName.ToCamelCase(Culture).AsNamespaced(name.NamespaceName);
		if (root.Element(name) != null)
		{
			return root.Element(name);
		}
		if (root.Element(name2) != null)
		{
			return root.Element(name2);
		}
		if (root.Element(name3) != null)
		{
			return root.Element(name3);
		}
		if (name == "Value".AsNamespaced(name.NamespaceName))
		{
			return root;
		}
		return (from d in root.Descendants()
			orderby d.Ancestors().Count()
			select d).FirstOrDefault((XElement d) => d.Name.LocalName.RemoveUnderscoresAndDashes() == name.LocalName) ?? (from d in root.Descendants()
			orderby d.Ancestors().Count()
			select d).FirstOrDefault((XElement d) => d.Name.LocalName.RemoveUnderscoresAndDashes() == name.LocalName.ToLower());
	}

	protected virtual XAttribute GetAttributeByName(XElement root, XName name)
	{
		List<XName> names = new List<XName>
		{
			name.LocalName,
			name.LocalName.ToLower().AsNamespaced(name.NamespaceName),
			name.LocalName.ToCamelCase(Culture).AsNamespaced(name.NamespaceName)
		};
		return (from d in root.DescendantsAndSelf()
			orderby d.Ancestors().Count()
			select d).Attributes().FirstOrDefault((XAttribute d) => names.Contains(d.Name.LocalName.RemoveUnderscoresAndDashes()));
	}
}
