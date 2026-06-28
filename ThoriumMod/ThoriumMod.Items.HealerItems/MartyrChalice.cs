using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

public class MartyrChalice : ThoriumItem
{
	public static readonly int InvulSeconds = 3;

	public static LocalizedText HealAmountText { get; private set; }

	public static LocalizedText RespawnTimeText { get; private set; }

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { InvulSeconds });

	public static int HealAmount(Player player)
	{
		return 45 + player.GetThoriumPlayer().healBonus * 15;
	}

	public override void SetStaticDefaults()
	{
		HealAmountText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "HealAmount", (Func<string>)null);
		RespawnTimeText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "RespawnTime", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		healType = HealType.Ally;
		isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((ModItem)this).Item.mana = 50;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 80, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<MartyrEffect>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref ThoriumSounds.VoidExplosion, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (((Entity)target).active && !target.dead && target != player)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<MartyrChalicePro>(), 0, 0f, ((Entity)player).whoAmI, (float)HealAmount(player), (float)((Entity)target).whoAmI, 0f);
			}
		}
		int hitDirection = 0;
		GetRespawnTimeIncreaseCondition(player, out var anyBossAlive, out var closeToBoss);
		if (!closeToBoss && anyBossAlive)
		{
			hitDirection = -((Entity)player).direction;
		}
		OrbitingDustPro.Spawn(new AttachedEntityEntitySource_Parent((Entity)(object)player, (Entity)(object)player), type);
		player.KillMe(PlayerDeathReason.ByCustomReason(ThoriumLocalization.MartyrChaliceDeathText.ToNetworkText(new object[1] { player.name })), (double)player.statLife, hitDirection, false);
		return false;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		base.ModifyTooltips(list);
		Player player = Main.LocalPlayer;
		int index3 = 0;
		for (int m = 0; m < list.Count; m++)
		{
			if (list[m].Name.StartsWith("Tooltip"))
			{
				index3 = m;
				break;
			}
		}
		float alpha = (float)(int)Main.mouseTextColor / 255f;
		string color = Utils.Hex3(new Color(90, 255, 90) * alpha);
		list.Insert(index3, new TooltipLine(((ModType)this).Mod, "HealAmountText", HealAmountText.Format(new object[2]
		{
			color,
			HealAmount(player)
		})));
		list.Insert(index3 + 2, new TooltipLine(((ModType)this).Mod, "RespawnTimeText", ((object)RespawnTimeText).ToString()));
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(1225, 12);
		obj.AddIngredient(1508, 4);
		obj.AddIngredient(502, 15);
		obj.AddTile(134);
		obj.Register();
	}

	private static void GetRespawnTimeIncreaseCondition(Player player, out bool anyBossAlive, out bool closeToBoss)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		anyBossAlive = false;
		closeToBoss = false;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (((Entity)npc).active && (npc.boss || npc.type == 13 || npc.type == 14 || npc.type == 15))
			{
				anyBossAlive = true;
				if (Math.Abs(((Entity)player).Center.X - ((Entity)npc).Center.X) + Math.Abs(((Entity)player).Center.Y - ((Entity)npc).Center.Y) < 4000f)
				{
					closeToBoss = true;
					break;
				}
			}
		}
	}

	private static int GetRespawnTime_Vanilla(Player player, bool pvp)
	{
		int num = 600;
		bool flag = false;
		if (Main.netMode != 0 && !pvp)
		{
			GetRespawnTimeIncreaseCondition(player, out var _, out var closeToBoss);
			flag = flag || closeToBoss;
		}
		if (flag)
		{
			num += 600;
		}
		if (Main.expertMode)
		{
			num = (int)((float)num * 1.5f);
		}
		return num;
	}
}
