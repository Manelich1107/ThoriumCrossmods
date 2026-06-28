using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumRework.Buffs;

namespace ThoriumRework.Projectiles;

public class BlackHole : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_657";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().rag;
	}

	public override void SetStaticDefaults()
	{
		Sets.DismountsPlayersOnHit[((ModProjectile)this).Type] = true;
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Projectile.type] = 3200;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				1,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				9,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				13,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModContent.GetInstance<CompatConfig>().defenseDamage)
		{
			calamity.Call(new object[3]
			{
				"SetDefenseDamageProjectile",
				((ModProjectile)this).Projectile,
				true
			});
		}
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 160);
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.timeLeft = 240;
		((ModProjectile)this).Projectile.hide = true;
	}

	public override void AI()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
		{
			((Entity)((ModProjectile)this).Projectile).direction = ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).direction = 1;
		}
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1];
			if (!((Entity)npc).active)
			{
				((ModProjectile)this).Projectile.Kill();
			}
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npc).Center;
		}
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			if (i != ((Entity)((ModProjectile)this).Projectile).whoAmI && ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)Main.projectile[i]).Center) < 125f && !Main.projectile[i].minion && !Main.projectile[i].minion && !Main.projPet[Main.projectile[i].type] && !Sets.LightPet[Main.projectile[i].type] && ((Entity)Main.projectile[i]).active)
			{
				if (Main.player[Main.projectile[i].owner].HasBuff(ModContent.BuffType<LucidRetaliation>()))
				{
					((Entity)Main.projectile[i]).Center = ((Entity)((ModProjectile)this).Projectile).Center;
				}
				Main.projectile[i].Damage();
				Main.projectile[i].Kill();
			}
		}
		if (!Main.LocalPlayer.HasBuff(ModContent.BuffType<LucidRetaliation>()))
		{
			Player localPlayer = Main.LocalPlayer;
			((Entity)localPlayer).velocity = ((Entity)localPlayer).velocity + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).Center - ((Entity)Main.LocalPlayer).Center) * (0f - (MathHelper.Clamp(Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)Main.LocalPlayer).Center) * 0.04f, 0f, 48f) - 48f)) * 0.02f;
		}
		if (((ModProjectile)this).Projectile.timeLeft < 15)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += 17;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha -= 17;
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
	}

	public override void ModifyHitPlayer(Player target, ref HurtModifiers modifiers)
	{
		Mod FargoSouls = default(Mod);
		if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls) && (bool)FargoSouls.Call(new object[1] { "EternityMode" }))
		{
			ModBuff debuff = default(ModBuff);
			if (FargoSouls.TryFind<ModBuff>("FlamesoftheUniverseBuff", ref debuff))
			{
				target.AddBuff(debuff.Type, 120, true, false);
			}
			if (FargoSouls.TryFind<ModBuff>("ShadowflameBuff", ref debuff))
			{
				target.AddBuff(debuff.Type, 120, true, false);
			}
			if (FargoSouls.TryFind<ModBuff>("DefenselessBuff", ref debuff))
			{
				target.AddBuff(debuff.Type, 300, true, false);
			}
			if (FargoSouls.TryFind<ModBuff>("SmiteBuff", ref debuff))
			{
				target.AddBuff(debuff.Type, 300, true, false);
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		float fade = MathHelper.Lerp(0.5f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		for (int k = 0; k < 50; k++)
		{
			Color glowColor = Color.Lerp(new Color(228, 255, 228, 255), new Color(188, 109, 219, 0), (float)k / 50f) * ((float)k / 50f) * fade;
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, glowColor, Main.GlobalTimeWrappedHourly * (float)((ModProjectile)this).Projectile.spriteDirection * ((float)Math.PI * 2f) / ((float)k / 50f + 1f) * 3f + MathHelper.ToRadians((float)k * 18f * (float)((ModProjectile)this).Projectile.spriteDirection), Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 0.4f * (float)k * fade, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection > 0), 0f);
		}
		texture = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Flash", (AssetRequestMode)2);
		lightColor = new Color(188, 109, 219, 0) * 0.5f * fade;
		Main.EntitySpriteDraw(texture, Vector2.Zero, (Rectangle?)null, lightColor, 0f, Vector2.Zero, Utils.ToVector2(Main.ScreenSize), (SpriteEffects)0, 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Void", (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.Black, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) * 0.5f, fade * 5f, (SpriteEffects)0, 0f);
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		overWiresUI.Add(index);
	}
}
