using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class EssenceofFlame : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 230;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 7f;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(10);
		((ModItem)this).Item.UseSound = SoundID.Item74;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<EssenceofFlamePro>();
		((ModItem)this).Item.shootSpeed = 12f;
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(323, 300, false);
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
		int dust = Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, 174, 0f, 0f, 0, default(Color), 1f);
		Main.dust[dust].noGravity = true;
	}

	public override void PostUpdate()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (!((Entity)((ModItem)this).Item).wet)
		{
			Lighting.AddLight(((Entity)((ModItem)this).Item).Center, new Vector3(130f, 110f, 100f) / 255f);
		}
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleEssenceofFlame, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(3458, 18);
		donatorRecipe.AddTile(412);
		donatorRecipe.Register();
	}
}
