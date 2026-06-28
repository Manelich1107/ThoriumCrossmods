using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Spooky.Content.NPCs.Boss.Moco;
using SpookyBardHealer.Buffs;
using SpookyBardHealer.Items;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace SpookyBardHealer;

public class SpookiumPlayer : ModPlayer
{
	public int FiestaMeter;

	public bool FiestaSet;

	public bool SneezeSet;

	public bool GoreHandVisage;

	public bool GoreWitchHat;

	public override void ResetEffects()
	{
		FiestaSet = (SneezeSet = (GoreHandVisage = (GoreWitchHat = false)));
	}

	public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		int s = ((!drawInfo.drawPlayer.armor[10].IsAir) ? 10 : 0);
		ModItem m = drawInfo.drawPlayer.armor[s].ModItem;
		if (m != null && ((ModType)m).Mod.Name == "SpookyBardHealer")
		{
			if (((ModType)m).Name == "GoreWitchHat")
			{
				ref Vector2 helmetOffset = ref drawInfo.helmetOffset;
				helmetOffset -= Utils.RotatedBy(Vector2.UnitY, (double)drawInfo.drawPlayer.headRotation, default(Vector2)) * drawInfo.drawPlayer.gravDir * 6f;
			}
			else if (((ModType)m).Name == "GoreEarVisor")
			{
				ref Vector2 helmetOffset2 = ref drawInfo.helmetOffset;
				helmetOffset2 -= Utils.RotatedBy(Vector2.UnitY, (double)drawInfo.drawPlayer.headRotation, default(Vector2)) * drawInfo.drawPlayer.gravDir * 8f;
			}
			else if (((ModType)m).Name == "SneezePriestNose")
			{
				ref Vector2 helmetOffset3 = ref drawInfo.helmetOffset;
				helmetOffset3 -= Utils.RotatedBy(Vector2.UnitY, (double)drawInfo.drawPlayer.headRotation, default(Vector2)) * drawInfo.drawPlayer.gravDir * 4f;
			}
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		if (SneezeSet && Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI && ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().soulEssence > 4)
		{
			for (int i = 0; i < 10; i++)
			{
				int p = Projectile.NewProjectile(((Entity)((ModPlayer)this).Player).GetSource_Misc("Sneeze Priest Set"), ((Entity)((ModPlayer)this).Player).Center, Vector2.Normalize(((Entity)target).Center - ((Entity)((ModPlayer)this).Player).Center) * 10f + Utils.NextVector2Circular(Main.rand, 6f, 6f), ModContent.ProjectileType<OlfactorySnot>(), damageDone, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				if (i <= 0)
				{
					SoundEngine.PlaySound(ref Moco.SneezeSound2, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
					Player player = ((ModPlayer)this).Player;
					player.immuneTime += (((ModPlayer)this).Player.longInvince ? 40 : 20);
				}
			}
		}
		if (FiestaSet && Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI && FiestaMeter < 1000 && ((ModPlayer)this).Player.ownedProjectileCounts[ModContent.ProjectileType<FiestaSuper>()] == 0 && (hit.DamageType.CountsAsClass((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) || hit.DamageType.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance)))
		{
			int p2 = ModContent.ProjectileType<FiestaMeter>();
			if (((ModPlayer)this).Player.ownedProjectileCounts[p2] == 0)
			{
				p2 = Projectile.NewProjectile(((Entity)((ModPlayer)this).Player).GetSource_Misc("Fiesta Set"), ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, p2, 0, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
			}
			FiestaMeter += damageDone;
			if (FiestaMeter > 1000)
			{
				FiestaMeter = 1000;
			}
		}
		if (GoreHandVisage && Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI && hit.Crit)
		{
			ModItem modItem = ((ModPlayer)this).Player.HeldItem.ModItem;
			ThoriumItem item = (ThoriumItem)(object)((modItem is ThoriumItem) ? modItem : null);
			if (item != null && item.isHealer && item.radiantLifeCost > 0)
			{
				((ModPlayer)this).Player.Heal(item.radiantLifeCost * 2);
			}
		}
	}

	public override IEnumerable<Item> AddStartingItems(bool mediumCoreDeath)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		if (!mediumCoreDeath)
		{
			if (((ModPlayer)this).Player.name.Equals("Aedos"))
			{
				return (IEnumerable<Item>)(object)new Item[1]
				{
					new Item(ModContent.ItemType<TheWitchAuthor>(), 1, 0)
				};
			}
			if (((ModPlayer)this).Player.name.Contains("Dylan") || ((ModPlayer)this).Player.name.Contains("dylan"))
			{
				return (IEnumerable<Item>)(object)new Item[1]
				{
					new Item(ModContent.ItemType<SecretPainting>(), 1, 0)
				};
			}
		}
		return Enumerable.Empty<Item>();
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		if (target.HasBuff(ModContent.BuffType<Ulcer>()))
		{
			modifiers.FinalDamage.Flat += 5f;
		}
	}

	public override void FrameEffects()
	{
		bool isBodyRaised = (((ModPlayer)this).Player.bodyFrame.Y >= ((ModPlayer)this).Player.bodyFrame.Height * 7 && ((ModPlayer)this).Player.bodyFrame.Y <= ((ModPlayer)this).Player.bodyFrame.Height * 9) || (((ModPlayer)this).Player.bodyFrame.Y >= ((ModPlayer)this).Player.bodyFrame.Height * 14 && ((ModPlayer)this).Player.bodyFrame.Y <= ((ModPlayer)this).Player.bodyFrame.Height * 16);
		if (((ModPlayer)this).Player.waist != -1)
		{
			return;
		}
		if (((ModPlayer)this).Player.legs == MushroomMarcherBoots.MushroomMarcherLegs)
		{
			((ModPlayer)this).Player.waist = EquipLoader.GetEquipSlot(((ModType)this).Mod, isBodyRaised ? ((ModType)ModContent.GetInstance<MushroomMarcherBoots>()).Name : ((ModType)ModContent.GetInstance<MushroomMarcherArmor>()).Name, (EquipType)8);
			if (!isBodyRaised)
			{
				((ModPlayer)this).Player.legs = EquipLoader.GetEquipSlot(((ModType)this).Mod, ((ModType)ModContent.GetInstance<MushroomMarcherArmor>()).Name, (EquipType)2);
			}
		}
		else if (((ModPlayer)this).Player.legs == SneezePriestGreaves.SneezePriestLegs)
		{
			((ModPlayer)this).Player.waist = EquipLoader.GetEquipSlot(((ModType)this).Mod, isBodyRaised ? ((ModType)ModContent.GetInstance<SneezePriestGreaves>()).Name : ((ModType)ModContent.GetInstance<SneezePriestRobe>()).Name, (EquipType)8);
		}
	}
}
