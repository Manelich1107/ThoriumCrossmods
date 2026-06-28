using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class Glacier2 : ModProjectile
{
	public override string Texture => "ThoriumMod/Projectiles/GlacierPro2";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().strider;
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 5;
		Sets.DontAttachHideToAlpha[((ModProjectile)this).Projectile.type] = true;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				4,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 80;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 42;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 0) * (0.75f * ((ModProjectile)this).Projectile.Opacity);
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		behindNPCsAndTiles.Add(index);
	}

	public override void AI()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.scale = ((ModProjectile)this).Projectile.ai[1];
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = ((!(((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)) ? 1 : (-1)));
			if (((ModProjectile)this).Projectile.timeLeft < 10)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.alpha += 20;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[0] < 1f && Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).BottomLeft, ((Entity)((ModProjectile)this).Projectile).width, 1, true))
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
			((ModProjectile)this).Projectile.alpha = 0;
			((ModProjectile)this).Projectile.timeLeft = 40;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation += Utils.NextFloat(Main.rand, -0.1f, 0.1f);
			for (int i = 0; i < 4; i++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height + 12, 15, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-5, -1), 175, default(Color), 1f);
				Main.dust[dust].noGravity = true;
			}
		}
		if (((ModProjectile)this).Projectile.frame > 1 && !((ModProjectile)this).Projectile.hostile)
		{
			((ModProjectile)this).Projectile.hostile = true;
			SoundStyle soundStyle = SoundID.Item27;
			soundStyle = ((SoundStyle)(ref soundStyle)).WithVolumeScale(0.5f);
			SoundEngine.PlaySound(ref soundStyle, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 2)
		{
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			for (int i = 0; i < 2; i++)
			{
				Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 176, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-4, 3), 50, default(Color) * 0.67f, 1.35f);
				string spawnedGore = "IceBreakerGore" + (i + 1);
				Gore.NewGoreDirect(source, new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y + 20f), Vector2.Zero, ModLoader.GetMod("ThoriumMod").Find<ModGore>(spawnedGore).Type, 1f).velocity = new Vector2(Utils.NextFloat(Main.rand, -1.5f, 2.5f), Utils.NextFloat(Main.rand, -3.5f, -0.5f));
			}
		}
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 3 + ((ModProjectile)this).Projectile.frame)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type] - 1)
		{
			((ModProjectile)this).Projectile.frame = Main.projFrames[((ModProjectile)this).Projectile.type] - 1;
		}
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		Mod FargoSouls = default(Mod);
		bool b = default(bool);
		int num;
		if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls))
		{
			object obj = FargoSouls.Call(new object[1] { "EternityMode" });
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
		ModBuff debuff = default(ModBuff);
		if (((uint)num & (b ? 1u : 0u)) != 0 && FargoSouls.TryFind<ModBuff>("HypothermiaBuff", ref debuff))
		{
			target.AddBuff(debuff.Type, 120, true, false);
		}
	}
}
