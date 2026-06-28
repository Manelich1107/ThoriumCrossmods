using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class DrumMalletPro : BardProjectile
{
	private float pitch;

	private bool syncSound;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 2;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 22;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 1200;
		((ModProjectile)this).Projectile.netImportant = true;
		fadeOutTime = 30;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
			Rectangle frame = Utils.Frame(texture2D, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
			Vector2 drawOrigin = default(Vector2);
			((Vector2)(ref drawOrigin))._002Ector((float)texture2D.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
			for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
			{
				Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
				Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
				Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)frame, color * 0.4f, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale * ((ModProjectile)this).Projectile.ai[1], (SpriteEffects)0, 0f);
			}
		}
		return true;
	}

	public override void AI()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft < 1190 && ((Entity)((ModProjectile)this).Projectile).velocity.X < 1f && ((Entity)((ModProjectile)this).Projectile).velocity.X > -1f)
		{
			for (int k = 0; k < 255; k++)
			{
				Player target = Main.player[k];
				if (((Entity)target).active && !target.dead && ((Entity)target).velocity.Y > 3f && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 784f && (!target.GetThoriumPlayer().accOvercomingGrief || ((ModProjectile)this).Projectile.owner == ((Entity)target).whoAmI))
				{
					if (((Entity)target).velocity.Y < 15f)
					{
						((Entity)target).velocity.Y *= 1.5f;
					}
					((Entity)target).velocity.Y = 0f - ((Entity)target).velocity.Y;
					target.fallStart = (int)(((Entity)target).position.Y / 16f);
					((ModProjectile)this).Projectile.frameCounter = 0;
					((ModProjectile)this).Projectile.frame = 0;
					((ModProjectile)this).Projectile.ai[0] = 1f;
					((ModProjectile)this).Projectile.ai[1] = 0f;
					SoundEngine.PlaySound(ref SoundID.Item56, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
					break;
				}
			}
		}
		((Entity)((ModProjectile)this).Projectile).velocity.X *= 0.9f;
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 2.5f;
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 10f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 10f;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			((ModProjectile)this).Projectile.ai[1] += 0.1f;
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 3)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame >= 4)
			{
				((ModProjectile)this).Projectile.ai[0] = 0f;
				((ModProjectile)this).Projectile.frame = 0;
				return;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.ai[1] -= 0.1f;
		}
		else
		{
			((ModProjectile)this).Projectile.ai[1] = 0f;
		}
		int malletType = ModContent.ProjectileType<DrumMalletPro2>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile mallet = Main.projectile[i];
			if (!((Entity)mallet).active || mallet.owner != ((ModProjectile)this).Projectile.owner || mallet.type != malletType)
			{
				continue;
			}
			if (!(((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)mallet).Center) < 1024f))
			{
				Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
				if (!((Rectangle)(ref hitbox)).Intersects(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Hitbox))
				{
					continue;
				}
			}
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			((ModProjectile)this).Projectile.ai[0] = 1f;
			((ModProjectile)this).Projectile.ai[1] = 0f;
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				BardItem.ModifyPitch(player.RotatedRelativePoint(player.MountedCenter, false, true), Main.MouseWorld, ref pitch);
				((ModProjectile)this).Projectile.netUpdate = true;
				syncSound = true;
				PlayDrum();
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, 0f, 0f, ModContent.ProjectileType<DrumMalletPro3>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				mallet.NetSync();
			}
			mallet.Kill();
		}
	}

	private void PlayDrum()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!Main.dedServ)
		{
			BardItem.PlaySound(Main.player[((ModProjectile)this).Projectile.owner], ThoriumSounds.Snare_Drum, pitch);
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(syncSound);
		if (syncSound)
		{
			writer.Write(pitch);
			syncSound = false;
			pitch = 0f;
		}
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		syncSound = reader.ReadBoolean();
		if (syncSound)
		{
			pitch = reader.ReadSingle();
			PlayDrum();
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
