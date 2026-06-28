using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "AstralFang" })]
public class EclipseFang : ThoriumItem
{
	public const int MaxCharge = 40;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { 40 });

	public override void SetDefaults()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 120;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 13;
		((ModItem)this).Item.useAnimation = 13;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(9);
		((ModItem)this).Item.UseSound = SoundID.Item1;
	}

	public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (player.GetThoriumPlayer().itemEclipseFangCharge >= 40)
		{
			damage *= 2f;
		}
	}

	public override void MeleeEffects(Player player, Rectangle hitbox)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (player.GetThoriumPlayer().itemEclipseFangCharge >= 40)
		{
			if (Main.dayTime)
			{
				int dust = Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, 6, 0f, 0f, 0, default(Color), 1.75f);
				Main.dust[dust].noGravity = true;
			}
			else
			{
				int dust2 = Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, 135, 0f, 0f, 0, default(Color), 1.5f);
				Main.dust[dust2].noGravity = true;
			}
		}
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (target.life <= 0 && target.value > 0f && thoriumPlayer.itemEclipseFangCharge < 40)
		{
			int dustCount = 8;
			float dustScale = 1f;
			if (thoriumPlayer.itemEclipseFangCharge == 39)
			{
				dustCount = 25;
				dustScale = 2f;
				SoundEngine.PlaySound(ref SoundID.NPCDeath58, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			}
			if (Main.dayTime)
			{
				for (int i = 0; i < dustCount; i++)
				{
					int num6 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 174, 0f, 0f, 100, default(Color), dustScale);
					Main.dust[num6].noGravity = true;
					Dust obj = Main.dust[num6];
					obj.velocity *= 0.75f;
					int num7 = Main.rand.Next(-45, 46);
					int num8 = Main.rand.Next(-45, 46);
					Main.dust[num6].position.X += num7;
					Main.dust[num6].position.Y += num8;
					Main.dust[num6].velocity.X = (0f - (float)num7) * 0.075f;
					Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.075f;
				}
			}
			else
			{
				for (int j = 0; j < dustCount; j++)
				{
					int num9 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 135, 0f, 0f, 100, default(Color), dustScale);
					Main.dust[num9].noGravity = true;
					Dust obj2 = Main.dust[num9];
					obj2.velocity *= 0.75f;
					int num10 = Main.rand.Next(-45, 46);
					int num11 = Main.rand.Next(-45, 46);
					Main.dust[num9].position.X += num10;
					Main.dust[num9].position.Y += num11;
					Main.dust[num9].velocity.X = (0f - (float)num10) * 0.075f;
					Main.dust[num9].velocity.Y = (0f - (float)num11) * 0.075f;
				}
			}
			thoriumPlayer.itemEclipseFangCharge++;
		}
		if (thoriumPlayer.itemEclipseFangCharge >= 40)
		{
			if (Main.dayTime)
			{
				target.AddBuff(323, 300, false);
			}
			else
			{
				target.AddBuff(ModContent.BuffType<Freezing>(), 180, false);
			}
		}
	}
}
