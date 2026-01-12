using System;

namespace NatML.API.Types
{
	// Token: 0x0200003D RID: 61
	public enum Dtype
	{
		// Token: 0x040001DD RID: 477
		Undefined,
		// Token: 0x040001DE RID: 478
		Int8 = 10,
		// Token: 0x040001DF RID: 479
		Int16 = 2,
		// Token: 0x040001E0 RID: 480
		Int32,
		// Token: 0x040001E1 RID: 481
		Int64,
		// Token: 0x040001E2 RID: 482
		Uint8 = 1,
		// Token: 0x040001E3 RID: 483
		Uint16 = 11,
		// Token: 0x040001E4 RID: 484
		Uint32,
		// Token: 0x040001E5 RID: 485
		Uint64,
		// Token: 0x040001E6 RID: 486
		Float16,
		// Token: 0x040001E7 RID: 487
		Float32 = 5,
		// Token: 0x040001E8 RID: 488
		Float64,
		// Token: 0x040001E9 RID: 489
		Bool = 15,
		// Token: 0x040001EA RID: 490
		String = 7,
		// Token: 0x040001EB RID: 491
		Image = 16,
		// Token: 0x040001EC RID: 492
		Audio = 18,
		// Token: 0x040001ED RID: 493
		Video,
		// Token: 0x040001EE RID: 494
		Binary = 17,
		// Token: 0x040001EF RID: 495
		List = 8,
		// Token: 0x040001F0 RID: 496
		Dict
	}
}
