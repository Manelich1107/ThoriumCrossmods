using Microsoft.Xna.Framework;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Sounds;

namespace SpookyBardHealer.Items;

public class ManlessHorseHead : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)2;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<ForbiddenCrucifix>();
		base.Empowerments.AddInfo<FlatDamage>((byte)2, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 54;
		((Entity)((ModItem)this).Item).height = 72;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.damage = 17;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 0.5f;
		((ModItem)this).Item.value = Item.buyPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 10f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SpookyBardHealer.Projectiles.ManlessHorseHead>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.Tuba_Sound;
		((BardItem)this).InspirationCost = 1;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			float speed = ((Vector2)(ref velocity)).Length();
			position = ((Entity)player).Top;
			position.Y -= 3f;
			velocity = Vector2.Normalize(Main.MouseWorld - position);
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position + velocity * 12f, velocity * speed, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void HoldStyle(Player player, Rectangle itemFrame)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation = ((((Entity)player).direction == -1) ? ((Entity)player).BottomRight : ((Entity)player).BottomLeft);
		player.itemLocation.X -= (float)((Entity)player).direction * 18f;
		player.itemLocation.Y -= 12f;
	}

	public override void UseStyle(Player player, Rectangle itemFrame)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).HoldStyle(player, itemFrame);
	}
}
