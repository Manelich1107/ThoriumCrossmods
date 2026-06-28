using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Sounds;
using ThoriumRework.Projectiles;

namespace ThoriumRework.Items;

public class KingTrumpet : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)2;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetStaticDefaults()
	{
		base.Empowerments.AddInfo<Damage>((byte)3, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 50;
		((Entity)((ModItem)this).Item).height = 32;
		((ModItem)this).Item.useStyle = 5;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
		((ModItem)this).Item.useTime = 3;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.reuseDelay = 21;
		((ModItem)this).Item.damage = 65;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 8f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumRework.Projectiles.KingTrumpet>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.Bard_Horn;
		((BardItem)this).InspirationCost = 1;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			position += Vector2.Normalize(velocity) * (float)((Entity)((ModItem)this).Item).width;
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, (float)Main.rand.Next(3), 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void UseItemFrame(Player player)
	{
		((ModItem)this).HoldItemFrame(player);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation -= Utils.RotatedBy(new Vector2((float)(ModLoader.HasMod("Look") ? 3 : 5), (float)(ModLoader.HasMod("Look") ? 2 : 4)) * player.Directions, (double)player.itemRotation, default(Vector2));
	}
}
