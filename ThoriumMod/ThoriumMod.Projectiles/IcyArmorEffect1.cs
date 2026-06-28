using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.NPCs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class IcyArmorEffect1 : ModProjectile
{
	private bool activeState;

	private bool lingerAdjust;

	private int lingerTimer;

	public float visualMultiplier = 0.25f;

	private const int FADE_IN_PERIOD = 45;

	private const int FADE_OUT_PERIOD = 120;

	private const int LINGER_PERIOD = 60;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 110;
		((Entity)((ModProjectile)this).Projectile).height = 110;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 7200;
		((ModProjectile)this).AIType = 14;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		Texture2D value = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Blur", (AssetRequestMode)2).Value;
		Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY) - Main.screenPosition;
		Rectangle sourceRectangle = Utils.Frame(value, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Main.EntitySpriteDraw(value, position, (Rectangle?)sourceRectangle, Color.White * 0.25f, ((ModProjectile)this).Projectile.rotation, Utils.Size(sourceRectangle) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return true;
	}

	public override void AI()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.dead || !player.GetThoriumPlayer().setIcy)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		((ModProjectile)this).Projectile.timeLeft = 5;
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 1f;
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
				Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<IcyArmorEffect2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<IcyArmorEffect3>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
		ScanNPCs();
		if (lingerAdjust)
		{
			lingerTimer--;
			if (lingerTimer < 0)
			{
				activeState = false;
				lingerTimer = 0;
			}
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.125f * visualMultiplier;
		((ModProjectile)this).Projectile.Opacity = visualMultiplier;
		if (activeState)
		{
			visualMultiplier += 1f / 60f;
			if (visualMultiplier > 1f)
			{
				visualMultiplier = 1f;
			}
		}
		else
		{
			visualMultiplier -= 1f / 160f;
			if (visualMultiplier < 0.25f)
			{
				visualMultiplier = 0.25f;
			}
		}
	}

	private void ScanNPCs()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		lingerAdjust = true;
		int frozenType = ModContent.BuffType<Freezing>();
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			if (!target.CanBeChasedBy((object)null, false) || target.damage <= 0 || target.buffImmune[frozenType])
			{
				continue;
			}
			float num = ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center);
			if (num < 18496f)
			{
				activeState = true;
				lingerTimer = 60;
				lingerAdjust = false;
			}
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (!(num < 7225f) || !(((ModProjectile)this).Projectile.ai[1] > 30f))
			{
				continue;
			}
			if (!target.HasBuff(frozenType))
			{
				ThoriumGlobalNPC thoriumGlobalNPC = target.GetThoriumGlobalNPC();
				SoundStyle val;
				if (thoriumGlobalNPC.chill < 2)
				{
					thoriumGlobalNPC.chill++;
					target.AddBuff(ModContent.BuffType<Chill>(), 110, false);
					val = SoundID.Item50;
					val = ((SoundStyle)(ref val)).WithVolumeScale(0.7f);
					SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				}
				else
				{
					target.AddBuff(frozenType, 120, false);
					val = SoundID.Item30;
					val = ((SoundStyle)(ref val)).WithVolumeScale(0.7f);
					SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				}
			}
			else
			{
				target.AddBuff(frozenType, 120, false);
			}
			((ModProjectile)this).Projectile.ai[1] = 0f;
		}
	}
}
