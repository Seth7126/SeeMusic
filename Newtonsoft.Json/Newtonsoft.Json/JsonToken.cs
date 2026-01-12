using System;

namespace Newtonsoft.Json
{
	// Token: 0x02000031 RID: 49
	public enum JsonToken
	{
		// Token: 0x0400025D RID: 605
		None,
		// Token: 0x0400025E RID: 606
		StartObject,
		// Token: 0x0400025F RID: 607
		StartArray,
		// Token: 0x04000260 RID: 608
		StartConstructor,
		// Token: 0x04000261 RID: 609
		PropertyName,
		// Token: 0x04000262 RID: 610
		Comment,
		// Token: 0x04000263 RID: 611
		Raw,
		// Token: 0x04000264 RID: 612
		Integer,
		// Token: 0x04000265 RID: 613
		Float,
		// Token: 0x04000266 RID: 614
		String,
		// Token: 0x04000267 RID: 615
		Boolean,
		// Token: 0x04000268 RID: 616
		Null,
		// Token: 0x04000269 RID: 617
		Undefined,
		// Token: 0x0400026A RID: 618
		EndObject,
		// Token: 0x0400026B RID: 619
		EndArray,
		// Token: 0x0400026C RID: 620
		EndConstructor,
		// Token: 0x0400026D RID: 621
		Date,
		// Token: 0x0400026E RID: 622
		Bytes
	}
}
