using System;

namespace ThoriumMod.Empowerments;

public class EmpowermentTimer
{
	public readonly byte Type;

	public float percent;

	public short timer;

	public short delay;

	public byte level;

	public bool fade = true;

	public bool oldFade = true;

	public EmpowermentTimer(byte type)
	{
		Type = type;
	}

	public void Update()
	{
		timer--;
		if (timer <= 0)
		{
			byte num = (level = 0);
			short num2 = num;
			timer = num;
			percent = num2;
		}
		else if (!fade || (percent < 1f && timer >= 180))
		{
			percent = Math.Min(percent + 0.03f, 1f);
		}
		else if (percent > 0f && timer < 180)
		{
			percent = 1f / 180f * (float)timer;
		}
		if (delay > 0)
		{
			delay--;
		}
		oldFade = fade;
		fade = true;
	}
}
