using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.MagicItems;

[LegacyName(new string[] { "NuclearFury" })]
public class ChromaticFury : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 42;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 20;
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 42;
		((ModItem)this).Item.useAnimation = 42;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.buyPrice(0, 25, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.UseSound = SoundID.Item67;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ChromaticFuryPro>();
		((ModItem)this).Item.shootSpeed = 5f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		float numberProjectiles = 7f;
		float rotation = MathHelper.ToRadians(18f);
		position += Vector2.Normalize(velocity) * 45f;
		float specialFeature = ((!Utils.NextBool(Main.rand, 20)) ? (-1f) : (Utils.NextBool(Main.rand, 50) ? 4f : ((float)Main.rand.Next(4))));
		for (int i = 0; (float)i < numberProjectiles; i++)
		{
			Vector2 perturbedSpeed = Utils.RotatedBy(velocity, (double)MathHelper.Lerp((0f - rotation) * (float)((Entity)player).direction, rotation * (float)((Entity)player).direction, (float)i / (numberProjectiles - 1f)), default(Vector2)) * 1f;
			Projectile.NewProjectile((IEntitySource)(object)source, position, perturbedSpeed, type, damage, knockback, ((Entity)player).whoAmI, (float)i, specialFeature, 0f);
		}
		return false;
	}
}
