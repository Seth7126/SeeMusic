using System;
using Il2CppSystem;

namespace JetBrains.Annotations
{
	// Token: 0x02000A69 RID: 2665
	public sealed class BaseTypeRequiredAttribute : Attribute
	{
		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06003696 RID: 13974 RVA: 0x0000386C File Offset: 0x00001A6C
		public Type BaseType
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}
	}
}
