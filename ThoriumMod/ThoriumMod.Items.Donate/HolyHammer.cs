using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.BossMini;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class HolyHammer : ThoriumItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 60;
		((ModItem)this).Item.mana = 40;
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 16;
		((ModItem)this).Item.useAnimation = 16;
		((ModItem)this).Item.reuseDelay = 0;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<HolyHammerPro>();
		((ModItem)this).Item.shootSpeed = 15f;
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
		if (Main.HoverItem != ((ModItem)this).Item && player.altFunctionUse != 2)
		{
			mult = 0f;
		}
	}

	public override void UseAnimation(Player player)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.reuseDelay = 30;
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
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			for (int m = 0; m < 255; m++)
			{
				Player target = Main.player[m];
				if (((Entity)target).active && !target.dead && target != player && target.statLife < target.statLifeMax2 && ((Entity)player).DistanceSQ(((Entity)target).Center) < 40000f)
				{
					Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<HolyHammerPro3>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				}
			}
			float num102 = 75f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(30f, 30f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)player).Center, 0, 0, 87, 0f, 0f, 0, default(Color), 1.25f);
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)player).Center + vector12;
				Main.dust[num104].velocity = ((Entity)player).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 10f;
			}
			return false;
		}
		return true;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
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
		int healBonus = player.GetThoriumPlayer().healBonus;
		switch (healBonus)
		{
		case 0:
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "HealerAmount", "Right click to heal all nearby allies equal to your bonus healing"));
			break;
		case 1:
		case 2:
		case 3:
		{
			int index4 = index3 + 1;
			Mod mod = ((ModType)this).Mod;
			int num = healBonus;
			list.Insert(index4, new TooltipLine(mod, "HealerAmount", "Right click to heal all nearby allies by " + num + " life"));
			break;
		}
		default:
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "HealerAmount", "Right click to heal all nearby allies by 4 life (Max)"));
			break;
		}
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleHolyHammer, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<HolyKnightsAlloy>(), 6);
		donatorRecipe.AddIngredient(ModContent.ItemType<TheGoodBook>(), 1);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
