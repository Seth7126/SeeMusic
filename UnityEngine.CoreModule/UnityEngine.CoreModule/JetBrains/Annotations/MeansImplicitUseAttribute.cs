using System;

namespace JetBrains.Annotations
{
	// Token: 0x02000A6B RID: 2667
	public sealed class MeansImplicitUseAttribute : Attribute
	{
		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06003699 RID: 13977 RVA: 0x0000386C File Offset: 0x00001A6C
		public ImplicitUseKindFlags UseKindFlags
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x0600369A RID: 13978 RVA: 0x0000386C File Offset: 0x00001A6C
		public ImplicitUseTargetFlags TargetFlags
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}
	}
}
