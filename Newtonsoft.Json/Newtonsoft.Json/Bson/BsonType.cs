using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000152 RID: 338
	public enum BsonType : sbyte
	{
		// Token: 0x04000D1B RID: 3355
		Number = 1,
		// Token: 0x04000D1C RID: 3356
		String,
		// Token: 0x04000D1D RID: 3357
		Object,
		// Token: 0x04000D1E RID: 3358
		Array,
		// Token: 0x04000D1F RID: 3359
		Binary,
		// Token: 0x04000D20 RID: 3360
		Undefined,
		// Token: 0x04000D21 RID: 3361
		Oid,
		// Token: 0x04000D22 RID: 3362
		Boolean,
		// Token: 0x04000D23 RID: 3363
		Date,
		// Token: 0x04000D24 RID: 3364
		Null,
		// Token: 0x04000D25 RID: 3365
		Regex,
		// Token: 0x04000D26 RID: 3366
		Reference,
		// Token: 0x04000D27 RID: 3367
		Code,
		// Token: 0x04000D28 RID: 3368
		Symbol,
		// Token: 0x04000D29 RID: 3369
		CodeWScope,
		// Token: 0x04000D2A RID: 3370
		Integer,
		// Token: 0x04000D2B RID: 3371
		TimeStamp,
		// Token: 0x04000D2C RID: 3372
		Long,
		// Token: 0x04000D2D RID: 3373
		MinKey = -1,
		// Token: 0x04000D2E RID: 3374
		MaxKey = 127
	}
}
