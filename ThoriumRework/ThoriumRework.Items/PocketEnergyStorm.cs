using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumRework.Projectiles;

namespace ThoriumRework.Items;

public class PocketEnergyStorm : ModItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetStaticDefaults()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		Main.RegisterItemAnimation(((ModItem)this).Item.type, (DrawAnimation)new DrawAnimationVertical(4, 6, false));
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 42;
		((Entity)((ModItem)this).Item).height = 42;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.useTime = 12;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.autoReuse = true;
		Mod Calamity = default(Mod);
		DamageClass d = default(DamageClass);
		if (ModLoader.TryGetMod("CalamityMod", ref Calamity) && Calamity.TryFind<DamageClass>("RogueDamageClass", ref d))
		{
			((ModItem)this).Item.DamageType = d;
		}
		else
		{
			((ModItem)this).Item.DamageType = DamageClass.Throwing;
		}
		((ModItem)this).Item.damage = 31;
		((ModItem)this).Item.knockBack = 2.5f;
		if (!ModLoader.HasMod("FargowiltasSouls") || !ModContent.GetInstance<CompatConfig>().eternityModeOnly)
		{
			if (ModContent.GetInstance<CompatConfig>().masterDropsAreNonExclusive)
			{
				((ModItem)this).Item.expert = true;
			}
			else
			{
				((ModItem)this).Item.master = true;
			}
		}
		((ModItem)this).Item.value = Item.sellPrice(0, 7, 50, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.crit = 12;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GraniteCharge>();
		((ModItem)this).Item.shootSpeed = 7.5f;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.channel = true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			Mod Calamity = default(Mod);
			bool b = default(bool);
			int num;
			if (ModLoader.TryGetMod("CalamityMod", ref Calamity))
			{
				object obj = Calamity.Call(new object[2] { "CanStealthStrike", player });
				if (obj is bool)
				{
					b = (bool)obj;
					num = 1;
				}
				else
				{
					num = 0;
				}
			}
			else
			{
				num = 0;
			}
			if (((uint)num & (b ? 1u : 0u)) != 0)
			{
				for (int i = 0; i < 9; i++)
				{
					int z = Projectile.NewProjectile((IEntitySource)(object)source, position + Utils.RotatedBy(Vector2.Normalize(velocity), (double)((float)Math.PI * 2f / 9f * (float)i), default(Vector2)) * 64f, Vector2.Zero, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
					Calamity.Call(new object[2]
					{
						"SetStealthProjectile",
						Main.projectile[z]
					});
					NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
					if (i == 8)
					{
						Calamity.Call(new object[2] { "ConsumeStealth", player });
					}
				}
			}
			else if (player.ownedProjectileCounts[type] < 20)
			{
				if (player.ownedProjectileCounts[type] == 19)
				{
					for (int j = 0; j < 4; j++)
					{
						ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
						{
							PositionInWorld = ((Entity)player).Center,
							MovementVector = Utils.RotatedBy(Vector2.UnitY, (double)((float)Math.PI / 2f * (float)j), default(Vector2)),
							UniqueInfoPiece = (byte)(Main.rgbToHsl(new Color(183, 247, 255)).X * 255f)
						}, (int?)null);
					}
				}
				velocity /= ((Vector2)(ref velocity)).Length();
				position += Utils.RotatedBy(velocity, (double)(Utils.NextFloat(Main.rand, (float)Math.PI / 4f) - (float)Math.PI / 8f), default(Vector2)) * 64f;
				int z2 = Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Zero, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, z2, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		return false;
	}

	public override bool RangedPrefix()
	{
		return true;
	}
}
