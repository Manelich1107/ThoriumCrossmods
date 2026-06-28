using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Projectiles;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Illumite;

public class IllumiteBlade : ModItem
{
	public override void SetDefaults()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.damage = 58;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 7f;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 0, 0);
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<IllumiteOrb>();
		((ModItem)this).Item.shootSpeed = 1f;
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<IlluminatedNPC>(), 600, false);
	}

	public override void MeleeEffects(Player player, Rectangle hitbox)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		int dust = Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, 205, 0f, 0f, 0, default(Color), 0.6f);
		Main.dust[dust].noGravity = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<IllumiteIngot>(), 7);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
