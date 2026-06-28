using System;

namespace ThoriumMod.Contracts;

[Flags]
public enum ContractCriterion
{
	None = 0,
	InHardmode = 1,
	InPreHardmode = 2,
	AlmostAllKilled = 4,
	LastContract = 8
}
