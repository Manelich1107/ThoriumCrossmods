using System;
using Terraria.ID;

namespace ThoriumMod.WorldGeneration.Graveyard;

[Obsolete("Legacy but can be repurposed for something else", false)]
public class EvilRating
{
	public enum EvilResult
	{
		None,
		Crimson,
		Corruption,
		Hallow
	}

	private int total;

	private int corruption;

	private int crimson;

	private int hallow;

	public void Accumulate(int tileType)
	{
		total++;
		if (Sets.Corrupt[tileType])
		{
			corruption++;
		}
		else if (Sets.Crimson[tileType])
		{
			crimson++;
		}
		else if (Sets.Hallow[tileType])
		{
			hallow++;
		}
	}

	public void Clear()
	{
		total = 0;
		corruption = 0;
		crimson = 0;
		hallow = 0;
	}

	public EvilResult Evaluate(float ratio)
	{
		float cutoff = (float)total * ratio;
		if (corruption > hallow && corruption > crimson && (float)corruption >= cutoff)
		{
			return EvilResult.Corruption;
		}
		if (crimson > hallow && crimson > corruption && (float)crimson >= cutoff)
		{
			return EvilResult.Crimson;
		}
		if (hallow > crimson && hallow > corruption && (float)hallow >= cutoff)
		{
			return EvilResult.Hallow;
		}
		return EvilResult.None;
	}
}
