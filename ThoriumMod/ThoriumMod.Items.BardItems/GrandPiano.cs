using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Dusts;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "Piano" })]
public class GrandPiano : BigInstrumentItemBase
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.String;

	public override bool ForceDisableAutoReuse => true;

	public override void SafeSetStaticDefaults()
	{
		Empowerments.AddInfo<Defense>(1);
	}

	public override void SafeSetBardDefaults()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 13;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 10;
		((ModItem)this).Item.useAnimation = 10;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = ThoriumSounds.Piano_Sound;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GrandPianoPro>();
		((ModItem)this).Item.shootSpeed = 8f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-4f, 7f);
	}

	public override void Shoot_OnSuccess(Player player)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		int numDusts = 40;
		for (int i = 0; i < numDusts; i++)
		{
			Vector2 offset = Utils.RotatedBy(-Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f) / (float)numDusts), default(Vector2)), (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
			Dust obj = Dust.NewDustPerfect(((Entity)player).Center + offset * 15f, ModContent.DustType<BlackDust>(), (Vector2?)(offset * 6f), 0, default(Color), 1f);
			obj.scale = 1.25f;
			obj.noGravity = true;
		}
	}

	public override void SafeBardShoot(int success, int level, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		int index = -1;
		float maxDistSQ = 1000000f;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (npc.CanBeChasedBy((object)null, false))
			{
				float distSQ = ((Entity)player).DistanceSQ(((Entity)npc).Center);
				if (distSQ < maxDistSQ && Collision.CanHit(((Entity)player).Center, 1, 1, ((Entity)npc).Center, 1, 1))
				{
					maxDistSQ = distSQ;
					index = i;
				}
			}
		}
		if (index != -1)
		{
			Vector2 vector = ((Entity)Main.npc[index]).Center - ((Entity)player).Center;
			float speed = ((ModItem)this).Item.shootSpeed;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			Projectile.NewProjectile((IEntitySource)(object)source, position, vector, type, damage, knockback, ((Entity)player).whoAmI, (float)(level - 1), 0f, 0f);
		}
		else
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, (float)(level - 1), 0f, 0f);
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<SmoothCoal>(), 10);
		obj.AddRecipeGroup(ThoriumRecipes.AnySilverBarGroup, 8);
		obj.AddTile(16);
		obj.Register();
	}
}
