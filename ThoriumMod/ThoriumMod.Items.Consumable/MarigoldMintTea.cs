using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Consumable;

[LegacyName(new string[] { "SunnyLemonade" })]
public class MarigoldMintTea : CookFoodItem
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_TryRemovingBuff _003C0_003E__On_Main_TryRemovingBuff;
	}

	public override void Load()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		base.Load();
		object obj = _003C_003EO._003C0_003E__On_Main_TryRemovingBuff;
		if (obj == null)
		{
			hook_TryRemovingBuff val = On_Main_TryRemovingBuff;
			_003C_003EO._003C0_003E__On_Main_TryRemovingBuff = val;
			obj = (object)val;
		}
		On_Main.TryRemovingBuff += (hook_TryRemovingBuff)obj;
	}

	private static void On_Main_TryRemovingBuff(orig_TryRemovingBuff orig, int i, int b)
	{
		bool reset = false;
		try
		{
			if (Main.debuff[146] && Main.LocalPlayer.GetThoriumPlayer().marigoldMintTeaDuration > 0)
			{
				reset = true;
				Main.debuff[146] = false;
			}
			orig.Invoke(i, b);
		}
		finally
		{
			if (reset)
			{
				Main.debuff[146] = true;
			}
		}
	}

	public override void CookSetStaticDefaults()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		SetParticleColors((Color[])(object)new Color[3]
		{
			new Color(255, 235, 40),
			new Color(235, 168, 2),
			new Color(131, 55, 21)
		});
	}

	public override void CookSetDefaults()
	{
		foodHealLife = 75;
		EatStyle = FoodEatStyle.Drink;
		wellFedType = 26;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 4, 0);
		((ModItem)this).Item.rare = 3;
	}

	public override void EatFood(Player player, bool quickEat)
	{
		int duration = 3600;
		player.AddBuff(146, duration, true, false);
		player.GetThoriumPlayer().marigoldMintTeaDuration = duration;
	}
}
