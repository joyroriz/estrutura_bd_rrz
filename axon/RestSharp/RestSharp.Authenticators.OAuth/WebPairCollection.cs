using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;

namespace RestSharp.Authenticators.OAuth;

internal class WebPairCollection : IList<WebPair>, ICollection<WebPair>, IEnumerable<WebPair>, IEnumerable
{
	private List<WebPair> parameters;

	public virtual WebPair this[string name] => this.SingleOrDefault((WebPair p) => p.Name.Equals(name));

	public virtual IEnumerable<string> Names => parameters.Select((WebPair p) => p.Name);

	public virtual IEnumerable<string> Values => parameters.Select((WebPair p) => p.Value);

	public virtual int Count => parameters.Count;

	public virtual bool IsReadOnly => false;

	public virtual WebPair this[int index]
	{
		get
		{
			return parameters[index];
		}
		set
		{
			parameters[index] = value;
		}
	}

	public WebPairCollection(IEnumerable<WebPair> parameters)
	{
		this.parameters = new List<WebPair>(parameters);
	}

	public WebPairCollection(NameValueCollection collection)
		: this()
	{
		AddCollection(collection);
	}

	public virtual void AddRange(NameValueCollection collection)
	{
		AddCollection(collection);
	}

	private void AddCollection(NameValueCollection collection)
	{
		parameters.AddRange(collection.AllKeys.Select((string key) => new WebPair(key, collection[key])));
	}

	public WebPairCollection(IDictionary<string, string> collection)
		: this()
	{
		AddCollection(collection);
	}

	public void AddCollection(IDictionary<string, string> collection)
	{
		parameters.AddRange(collection.Keys.Select((string key) => new WebPair(key, collection[key])));
	}

	public WebPairCollection()
	{
		parameters = new List<WebPair>(0);
	}

	public WebPairCollection(int capacity)
	{
		parameters = new List<WebPair>(capacity);
	}

	private void AddCollection(IEnumerable<WebPair> collection)
	{
		parameters.AddRange(collection.Select((WebPair parameter) => new WebPair(parameter.Name, parameter.Value)));
	}

	public virtual void AddRange(WebPairCollection collection)
	{
		AddCollection(collection);
	}

	public virtual void AddRange(IEnumerable<WebPair> collection)
	{
		AddCollection(collection);
	}

	public virtual void Sort(Comparison<WebPair> comparison)
	{
		List<WebPair> list = new List<WebPair>(parameters);
		list.Sort(comparison);
		parameters = list;
	}

	public virtual bool RemoveAll(IEnumerable<WebPair> parametersToRemove)
	{
		WebPair[] array = parametersToRemove.ToArray();
		if (array.Aggregate(seed: true, (bool current, WebPair parameter) => current & parameters.Remove(parameter)))
		{
			return array.Length > 0;
		}
		return false;
	}

	public virtual void Add(string name, string value)
	{
		WebPair item = new WebPair(name, value);
		parameters.Add(item);
	}

	public virtual IEnumerator<WebPair> GetEnumerator()
	{
		return parameters.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public virtual void Add(WebPair parameter)
	{
		parameters.Add(parameter);
	}

	public virtual void Clear()
	{
		parameters.Clear();
	}

	public virtual bool Contains(WebPair parameter)
	{
		return parameters.Contains(parameter);
	}

	public virtual void CopyTo(WebPair[] parametersArray, int arrayIndex)
	{
		parameters.CopyTo(parametersArray, arrayIndex);
	}

	public virtual bool Remove(WebPair parameter)
	{
		return parameters.Remove(parameter);
	}

	public virtual int IndexOf(WebPair parameter)
	{
		return parameters.IndexOf(parameter);
	}

	public virtual void Insert(int index, WebPair parameter)
	{
		parameters.Insert(index, parameter);
	}

	public virtual void RemoveAt(int index)
	{
		parameters.RemoveAt(index);
	}
}
