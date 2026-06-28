using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumRework.Projectiles;

namespace ThoriumRework.Items;

public class RedCresent : ThoriumItem
{
	internal int bloodSiphon = -1;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Item.staff[((ModItem)this).Type] = true;
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		base.isHealer = true;
		base.healAmount = 10;
		base.healDisplay = false;
		((Entity)((ModItem)this).Item).width = 72;
		((Entity)((ModItem)this).Item).height = 72;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.useTime = 10;
		((ModItem)this).Item.useAnimation = 10;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 25;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 50, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.mana = 5;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BiteyBaby>();
		((ModItem)this).Item.shootSpeed = 8f;
		((ModItem)this).Item.UseSound = SoundID.Item42;
		if (!ModLoader.HasMod("FargowiltasSouls") || !ModContent.GetInstance<CompatConfig>().eternityModeOnly)
		{
			if (ModContent.GetInstance<CompatConfig>().masterDropsAreNonExclusive)
			{
				((ModItem)this).Item.expert = true;
			}
			else
			{
				((ModItem)this).Item.master = true;
			}
		}
	}

	public override void PostReforge()
	{
		if (Main.getGoodWorld)
		{
			base.radiantLifeCost += 2;
		}
	}

	public override void UpdateInventory(Player player)
	{
		if (bloodSiphon == -1)
		{
			((ModItem)this).PostReforge();
		}
		bloodSiphon = (int)MathHelper.Clamp((float)bloodSiphon, 0f, 100f);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			position += Vector2.Normalize(velocity) * 79.196f;
			int a = -1;
			if (player.altFunctionUse == 2)
			{
				int who = -1;
				Dictionary<int, float> closest = new Dictionary<int, float>();
				for (int i = 0; i < 255; i++)
				{
					if (((Entity)Main.player[i]).active && !Main.player[i].dead && Main.player[i].statLife < Main.player[i].statLifeMax2 && Main.player[i].team == player.team && i != ((Entity)player).whoAmI)
					{
						closest.TryAdd(i, ((Entity)Main.player[i]).Distance(Main.MouseWorld));
					}
				}
				if (closest.Count > 0 && closest != null)
				{
					who = closest.MinBy((KeyValuePair<int, float> kvp) => kvp.Value).Key + 1;
					closest.Clear();
				}
				if (who > 0)
				{
					a = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, MathHelper.Min(10f, (float)bloodSiphon), (float)who, 0f);
					bloodSiphon -= (int)MathHelper.Min(10f, (float)bloodSiphon);
				}
			}
			else
			{
				a = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			if (a >= 0)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, a, 0f, 0f, 0f, 0, 0, 0);
			}
			for (int j = 0; j < 4; j++)
			{
				ParticleOrchestrator.RequestParticleSpawn(false, (ParticleOrchestraType)17, new ParticleOrchestraSettings
				{
					PositionInWorld = position,
					MovementVector = Utils.RotatedBy(Vector2.Normalize(velocity), (double)((float)j * ((float)Math.PI / 2f) + ((player.altFunctionUse == 2) ? ((float)Math.PI / 4f) : 0f)), default(Vector2)),
					UniqueInfoPiece = (byte)(Main.rgbToHsl(Color.Red).X * 255f)
				}, (int?)null);
			}
		}
		return false;
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		((ThoriumItem)this).ModifyTooltips(tooltips);
		foreach (TooltipLine line in tooltips)
		{
			if (!line.Text.StartsWith("<legendaryModeOnly>"))
			{
				line.Text = line.Text.Replace("<healAmount>", (base.healAmount + Main.LocalPlayer.GetModPlayer<ThoriumPlayer>().healBonus).ToString()).Replace("<bloodSiphon>", (int)MathHelper.Clamp((float)bloodSiphon, 0f, 100f) + "/" + 100);
			}
			else if (Main.getGoodWorld)
			{
				line.Text = line.Text.Replace("<legendaryModeOnly>", "");
			}
			else
			{
				line.Hide();
			}
		}
	}

	public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
	{
		if (player.altFunctionUse == 2)
		{
			mult *= 0f;
		}
	}

	public override float UseTimeMultiplier(Player player)
	{
		if (player.altFunctionUse != 2)
		{
			return 1f;
		}
		return 2f;
	}

	public override float UseAnimationMultiplier(Player player)
	{
		if (player.altFunctionUse != 2)
		{
			return 1f;
		}
		return 2f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return bloodSiphon > 0;
	}

	public override bool MagicPrefix()
	{
		return true;
	}
}
