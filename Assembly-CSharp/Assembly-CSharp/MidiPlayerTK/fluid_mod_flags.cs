using System;

namespace MidiPlayerTK
{
	// Token: 0x020001E4 RID: 484
	public enum fluid_mod_flags
	{
		// Token: 0x04004771 RID: 18289
		FLUID_MOD_POSITIVE,
		// Token: 0x04004772 RID: 18290
		FLUID_MOD_NEGATIVE,
		// Token: 0x04004773 RID: 18291
		FLUID_MOD_UNIPOLAR = 0,
		// Token: 0x04004774 RID: 18292
		FLUID_MOD_BIPOLAR = 2,
		// Token: 0x04004775 RID: 18293
		FLUID_MOD_LINEAR = 0,
		// Token: 0x04004776 RID: 18294
		FLUID_MOD_CONCAVE = 4,
		// Token: 0x04004777 RID: 18295
		FLUID_MOD_CONVEX = 8,
		// Token: 0x04004778 RID: 18296
		FLUID_MOD_SWITCH = 12,
		// Token: 0x04004779 RID: 18297
		FLUID_MOD_GC = 0,
		// Token: 0x0400477A RID: 18298
		FLUID_MOD_CC = 16
	}
}
