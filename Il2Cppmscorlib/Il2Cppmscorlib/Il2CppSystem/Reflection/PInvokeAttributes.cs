using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Reflection
{
	// Token: 0x02000626 RID: 1574
	[OriginalName("mscorlib.dll", "System.Reflection", "PInvokeAttributes")]
	[Flags]
	[Serializable]
	public enum PInvokeAttributes
	{
		// Token: 0x04003D40 RID: 15680
		NoMangle = 1,
		// Token: 0x04003D41 RID: 15681
		CharSetMask = 6,
		// Token: 0x04003D42 RID: 15682
		CharSetNotSpec = 0,
		// Token: 0x04003D43 RID: 15683
		CharSetAnsi = 2,
		// Token: 0x04003D44 RID: 15684
		CharSetUnicode = 4,
		// Token: 0x04003D45 RID: 15685
		CharSetAuto = 6,
		// Token: 0x04003D46 RID: 15686
		BestFitUseAssem = 0,
		// Token: 0x04003D47 RID: 15687
		BestFitEnabled = 16,
		// Token: 0x04003D48 RID: 15688
		BestFitDisabled = 32,
		// Token: 0x04003D49 RID: 15689
		BestFitMask = 48,
		// Token: 0x04003D4A RID: 15690
		ThrowOnUnmappableCharUseAssem = 0,
		// Token: 0x04003D4B RID: 15691
		ThrowOnUnmappableCharEnabled = 4096,
		// Token: 0x04003D4C RID: 15692
		ThrowOnUnmappableCharDisabled = 8192,
		// Token: 0x04003D4D RID: 15693
		ThrowOnUnmappableCharMask = 12288,
		// Token: 0x04003D4E RID: 15694
		SupportsLastError = 64,
		// Token: 0x04003D4F RID: 15695
		CallConvMask = 1792,
		// Token: 0x04003D50 RID: 15696
		CallConvWinapi = 256,
		// Token: 0x04003D51 RID: 15697
		CallConvCdecl = 512,
		// Token: 0x04003D52 RID: 15698
		CallConvStdcall = 768,
		// Token: 0x04003D53 RID: 15699
		CallConvThiscall = 1024,
		// Token: 0x04003D54 RID: 15700
		CallConvFastcall = 1280,
		// Token: 0x04003D55 RID: 15701
		MaxValue = 65535
	}
}
