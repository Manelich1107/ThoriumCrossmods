using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Sounds;
using ThoriumRework.Items;

namespace ThoriumRework.Projectiles;

public class FlyingFlute : ModProjectile
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 2;
	}

	public override void AI()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.GetModPlayer<ThoriumPlayer>().flyingFlute && player.ownedProjectileCounts[ModContent.ProjectileType<FlyingFlute>()] + player.ownedProjectileCounts[ModContent.ProjectileType<GildedFlyingFlute>()] < 2)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
			if (((Entity)((ModProjectile)this).Projectile).velocity == Vector2.Zero)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.UnitX * (float)((Entity)player).direction * 6f;
			}
			Projectile projectile = ((ModProjectile)this).Projectile;
			if (++projectile.frameCounter >= Main.projFrames[((ModProjectile)this).Type] * 4)
			{
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			((ModProjectile)this).Projectile.frame = ((ModProjectile)this).Projectile.frameCounter / 6;
			float maxRange = 800f;
			if (((ModProjectile)this).Projectile.ai[0] < 0f)
			{
				((ModProjectile)this).Projectile.ai[0] += 1f;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 0f)
			{
				Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
				while (enumerator.MoveNext())
				{
					NPC npc = enumerator.Current;
					if (npc.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && ((Entity)npc).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
					{
						maxRange = ((Entity)npc).Distance(((Entity)((ModProjectile)this).Projectile).Center);
						((ModProjectile)this).Projectile.ai[1] = ((Entity)npc).whoAmI + 1;
						((ModProjectile)this).Projectile.ai[0] = 1f;
					}
				}
			}
			if (((ModProjectile)this).Projectile.ai[0] <= 0f && ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)player).Center) > 240f)
			{
				Vector2 to = ((Entity)player).Center - ((Entity)((ModProjectile)this).Projectile).Center;
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				((Entity)projectile2).velocity = ((Entity)projectile2).velocity + Utils.SafeNormalize(to, Vector2.UnitY) * (((Vector2)(ref to)).Length() - 200f) * 0.0015f;
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				((Entity)projectile3).velocity = ((Entity)projectile3).velocity * 0.95f;
			}
			else
			{
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				((Entity)projectile4).velocity = ((Entity)projectile4).velocity * 0.98f;
			}
			if (((ModProjectile)this).Projectile.ai[1] > 0f && ((ModProjectile)this).Projectile.ai[0] < 30f && ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[1] - 1]).active)
			{
				Vector2 to2 = ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[1] - 1]).Center;
				((ModProjectile)this).Projectile.localAI[0] = to2.X;
				((ModProjectile)this).Projectile.localAI[1] = to2.Y;
			}
			else
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
			Vector2 targetPos = default(Vector2);
			((Vector2)(ref targetPos))._002Ector(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]);
			((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = Math.Sign((((ModProjectile)this).Projectile.ai[0] > 0f) ? (targetPos.X - ((Entity)((ModProjectile)this).Projectile).Center.X) : ((Entity)((ModProjectile)this).Projectile).velocity.X));
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(new Vector2((float)((Entity)((ModProjectile)this).Projectile).direction, ((Entity)((ModProjectile)this).Projectile).velocity.Y / 15f));
			if (!(((ModProjectile)this).Projectile.ai[0] > 0f))
			{
				return;
			}
			if ((((ModProjectile)this).Projectile.ai[0] += 1f) > 60f)
			{
				((ModProjectile)this).Projectile.ai[0] = -60f;
				((ModProjectile)this).Projectile.ai[1] = 0f;
				return;
			}
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			((Entity)projectile5).velocity = ((Entity)projectile5).velocity * 0.9f;
			Vector2 to3 = Vector2.Normalize(targetPos - ((Entity)((ModProjectile)this).Projectile).Center);
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(Vector2.Normalize(Vector2.Lerp(Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation), to3, MathHelper.Min((float)Math.Sin(((ModProjectile)this).Projectile.ai[0] / 60f * (float)Math.PI) * 2f, 1f))));
			if (((ModProjectile)this).Projectile.ai[0] == 30f)
			{
				((BardItem)ModContent.GetInstance<global::ThoriumRework.Items.FlyingFlute>()).NetApplyEmpowerments(player, BitsByte.op_Implicit((byte)0));
				SoundEngine.PlaySound(ref ThoriumSounds.Flute_Sound, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				if (Main.myPlayer == ((Entity)player).whoAmI)
				{
					NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center + to3 * 27f, to3 * 12f, ModContent.ProjectileType<FlyingFlute2>(), ((ModProjectile)this).Projectile.damage, 0f, ((Entity)player).whoAmI, 0f, 0f, (((ModProjectile)this).Projectile.ModProjectile is GildedFlyingFlute) ? 1f : 0f), 0f, 0f, 0f, 0, 0, 0);
				}
			}
		}
		else
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		int height = texture.Height / Main.projFrames[((ModProjectile)this).Type];
		Rectangle f = default(Rectangle);
		((Rectangle)(ref f))._002Ector(0, height * ((ModProjectile)this).Projectile.frame, texture.Width, height);
		SpriteEffects s = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0);
		float r = ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f * (float)(((ModProjectile)this).Projectile.spriteDirection - 1);
		Vector2 o = new Vector2((float)texture.Width, (float)height) * 0.5f;
		Vector2 p = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		float fade = ((ModProjectile)this).Projectile.ai[0] / 30f;
		if (fade > 0f && fade < 1f)
		{
			for (int i = 0; i < 4; i++)
			{
				Vector2 val = p + Utils.RotatedBy(Vector2.UnitY, (double)(fade * (float)Math.PI + (float)Math.PI / 2f * (float)i), default(Vector2)) * (float)(Math.Sin(fade * (float)Math.PI) + (double)fade) * 2f;
				Rectangle? val2 = f;
				Color val3;
				if (((ModProjectile)this).Projectile.ModProjectile is GildedFlyingFlute)
				{
					Color gold = Color.Gold;
					((Color)(ref gold)).A = 0;
					val3 = gold;
				}
				else
				{
					val3 = NPC.AI_121_QueenSlime_GetDustColor();
				}
				Main.EntitySpriteDraw(texture, val, val2, val3 * fade * ((ModProjectile)this).Projectile.Opacity, r, o, ((ModProjectile)this).Projectile.scale, s, 0f);
			}
		}
		Main.EntitySpriteDraw(texture, p, (Rectangle?)f, Color.White * ((ModProjectile)this).Projectile.Opacity, r, o, ((ModProjectile)this).Projectile.scale, s, 0f);
		if (fade > 1f)
		{
			Main.EntitySpriteDraw(texture, p, (Rectangle?)f, Color.White * ((ModProjectile)this).Projectile.Opacity * (0.25f - (fade - 1f) * 0.25f), r, o, ((ModProjectile)this).Projectile.scale * (1f + (fade - 1f) * 0.5f), s, 0f);
		}
		return false;
	}
}
