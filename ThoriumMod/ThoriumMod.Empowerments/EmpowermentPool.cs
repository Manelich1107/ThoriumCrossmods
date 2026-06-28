using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace ThoriumMod.Empowerments;

public class EmpowermentPool : ICollection<(byte type, byte level)>, IEnumerable<(byte type, byte level)>, IEnumerable
{
	private class EmpowermentComparer : IEqualityComparer<(byte type, byte level)>
	{
		public bool Equals((byte type, byte level) emp1, (byte type, byte level) emp2)
		{
			if (emp1.type == emp2.type)
			{
				return emp1.level >= emp2.level;
			}
			return false;
		}

		public int GetHashCode((byte type, byte level) emp)
		{
			return emp.type.GetHashCode();
		}
	}

	private HashSet<(byte type, byte level)> pool;

	public int Count => pool.Count;

	bool ICollection<(byte, byte)>.IsReadOnly => false;

	public EmpowermentPool()
	{
		pool = new HashSet<(byte, byte)>(new EmpowermentComparer());
	}

	public EmpowermentPool(EmpowermentPool other)
	{
		pool = new HashSet<(byte, byte)>(other.pool, new EmpowermentComparer());
	}

	public void Add(byte type, byte level = 1)
	{
		if (level > 0)
		{
			pool.Add((type, level));
		}
	}

	public void Add<T>(byte level = 1) where T : Empowerment
	{
		if (level > 0)
		{
			pool.Add((EmpowermentLoader.EmpowermentType<T>(), level));
		}
	}

	public void Add((byte type, byte level) emp)
	{
		if (emp.level > 0)
		{
			pool.Add(emp);
		}
	}

	public bool ContainsType(byte type)
	{
		return pool.Contains((type, 1));
	}

	public bool Remove(byte type)
	{
		return pool.Remove((type, 1));
	}

	public void Clear()
	{
		pool.Clear();
	}

	public List<(byte type, byte level)> ToList()
	{
		return pool.ToList();
	}

	public void UnionWith(IEnumerable<(byte type, byte level)> other)
	{
		pool.UnionWith(other);
	}

	bool ICollection<(byte, byte)>.Contains((byte type, byte level) item)
	{
		return pool.Contains(item);
	}

	void ICollection<(byte, byte)>.CopyTo((byte type, byte level)[] array, int arrayIndex)
	{
		pool.CopyTo(array, arrayIndex);
	}

	bool ICollection<(byte, byte)>.Remove((byte type, byte level) item)
	{
		return pool.Remove(item);
	}

	IEnumerator<(byte type, byte level)> IEnumerable<(byte, byte)>.GetEnumerator()
	{
		return pool.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return pool.GetEnumerator();
	}
}
