using System;
using System.Runtime.InteropServices;
using Unity.Baselib.LowLevel;

namespace Unity.Baselib
{
	// Token: 0x02000A02 RID: 2562
	public struct ErrorState
	{
		// Token: 0x060035D6 RID: 13782 RVA: 0x000AEA10 File Offset: 0x000ACC10
		public void ThrowIfFailed()
		{
			bool flag = this.ErrorCode > Unity.Baselib.LowLevel.Binding.Baselib_ErrorCode.Success;
			if (flag)
			{
				throw new BaselibException(this);
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x060035D7 RID: 13783 RVA: 0x0000386C File Offset: 0x00001A6C
		public Unity.Baselib.LowLevel.Binding.Baselib_ErrorCode ErrorCode
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x060035D8 RID: 13784 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe Unity.Baselib.LowLevel.Binding.Baselib_ErrorState* NativeErrorStatePtr
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060035D9 RID: 13785 RVA: 0x0000386C File Offset: 0x00001A6C
		public string Explain([Optional] Unity.Baselib.LowLevel.Binding.Baselib_ErrorState_ExplainVerbosity verbosity)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04002360 RID: 9056
		public Unity.Baselib.LowLevel.Binding.Baselib_ErrorState nativeErrorState;
	}
}
