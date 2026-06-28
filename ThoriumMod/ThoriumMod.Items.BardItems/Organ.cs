using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.BardItems;

public class Organ : BigInstrumentItemBase
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;

	public override void SafeSetStaticDefaults()
	{
		Empowerments.AddInfo<Damage>(1);
	}

	public override void SafeSetBardDefaults()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 34;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.UseSound = ThoriumSounds.Organ_Sound;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<OrganPro>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(0f, 1f);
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
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		int numDusts = 40;
		for (int i = 0; i < numDusts; i++)
		{
			Vector2 offset = Utils.RotatedBy(-Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f) / (float)numDusts), default(Vector2)), (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
			Dust obj = Dust.NewDustPerfect(((Entity)player).Center + offset * 15f, 54, (Vector2?)(offset * 6f), 0, default(Color), 1f);
			obj.scale = 1.35f;
			obj.noGravity = true;
		}
	}

	public override void SafeBardShoot(int success, int level, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		int offSet1 = ((((Entity)player).direction > 0) ? 22 : (-22));
		int offSet2 = ((((Entity)player).direction > 0) ? 12 : (-12));
		int offSet3 = ((((Entity)player).direction > 0) ? 32 : (-32));
		Projectile.NewProjectile((IEntitySource)(object)source, position.X + (float)offSet3, position.Y - 10f, 0f, -12f, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X + (float)offSet2, position.Y - 10f, 0f, -12f, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X + (float)offSet1, position.Y - 10f, 0f, -12f, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<DarkMatter>(), 10);
		obj.AddIngredient(ModContent.ItemType<aDarksteelAlloy>(), 12);
		obj.AddIngredient(1508, 8);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
