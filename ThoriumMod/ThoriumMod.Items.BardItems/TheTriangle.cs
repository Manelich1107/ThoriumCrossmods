using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "Triangle" })]
public class TheTriangle : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<MovementSpeed>(3);
		Empowerments.AddInfo<JumpHeight>(2);
		Empowerments.AddInfo<FlightTime>(3);
	}

	public override void SetBardDefaults()
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 94;
		base.InspirationCost = 2;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 40;
		((ModItem)this).Item.useAnimation = 40;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 0f;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.UseSound = SoundID.Item35;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TheTrianglePro>();
		((ModItem)this).Item.shootSpeed = 0.1f;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		position = Main.MouseWorld + new Vector2(0f, 14f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y + 92f, 0f, -0.52f, type, damage, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X - 78f, position.Y - 80f, 0.35f, 0.3f, type, damage, 0f, ((Entity)player).whoAmI, 1f, 0f, 0f);
		Projectile.NewProjectile((IEntitySource)(object)source, position.X + 78f, position.Y - 80f, -0.35f, 0.3f, type, damage, 0f, ((Entity)player).whoAmI, 2f, 0f, 0f);
		return false;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-6f, 0f);
	}
}
