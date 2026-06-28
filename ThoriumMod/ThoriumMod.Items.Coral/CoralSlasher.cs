using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Dusts;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Coral;

[LegacyName(new string[] { "OceanSlasher" })]
public class CoralSlasher : ModItem
{
	public const int STRIKES_NEEDED = 3;

	private const float fullSpawnRange = (float)Math.PI / 2f;

	private static readonly float[] spawnOffsetRatios = new float[3] { 0.1f, 0.5f, 0.9f };

	public override void SetDefaults()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 11;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 38;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 22, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.UseSound = SoundID.Item1;
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.coralSlasherCharge < 3)
		{
			thoriumPlayer.coralSlasherCharge++;
			int dustAmount = ((thoriumPlayer.coralSlasherCharge <= 3) ? ((thoriumPlayer.coralSlasherCharge >= 3) ? 15 : 6) : 0);
			Color[] dustColor = (Color[])(object)new Color[3]
			{
				new Color(255, 183, 220),
				new Color(105, 255, 164),
				new Color(111, 251, 255)
			};
			for (int i = 0; i < dustAmount; i++)
			{
				int index = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, ModContent.DustType<CoralDust>(), 0f, 0f, 0, Utils.Next<Color>(Main.rand, dustColor), 0.8f);
				Dust obj = Main.dust[index];
				obj.noGravity = true;
				obj.velocity *= 0.75f;
				int x = Main.rand.Next(-45, 46);
				int y = Main.rand.Next(-45, 46);
				obj.position.X += x;
				obj.position.Y += y;
				obj.velocity.X = (float)(-x) * 0.075f;
				obj.velocity.Y = (float)(-y) * 0.075f;
			}
		}
	}

	public override void UseStyle(Player player, Rectangle heldItemFrame)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)player).whoAmI)
		{
			return;
		}
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (!thoriumPlayer.coralSlasherReady)
		{
			return;
		}
		int itemAnimation = player.itemAnimation;
		int itemAnimationMax = player.itemAnimationMax;
		int index = -1;
		for (int i = 0; i < spawnOffsetRatios.Length; i++)
		{
			if (itemAnimation == (int)((float)itemAnimationMax * spawnOffsetRatios[i]))
			{
				index = i;
			}
		}
		if (index > -1)
		{
			float spawnOffset = spawnOffsetRatios[index] * ((float)Math.PI / 2f);
			Vector2 directionTo = Utils.RotatedBy(Vector2.UnitX, (double)(0f - spawnOffset), default(Vector2)) * new Vector2((float)((Entity)player).direction, player.gravDir);
			Vector2 position = ((Entity)player).Center + 20f * directionTo;
			directionTo *= 4f;
			int damage = (int)((float)player.GetWeaponDamage(((ModItem)this).Item, false) * 0.637f);
			Projectile.NewProjectile(player.GetSource_ItemUse(((ModItem)this).Item, (string)null), position, directionTo, ModContent.ProjectileType<CoralSlasherPro>(), damage, 0f, Main.myPlayer, 0f, 0f, 0f);
			if (index == 0)
			{
				thoriumPlayer.coralSlasherCharge = 0;
				thoriumPlayer.coralSlasherReady = false;
			}
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(275, 8);
		obj.AddTile(16);
		obj.Register();
	}
}
