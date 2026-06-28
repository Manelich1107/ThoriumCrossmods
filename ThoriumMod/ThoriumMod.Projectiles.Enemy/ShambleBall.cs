using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Enemy;

public class ShambleBall : ThoriumProjectile
{
	public bool noise;

	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.aiStyle = 14;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 270;
		fadeOutTime = 30;
	}

	public override void AI()
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[1] = ((ModProjectile)this).Projectile.ai[1];
			((ModProjectile)this).Projectile.localAI[0] = 1f;
		}
		if (((ModProjectile)this).Projectile.localAI[1] == 255f)
		{
			return;
		}
		Player target = Main.player[(int)((ModProjectile)this).Projectile.localAI[1]];
		if (Main.netMode != 1 && (!((Entity)target).active || target.dead || target.GetThoriumPlayer().ballnChain || ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) > 62500f))
		{
			((ModProjectile)this).Projectile.ai[1] = 255f;
			((ModProjectile)this).Projectile.netUpdate = true;
			UnshacklePlayer(target);
			return;
		}
		if (Main.netMode == 1 && ((ModProjectile)this).Projectile.ai[0] != ((ModProjectile)this).Projectile.localAI[1] && ((ModProjectile)this).Projectile.ai[1] == 255f)
		{
			UnshacklePlayer(target);
			return;
		}
		target.AddBuff(ModContent.BuffType<ShambleBallDebuff>(), 2, true, false);
		if (!(((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 5625f))
		{
			float speed = 2f;
			float weight = 10f;
			Vector2 velocity = ((Entity)((ModProjectile)this).Projectile).Center - ((Entity)target).Center;
			float length = ((Vector2)(ref velocity)).Length();
			velocity *= speed / length;
			if (((Entity)target).velocity.Y * target.gravDir < 0f)
			{
				((Entity)target).velocity.Y *= 0.7f;
			}
			((Entity)target).velocity = (((Entity)target).velocity * (weight - 1f) + velocity) / weight;
		}
	}

	private void UnshacklePlayer(Player target)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.localAI[1] = ((ModProjectile)this).Projectile.ai[1];
		if (!Main.dedServ)
		{
			Vector2 toPlayer = ((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center;
			int numGores = 8;
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			for (int k = 0; k < numGores; k++)
			{
				Gore.NewGore(source, ((Entity)((ModProjectile)this).Projectile).Center + toPlayer / (float)numGores * (float)k, -Utils.RotatedByRandom(Vector2.UnitY, 0.7853981852531433) * 2f, ((ModType)this).Mod.Find<ModGore>("ShambleChain").Type, 0.8f);
			}
			SoundStyle val = SoundID.Item37;
			val = ((SoundStyle)(ref val)).WithVolumeScale(0.5f);
			SoundEngine.PlaySound(ref val, (Vector2?)(((Entity)((ModProjectile)this).Projectile).Center + toPlayer / 2f), (SoundUpdateCallback)null);
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!noise)
		{
			SoundEngine.PlaySound(ref ThoriumSounds.MetalClank, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			noise = true;
		}
		return true;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f || ((ModProjectile)this).Projectile.localAI[1] == 255f)
		{
			return true;
		}
		Player target = Main.player[(int)((ModProjectile)this).Projectile.localAI[1]];
		if (((Entity)target).active && !target.dead)
		{
			int goreType = ((ModType)this).Mod.Find<ModGore>("ShambleChain").Type;
			Main.instance.LoadGore(goreType);
			Texture2D texture = TextureAssets.Gore[goreType].Value;
			Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center;
			Vector2 mountedCenter = target.MountedCenter;
			Vector2 origin = Utils.Size(texture) * 0.5f;
			float step = texture.Height;
			Vector2 toPlayer = mountedCenter - position;
			float rotation = Utils.ToRotation(toPlayer) - (float)Math.PI / 2f;
			bool drawChainLink = true;
			if (Utils.HasNaNs(position) || Utils.HasNaNs(toPlayer))
			{
				drawChainLink = false;
			}
			while (drawChainLink)
			{
				float length = ((Vector2)(ref toPlayer)).Length();
				if (length < step + 1f)
				{
					drawChainLink = false;
					continue;
				}
				position += toPlayer / length * step;
				toPlayer = mountedCenter - position;
				Color color = Lighting.GetColor((int)position.X / 16, (int)position.Y / 16);
				color = ((ModProjectile)this).Projectile.GetAlpha(color);
				Main.EntitySpriteDraw(texture, position - Main.screenPosition, (Rectangle?)null, color, rotation, origin, 1f, (SpriteEffects)0, 0f);
			}
		}
		return true;
	}
}
