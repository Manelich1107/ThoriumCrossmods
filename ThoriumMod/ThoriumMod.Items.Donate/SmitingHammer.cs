using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class SmitingHammer : ThoriumItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 52;
		((ModItem)this).Item.mana = 12;
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 16;
		((ModItem)this).Item.useAnimation = 16;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 60, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SmiteHammerPro>();
		((ModItem)this).Item.shootSpeed = 12f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-6f, -4f);
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
	{
		if (Main.HoverItem != ((ModItem)this).Item && player.altFunctionUse == 2)
		{
			mult = 2f;
		}
	}

	public override void HoldItem(Player player)
	{
		player.GetThoriumPlayer().itemSmitingHammer = true;
	}

	public override bool CanUseItem(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			return player.GetThoriumPlayer().holyCharge > 0;
		}
		return player.ownedProjectileCounts[((ModItem)this).Item.shoot] < 1;
	}

	public override void UseAnimation(Player player)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.reuseDelay = 16;
			((ModItem)this).Item.useStyle = 5;
			((ModItem)this).Item.noUseGraphic = false;
			((ModItem)this).Item.UseSound = SoundID.Item45;
		}
		else
		{
			((ModItem)this).Item.reuseDelay = 0;
			((ModItem)this).Item.useStyle = 1;
			((ModItem)this).Item.noUseGraphic = true;
			((ModItem)this).Item.UseSound = SoundID.Item19;
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse != 2)
		{
			return true;
		}
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC npc = Main.npc[u];
			if (((Entity)npc).active && !npc.friendly && !npc.CountsAsACritter && npc.HasBuff(ModContent.BuffType<SmitingHammerDebuff>()) && ((Entity)npc).DistanceSQ(((Entity)player).Center) < 250000f)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<RadiantDamagePro>(), (int)((float)damage * (0.1f * (float)thoriumPlayer.holyCharge)), 0f, Main.myPlayer, 0f, 0f, 0f);
				Rectangle dustRect = Utils.CenteredRectangle(((Entity)npc).Center, new Vector2(20f));
				for (int k = 0; k < 10; k++)
				{
					Dust.NewDustDirect(Utils.TopLeft(dustRect), dustRect.Width, dustRect.Height, 87, (float)Main.rand.Next(-4, 5), (float)Main.rand.Next(-4, 5), 0, default(Color), 1.35f).noGravity = true;
				}
			}
		}
		for (int m = 0; m < 255; m++)
		{
			Player target = Main.player[m];
			if (((Entity)target).active && !target.dead && target != player && target.statLife < target.statLifeMax2 && ((Entity)target).DistanceSQ(((Entity)player).Center) < 62500f)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<HealNoEffects>(), 0, 0f, ((Entity)player).whoAmI, (float)thoriumPlayer.holyCharge, (float)((Entity)target).whoAmI, 0f);
				for (int i = 0; i < 15; i++)
				{
					int num6 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 87, 0f, 0f, 0, default(Color), 1f);
					Main.dust[num6].noGravity = true;
					Dust obj = Main.dust[num6];
					obj.velocity *= 0.75f;
					int num7 = Main.rand.Next(-50, 51);
					int num8 = Main.rand.Next(-50, 51);
					Main.dust[num6].position.X += num7;
					Main.dust[num6].position.Y += num8;
					Main.dust[num6].velocity.X = (0f - (float)num7) * 0.075f;
					Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.075f;
				}
			}
		}
		float num102 = 50f;
		for (int j = 0; (float)j < num102; j++)
		{
			Vector2 vector12 = Vector2.UnitX * 0f;
			vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)j * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(10f, 10f);
			vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
			int num104 = Dust.NewDust(((Entity)player).Center, 0, 0, 87, 0f, 0f, 0, default(Color), 1.25f);
			Main.dust[num104].noGravity = true;
			Main.dust[num104].position = ((Entity)player).Center + vector12;
			Main.dust[num104].velocity = ((Entity)player).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 6f;
		}
		thoriumPlayer.holyCharge = 0;
		return false;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		base.ModifyTooltips(list);
		Player player = Main.LocalPlayer;
		int index3 = -1;
		for (int m = 0; m < list.Count; m++)
		{
			if (list[m].Name.Equals("Tooltip0"))
			{
				index3 = m;
				break;
			}
		}
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.holyCharge == 0)
		{
			list.Insert(index3 + 2, new TooltipLine(((ModType)this).Mod, "HealerAmount", "Right click to heal all nearby allies equal to the weapon's holy charges at twice the mana cost"));
		}
		else if (thoriumPlayer.holyCharge > 0 && thoriumPlayer.holyCharge < 20)
		{
			int index4 = index3 + 2;
			Mod mod = ((ModType)this).Mod;
			int holyCharge = thoriumPlayer.holyCharge;
			list.Insert(index4, new TooltipLine(mod, "HealerAmount", "Right click to heal all nearby allies by " + holyCharge + " life at twice the mana cost"));
		}
		else
		{
			list.Insert(index3 + 2, new TooltipLine(((ModType)this).Mod, "HealerAmount", "Right click to heal all nearby allies by 20 life (Max) at twice the mana cost"));
		}
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleSmitingHammer, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(1225, 12);
		donatorRecipe.AddIngredient(ModContent.ItemType<SoulofPlight>(), 10);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
