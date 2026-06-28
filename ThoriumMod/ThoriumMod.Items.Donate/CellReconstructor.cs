using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class CellReconstructor : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.mana = 25;
		healType = HealType.Ally;
		healAmount = 12;
		healDisplay = true;
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.UseSound = SoundID.Item115;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<CellReconstructorPro>();
		((ModItem)this).Item.shootSpeed = 4f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void UseAnimation(Player player)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.mana = 10;
			((ModItem)this).Item.reuseDelay = 20;
			((ModItem)this).Item.UseSound = SoundID.Item8;
		}
		else
		{
			((ModItem)this).Item.mana = 25;
			((ModItem)this).Item.reuseDelay = 0;
			((ModItem)this).Item.UseSound = SoundID.Item115;
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			for (int k = 0; k < 255; k++)
			{
				Player target = Main.player[k];
				ThoriumPlayer thoriumTarget = target.GetThoriumPlayer();
				if (((Entity)target).active && target != player && ((Entity)target).DistanceSQ(((Entity)player).Center) < 122500f)
				{
					thoriumTarget.SetLifeRecoveryEffect(LifeRecoveryEffectType.CellReconstructor, 120, request: true);
				}
			}
			float num102 = 200f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(350f, 350f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)player).Center, 0, 0, 110, 0f, 0f, 0, default(Color), 1.5f);
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)player).Center + vector12;
				Main.dust[num104].velocity = ((Entity)player).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 0f;
			}
			return false;
		}
		return true;
	}
}
