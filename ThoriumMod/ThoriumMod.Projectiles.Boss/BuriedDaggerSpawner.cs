using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.Dusts;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Boss;

public class BuriedDaggerSpawner : ModProjectile
{
	public int timeLeft = 180;

	public override string Texture => "ThoriumMod/Empty";

	public int AttachedPlayerIndex
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value + 1;
		}
	}

	public bool HasPlayer
	{
		get
		{
			if (AttachedPlayerIndex > -1)
			{
				return AttachedPlayerIndex <= 255;
			}
			return false;
		}
	}

	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 50;
		((Entity)((ModProjectile)this).Projectile).height = 50;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = timeLeft;
	}

	public override void OnSpawn(IEntitySource source)
	{
		if (source is IEntitySource_HasAttachedEntity attached)
		{
			Entity attachedEntity = attached.AttachedEntity;
			Player player = (Player)(object)((attachedEntity is Player) ? attachedEntity : null);
			if (player != null)
			{
				AttachedPlayerIndex = ((Entity)player).whoAmI;
			}
		}
	}

	public override void AI()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		if (!HasPlayer)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Player player = Main.player[AttachedPlayerIndex];
		if (((ModProjectile)this).Projectile.timeLeft == timeLeft - 1)
		{
			ProjectileHelper.HandleDustBurstBasic(((Entity)((ModProjectile)this).Projectile).position, 15, ((Entity)((ModProjectile)this).Projectile).width / 2, 5f, ModContent.DustType<LoveDust>(), 0, 1f, noGravity: true, noLight: false);
		}
		if (((ModProjectile)this).Projectile.timeLeft % 5 == 0 && ((ModProjectile)this).Projectile.timeLeft < timeLeft)
		{
			float num102 = 30f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(20f, 7.5f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, ModContent.DustType<LoveDust>(), 0f, 0f, 0, Color.White, 0.75f);
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)((ModProjectile)this).Projectile).Center + vector12;
				Main.dust[num104].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 0f;
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft > 60)
		{
			((Entity)((ModProjectile)this).Projectile).Center = new Vector2(((Entity)player).Center.X, ((Entity)player).Center.Y + 50f);
		}
		if (((ModProjectile)this).Projectile.timeLeft == 4)
		{
			SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
				int type = ModContent.ProjectileType<BuriedDagger>();
				Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X - 16f, ((Entity)((ModProjectile)this).Projectile).Center.Y, 0f, -7f, type, 30, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - 10f, 0f, -7f, type, 30, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X + 16f, ((Entity)((ModProjectile)this).Projectile).Center.Y, 0f, -7f, type, 30, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
	}
}
