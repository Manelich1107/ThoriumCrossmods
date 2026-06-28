using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumRework.Buffs;

public class TerminalLucidity : ModBuff
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().rag;
	}

	public override void SetStaticDefaults()
	{
		Main.debuff[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		if (!NPC.AnyNPCs(ModLoader.GetMod("ThoriumMod").Find<ModNPC>("DreamEater").Type))
		{
			player.DelBuff(buffIndex);
			return;
		}
		if (!((EffectManager<Filter>)(object)Filters.Scene)["HeatDistortion"].IsActive() && Main.UseHeatDistortion)
		{
			((EffectManager<Filter>)(object)Filters.Scene).Activate("HeatDistortion", default(Vector2), Array.Empty<object>());
		}
		if (((EffectManager<Filter>)(object)Filters.Scene)["HeatDistortion"].IsActive())
		{
			((EffectManager<Filter>)(object)Filters.Scene)["HeatDistortion"].GetShader().UseIntensity(MathHelper.Lerp(8f, 4f, MathHelper.Min(15f, (float)player.buffTime[buffIndex]) / 15f));
			((EffectManager<Filter>)(object)Filters.Scene)["HeatDistortion"].IsHidden = false;
		}
		if (player.buffTime[buffIndex] == 0)
		{
			PlayerDeathReason damageSource = PlayerDeathReason.ByOther(13, -1);
			if (Utils.NextBool(Main.rand, 2))
			{
				damageSource = PlayerDeathReason.ByOther(player.Male ? 14 : 15, -1);
			}
			HurtInfo val = default(HurtInfo);
			((HurtInfo)(ref val))._002Ector();
			((HurtInfo)(ref val)).Damage = player.statLifeMax2;
			val.DamageSource = damageSource;
			val.HitDirection = ((Entity)player).direction;
			val.Dodgeable = false;
			player.Hurt(val, false);
			if (player.statLife <= 0)
			{
				player.KillMe(damageSource, 1.0, 0, false);
			}
			player.lifeRegenCount = 0;
			player.lifeRegenTime = 0f;
			int whoAmI = ((Entity)player).whoAmI;
			((HurtInfo)(ref val))._002Ector();
			((HurtInfo)(ref val)).Damage = player.statLifeMax2;
			val.DamageSource = damageSource;
			val.HitDirection = ((Entity)player).direction;
			val.Dodgeable = false;
			NetMessage.SendPlayerHurt(whoAmI, val, -1);
		}
	}
}
