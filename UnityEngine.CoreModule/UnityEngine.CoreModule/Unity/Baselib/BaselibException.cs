using System;
using Unity.Baselib.LowLevel;

namespace Unity.Baselib
{
	// Token: 0x02000A03 RID: 2563
	public class BaselibException : Exception
	{
		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x060035DA RID: 13786 RVA: 0x0000386C File Offset: 0x00001A6C
		public Unity.Baselib.LowLevel.Binding.Baselib_ErrorCode ErrorCode
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}
	}
}
