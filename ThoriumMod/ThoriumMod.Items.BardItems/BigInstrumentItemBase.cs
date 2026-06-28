using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

public abstract class BigInstrumentItemBase : BardItem
{
	public static Dictionary<int, BardInstrumentType> BigInstruments { get; private set; }

	public static LocalizedText CommonTooltipText { get; private set; }

	public virtual int InspirationCostOnFail => 5;

	public virtual int SuccessDecreaseOnFail => 3;

	public virtual float DamageIncreasePerSuccess => 0.05f;

	public virtual float DamageDecreaseOnFail => 0.75f;

	public override bool EmpowerOnUse => false;

	public virtual bool ForceDisableAutoReuse => false;

	public override void Load()
	{
		if (BigInstruments == null)
		{
			BigInstruments = new Dictionary<int, BardInstrumentType>();
		}
		string category = "Common.Tooltips.";
		if (CommonTooltipText == null)
		{
			CommonTooltipText = ((ModType)this).Mod.GetLocalization(category + "BigInstrument", (Func<string>)null);
		}
	}

	public override void Unload()
	{
		BigInstruments = null;
	}

	public static void InitializePlayerStats(ThoriumPlayer thoriumPlayer)
	{
		thoriumPlayer.bardBigInstrumentSuccessCounters = new Dictionary<int, Ref<int>>();
		thoriumPlayer.bardBigInstrumentDecayTimers = new Dictionary<int, Ref<int>>();
		foreach (KeyValuePair<int, BardInstrumentType> pair in BigInstruments)
		{
			thoriumPlayer.bardBigInstrumentSuccessCounters[pair.Key] = new Ref<int>(0);
			thoriumPlayer.bardBigInstrumentDecayTimers[pair.Key] = new Ref<int>(0);
		}
	}

	public sealed override void SetStaticDefaults()
	{
		BigInstruments[((ModItem)this).Item.type] = InstrumentType;
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetBardDefaults()
	{
		base.InspirationCost = 0;
		SafeSetBardDefaults();
	}

	public virtual void SafeSetBardDefaults()
	{
	}

	public override bool? CanAutoReuseItem(Player player)
	{
		if (ForceDisableAutoReuse)
		{
			return false;
		}
		return ((ModItem)this).CanAutoReuseItem(player);
	}

	public override void ModifyInspirationCost(Player player, ref int cost)
	{
		ThoriumPlayer bard = player.GetThoriumPlayer();
		if ((bard.bardTimerRight && player.altFunctionUse == 2) || (bard.bardTimer && player.altFunctionUse != 2))
		{
			cost = 0;
		}
		else
		{
			cost = InspirationCostOnFail;
		}
	}

	public override void ModifyEmpowerment(ThoriumPlayer player, ThoriumPlayer target, byte type, ref byte level, ref short duration)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		level = BitsByte.op_Implicit(NetInfo);
	}

	public sealed override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer bard = player.GetThoriumPlayer();
		Ref<int> success = bard.bardBigInstrumentSuccessCounters[((ModItem)this).Item.type];
		damage = (int)((float)damage * (1f + (float)success.Value * DamageIncreasePerSuccess));
		int num;
		if (!bard.bardTimerRight || player.altFunctionUse != 2)
		{
			if (bard.bardTimer)
			{
				num = ((player.altFunctionUse != 2) ? 1 : 0);
				if (num != 0)
				{
					goto IL_0067;
				}
			}
			else
			{
				num = 0;
			}
			damage = (int)((float)damage * (1f - DamageDecreaseOnFail));
			if (!bard.accPitchHelper && ThoriumConfigClient.Instance.toggleBigInstrumentMissNoise)
			{
				SoundEngine.PlaySound(ref SoundID.Item16, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			}
			bard.bardBigInstrumentMissTimer = 10;
			goto IL_00b6;
		}
		num = 1;
		goto IL_0067;
		IL_00b6:
		int level = Utils.Clamp<int>(success.Value / 10 + 1, 1, 3);
		NetApplyEmpowerments(player, BitsByte.op_Implicit((byte)level));
		SafeBardShoot(success.Value, level, player, source, position, velocity, type, damage, knockback);
		if (num != 0)
		{
			success.Value++;
			bard.bardTimedHits++;
		}
		else
		{
			success.Value -= SuccessDecreaseOnFail;
		}
		return false;
		IL_0067:
		Shoot_OnSuccess(player);
		goto IL_00b6;
	}

	public virtual void Shoot_OnSuccess(Player player)
	{
	}

	public virtual void SafeBardShoot(int success, int level, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
	}
}
