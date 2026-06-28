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
using ThoriumRework.Items;
using ThoriumRework.Projectiles;

namespace ThoriumRework.FargoAccessoryEffects;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class BeholderTentacles2 : AccessoryEffect
{
	private static int[] flashCooldown = new int[255];

	public override bool ActiveSkill => true;

	public override Header ToggleHeader => null;

	public override int ToggleItemType => ModContent.ItemType<global::ThoriumRework.Items.BeholderTentacles>();

	public override void ActiveSkillJustPressed(Player player, bool stunned)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (!stunned && flashCooldown[((Entity)player).whoAmI] == 0)
		{
			flashCooldown[((Entity)player).whoAmI] = -1;
			if (((Entity)player).whoAmI == Main.myPlayer)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((AccessoryEffect)this).GetSource_EffectItem(player), ((Entity)player).Top - Vector2.UnitY * 16f, -Vector2.UnitY, ModContent.ProjectileType<BeholdersDomain>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
			}
		}
	}

	public override void PostUpdateMiscEffects(Player player)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (flashCooldown[((Entity)player).whoAmI] == -1)
		{
			flashCooldown[((Entity)player).whoAmI] = 1800;
		}
		else if (flashCooldown[((Entity)player).whoAmI] <= 0)
		{
			return;
		}
		flashCooldown[((Entity)player).whoAmI]--;
		CooldownBarManager.Activate("BeholdersDomainCooldown", ModContent.Request<Texture2D>("ThoriumRework/Items/BeholderTentacles", (AssetRequestMode)2).Value, Color.Violet, (Func<float>)(() => 1f - (float)flashCooldown[((Entity)player).whoAmI] / 1800f), false, 0, (Func<bool>)(() => AccessoryEffectLoader.HasEffect(player, (AccessoryEffect)(object)this)), 1);
	}
}
