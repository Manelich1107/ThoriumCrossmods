using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Minions;

namespace ThoriumMod.Items.SummonItems;

public class StrongestLink : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 34;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((ModItem)this).Item.sentry = true;
		((ModItem)this).Item.mana = 15;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 8f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 75, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item78;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<StrongestLinkPro>();
	}

	public override bool CanUseItem(Player player)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		int x = (int)Main.MouseWorld.X / 16;
		int y = (int)Main.MouseWorld.Y / 16;
		Tile tile = ((Tilemap)(ref Main.tile))[x, y];
		if (((Tile)(ref tile)).HasTile)
		{
			return Main.tileSolid[((Tile)(ref tile)).TileType];
		}
		return false;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		int x = (int)Main.MouseWorld.X / 16;
		int y = (int)Main.MouseWorld.Y / 16;
		Tile val = ((Tilemap)(ref Main.tile))[x, y];
		if (((Tile)(ref val)).HasTile)
		{
			Vector2 pos = new Vector2((float)x, (float)y) * 16f + new Vector2(8f);
			Projectile obj = Projectile.NewProjectileDirect((IEntitySource)(object)source, pos, Vector2.Zero, type, damage, knockback, ((Entity)player).whoAmI, pos.X, pos.Y, 0f);
			obj.spriteDirection = ((Entity)player).direction;
			obj.originalDamage = ((ModItem)this).Item.damage;
			player.UpdateMaxTurrets();
		}
		return false;
	}
}
