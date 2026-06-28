using System.Collections.Generic;

namespace ThoriumMod.Empowerments;

public class EmpowermentData
{
	public Dictionary<byte, EmpowermentTimer> Timers;

	public List<byte> ActiveEmpowerments;

	public float PercentSum { get; private set; }

	public EmpowermentData(List<Empowerment> empowerments)
	{
		Timers = new Dictionary<byte, EmpowermentTimer>();
		foreach (Empowerment empowerment in empowerments)
		{
			byte id = empowerment.EmpowermentType;
			Timers.Add(id, new EmpowermentTimer(id));
		}
		ActiveEmpowerments = new List<byte>();
	}

	public void Update()
	{
		PercentSum = 0f;
		foreach (KeyValuePair<byte, EmpowermentTimer> timer2 in Timers)
		{
			EmpowermentTimer timer = timer2.Value;
			timer.Update();
			int index = ActiveEmpowerments.IndexOf(timer.Type);
			if (timer.level == 0 && index != -1)
			{
				ActiveEmpowerments.RemoveAt(index);
			}
			else if (timer.level > 0)
			{
				PercentSum += timer.percent;
				if (index == -1)
				{
					ActiveEmpowerments.Add(timer.Type);
				}
			}
		}
	}
}
