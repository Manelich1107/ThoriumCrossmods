using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossForgottenOne;

namespace ThoriumRework.Projectiles;

public class AbyssalApparition : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().abyssion;
	}

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				3,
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
		((Entity)((ModProjectile)this).Projectile).width = 96;
		((Entity)((ModProjectile)this).Projectile).height = 96;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 2;
	}

	public override void OnSpawn(IEntitySource source)
	{
		EntitySource_Parent parent = (EntitySource_Parent)(object)((source is EntitySource_Parent) ? source : null);
		bool b = default(bool);
		int num;
		if (parent != null)
		{
			Entity entity = parent.Entity;
			NPC npc = (NPC)(object)((entity is NPC) ? entity : null);
			Mod Calamity = default(Mod);
			if (npc != null && npc.ModNPC is ForgottenOneReleased && ModLoader.TryGetMod("CalamityMod", ref Calamity))
			{
				object obj = Calamity.Call(new object[2] { "GetDifficultyActive", "BossRush" });
				if (obj is bool)
				{
					b = (bool)obj;
					num = 1;
				}
				else
				{
					num = 0;
				}
				goto IL_006a;
			}
		}
		num = 0;
		goto IL_006a;
		IL_006a:
		if (((uint)num & (b ? 1u : 0u)) != 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.extraUpdates++;
		}
	}

	public override void AI()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.timeLeft = (int)(((ModProjectile)this).Projectile.ai[1] -= 1f);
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
		if (((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			return;
		}
		NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[0]];
		if (!((Entity)npc).active)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		else if (((ModProjectile)this).Projectile.ai[2] == 0f)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npc).Center;
			((Entity)((ModProjectile)this).Projectile).direction = ((Entity)npc).direction;
		}
		else if (((ModProjectile)this).Projectile.ai[2] == 1f)
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).Center - ((Entity)Main.player[npc.target]).Center);
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)Main.player[npc.target]).Center - ((Entity)((ModProjectile)this).Projectile).Center) * ((npc.ai[2] > 1f) ? (-6f) : 2f);
		}
		else if (((ModProjectile)this).Projectile.ai[2] == 3f && npc.ai[1] % 180f > 60f)
		{
			if ((((ModProjectile)this).Projectile.ai[2] -= 1f) < 3f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = ((Entity)npc).velocity * ModContent.GetInstance<CompatConfig>().speedScale;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[2] == 4f)
		{
			if (npc.ai[1] > 60f)
			{
				((ModProjectile)this).Projectile.ai[2] = 2f;
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * (0f - ((Vector2)(ref ((Entity)npc).velocity)).Length()) * ModContent.GetInstance<CompatConfig>().speedScale;
			}
			else
			{
				((ModProjectile)this).Projectile.rotation = Utils.ToRotation(-((Entity)((ModProjectile)this).Projectile).velocity);
			}
			((ModProjectile)this).Projectile.spriteDirection = npc.spriteDirection;
		}
		else if (((ModProjectile)this).Projectile.ai[2] == 2f)
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			return false;
		}
		NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[0]];
		if (((ModProjectile)this).Projectile.ai[2] == 0f || ((ModProjectile)this).Projectile.ai[2] == 3f)
		{
			((ModProjectile)this).Projectile.spriteDirection = npc.spriteDirection;
			((ModProjectile)this).Projectile.rotation = npc.rotation;
			if (((ModProjectile)this).Projectile.ai[2] == 0f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npc).Center;
				ref float y = ref ((Entity)((ModProjectile)this).Projectile).position.Y;
				float num = y;
				ModNPC modNPC = npc.ModNPC;
				y = num - (float)((((modNPC != null) ? ((ModType)modNPC).Name : null) == "ForgottenOne") ? 2 : 8);
				lightColor = new Color(200, 200, 200, 0);
			}
			else
			{
				lightColor = Color.White;
			}
			((ModProjectile)this).Projectile.scale = npc.scale;
		}
		else if (((ModProjectile)this).Projectile.ai[2] == 1f)
		{
			lightColor = new Color(125, 125, 255, 255);
		}
		else
		{
			lightColor = Color.White;
		}
		ModNPC modNPC2 = npc.ModNPC;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((modNPC2 != null) ? modNPC2.Texture : null) ?? ((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)npc.frame, lightColor * MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f), ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.npcFrameCount[npc.type])) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection > 0), 0f);
		return false;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		overWiresUI.Add(index);
	}
}
