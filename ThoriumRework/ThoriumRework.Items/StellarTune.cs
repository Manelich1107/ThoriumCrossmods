using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumRework.Projectiles;

namespace ThoriumRework.Items;

public class StellarTune : BardItem
{
	public override string Texture => "Terraria/Images/Item_4715";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().vanillaBard;
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<Defense>((byte)3, 0);
		base.Empowerments.AddInfo<DamageReduction>((byte)3, 0);
	}

	public override void SetBardDefaults()
	{
		((ModItem)this).Item.CloneDefaults(4715);
		((ModItem)this).Item.mana = 0;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumRework.Projectiles.StellarTune>();
		((ModItem)this).Item.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("BardDamage");
		((BardItem)this).InspirationCost = 1;
		if (ModContent.GetInstance<ItemReworksConfig>().showItemReworks)
		{
			((ModItem)this).Item.StatsModifiedBy.Add(((ModType)this).Mod);
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)player).whoAmI)
		{
			return false;
		}
		if (player.itemAnimation == player.itemAnimationMax)
		{
			float dist = Vector2.Distance(Main.MouseWorld, ((Entity)player).Center);
			float div = (float)Main.screenHeight / Main.GameViewMatrix.Zoom.Y;
			dist /= div / 2f;
			if (dist > 1f)
			{
				dist = 1f;
			}
			player.PlayGuitarChord(dist);
			NetMessage.SendData(58, -1, -1, (NetworkText)null, ((Entity)player).whoAmI, dist, 0f, 0f, 0, 0, 0);
		}
		Vector2 shootTo = Main.MouseWorld;
		List<NPC> validTargets;
		bool sparkleGuitarTarget = GetSparkleGuitarTarget(player, out validTargets);
		if (sparkleGuitarTarget)
		{
			NPC npc = validTargets[Main.rand.Next(validTargets.Count)];
			shootTo = ((Entity)npc).Center + ((Entity)npc).velocity * 20f;
		}
		Vector2 shootDir = shootTo - ((Entity)player).Center;
		if (!sparkleGuitarTarget)
		{
			shootTo += Utils.NextVector2Circular(Main.rand, 24f, 24f);
			if (((Vector2)(ref shootDir)).Length() > 700f)
			{
				shootDir *= 700f / ((Vector2)(ref shootDir)).Length();
				shootTo = ((Entity)player).Center + shootDir;
			}
		}
		velocity = Utils.NextVector2CircularEdge(Main.rand, 1f, 1f);
		if (velocity.Y > 0f)
		{
			velocity *= -1f;
		}
		if (Math.Abs(velocity.Y) < 0.5f)
		{
			velocity.Y = (0f - Utils.NextFloat(Main.rand)) * 0.5f - 0.5f;
		}
		velocity *= ((Vector2)(ref shootDir)).Length() * 2f;
		int p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, shootTo.X, shootTo.Y, 0f);
		NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		return false;
	}

	private bool GetSparkleGuitarTarget(Player player, out List<NPC> validTargets)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		validTargets = new List<NPC>();
		Rectangle value = Utils.CenteredRectangle(((Entity)player).Center, new Vector2(1000f, 800f));
		for (int i = 0; i < 200; i++)
		{
			NPC npc = Main.npc[i];
			if (npc.CanBeChasedBy((object)this, false))
			{
				Rectangle hitbox = ((Entity)npc).Hitbox;
				if (((Rectangle)(ref hitbox)).Intersects(value))
				{
					validTargets.Add(npc);
				}
			}
		}
		return validTargets.Count > 0;
	}
}
