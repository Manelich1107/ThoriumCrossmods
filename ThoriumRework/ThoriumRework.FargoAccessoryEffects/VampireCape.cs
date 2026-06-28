using System;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumRework.Buffs;
using ThoriumRework.Items;
using ThoriumRework.Projectiles;

namespace ThoriumRework.FargoAccessoryEffects;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class VampireCape : AccessoryEffect
{
	private static int[] swarmCooldown = new int[255];

	public override bool ActiveSkill => true;

	public override Header ToggleHeader => null;

	public override int ToggleItemType => ModContent.ItemType<global::ThoriumRework.Items.VampireCape>();

	public override void ActiveSkillJustPressed(Player player, bool stunned)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (!stunned && !player.HasBuff(ModContent.BuffType<global::ThoriumRework.Buffs.VampireCape>()) && swarmCooldown[((Entity)player).whoAmI] == 0)
		{
			swarmCooldown[((Entity)player).whoAmI] = -1;
			player.AddBuff(ModContent.BuffType<global::ThoriumRework.Buffs.VampireCape>(), 180, true, false);
			if (((Entity)player).whoAmI == Main.myPlayer)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((AccessoryEffect)this).GetSource_EffectItem(player), ((Entity)player).Center, Utils.NextVector2Circular(Main.rand, 16f, 16f), ModContent.ProjectileType<global::ThoriumRework.Projectiles.VampireCape>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
			}
		}
	}

	public override void PostUpdateMiscEffects(Player player)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (!player.HasBuff(ModContent.BuffType<global::ThoriumRework.Buffs.VampireCape>()) && swarmCooldown[((Entity)player).whoAmI] == -1)
		{
			swarmCooldown[((Entity)player).whoAmI] = 540;
		}
		else if (swarmCooldown[((Entity)player).whoAmI] <= 0)
		{
			return;
		}
		swarmCooldown[((Entity)player).whoAmI]--;
		CooldownBarManager.Activate("SpecialDashCooldown", ModContent.Request<Texture2D>("ThoriumRework/Items/VampireCape", (AssetRequestMode)2).Value, Color.Red, (Func<float>)(() => 1f - (float)swarmCooldown[((Entity)player).whoAmI] / 540f), false, 0, (Func<bool>)(() => AccessoryEffectLoader.HasEffect(player, (AccessoryEffect)(object)this)), 1);
	}
}
