using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumRework.Projectiles;

namespace ThoriumRework.Items;

public class JellyfishJam : BardItem
{
	private int counter;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetStaticDefaults()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Main.RegisterItemAnimation(((ModItem)this).Item.type, (DrawAnimation)new DrawAnimationVertical(4, 4, false));
		base.Empowerments.AddInfo<EmpowermentProlongation>((byte)3, 0);
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 38;
		((ModItem)this).Item.holdStyle = 6;
		((ModItem)this).Item.useStyle = 14;
		((ModItem)this).Item.useTime = 16;
		((ModItem)this).Item.useAnimation = 16;
		((ModItem)this).Item.damage = 18;
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 50, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 6f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumRework.Projectiles.JellyfishJam>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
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
		((BardItem)this).InspirationCost = 1;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			velocity = Utils.RotatedBy(velocity, (double)((counter % 2 == 0) ? ((float)Math.PI / 4f) : (-(float)Math.PI / 4f)), default(Vector2));
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, (counter % 2 == 0) ? (-1f) : 1f, 0f, (counter == 0 || counter == 4 || counter == 5) ? 1f : ((counter == 2 || counter == 6) ? 2f : 0f));
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			position = player.MountedCenter + new Vector2(20f, -14f) * player.Directions * ((ModItem)this).Item.scale;
			switch (counter)
			{
			case 0:
				p = Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Zero, ModContent.ProjectileType<VisualShockwave>(), 0, 0f, Main.myPlayer, 2f, Main.rgbToHsl(Color.Aquamarine).X, 0f);
				Main.projectile[p].localAI[0] = 1f;
				Main.projectile[p].localAI[1] = 0.8f;
				SoundEngine.PlaySound(ref SoundID.Item146, (Vector2?)position, (SoundUpdateCallback)null);
				break;
			case 2:
			case 6:
				p = Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Zero, ModContent.ProjectileType<VisualShockwave>(), 0, 0f, Main.myPlayer, 2f, Main.rgbToHsl(Color.Lime).X, 0f);
				Main.projectile[p].localAI[0] = 1f;
				Main.projectile[p].localAI[1] = 0.8f;
				SoundEngine.PlaySound(ref SoundID.Item147, (Vector2?)position, (SoundUpdateCallback)null);
				break;
			case 4:
			case 5:
				p = Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Zero, ModContent.ProjectileType<VisualShockwave>(), 0, 0f, Main.myPlayer, 1f, Main.rgbToHsl(Color.Aquamarine).X, 0f);
				Main.projectile[p].localAI[0] = 1f;
				Main.projectile[p].localAI[1] = 0.8f;
				SoundEngine.PlaySound(ref SoundID.Item141, (Vector2?)position, (SoundUpdateCallback)null);
				break;
			}
			if (++counter > 7)
			{
				counter = 0;
			}
		}
		return false;
	}
}
