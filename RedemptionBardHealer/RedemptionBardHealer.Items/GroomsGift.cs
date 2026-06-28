using System;
using Microsoft.Xna.Framework;
using RedemptionBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace RedemptionBardHealer.Items;

public class GroomsGift : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementItem",
				1,
				((ModItem)this).Item.type
			});
		}
	}

	public override void SetDefaults()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 25;
		((ModItem)this).Item.mana = 5;
		base.radiantLifeCost = 2;
		base.isHealer = true;
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = SoundID.Item20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::RedemptionBardHealer.Projectiles.GroomsGift>();
		((ModItem)this).Item.shootSpeed = 8f;
		if (ModContent.GetInstance<BalanceConfig>().radiant != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().radiant * (float)((ModItem)this).Item.damage, 1f);
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			float random1 = (float)Main.rand.Next(-10, 11) * 0.1f * ((float)Math.PI / 4f);
			float random2 = (float)Main.rand.Next(10) * 0.08f * ((float)Math.PI / 4f) * (float)(-Math.Sign(random1));
			Vector2 val = Vector2.Normalize(velocity);
			Vector2 val2 = ((Entity)((ModItem)this).Item).Size;
			Vector2 val3 = position + val * (((Vector2)(ref val2)).Length() - 4f);
			double num = (float)Main.rand.Next(-99, 100) * 0.001f;
			val2 = default(Vector2);
			int p = Projectile.NewProjectile((IEntitySource)(object)source, val3, Utils.RotatedBy(velocity, num, val2), type, damage, knockback, ((Entity)player).whoAmI, 0f, random1, random2);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}
}
