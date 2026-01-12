using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace Unity.Collections.LowLevel.Unsafe
{
	// Token: 0x02000A5D RID: 2653
	public static class BurstLike
	{
		// Token: 0x06003689 RID: 13961 RVA: 0x000AF37C File Offset: 0x000AD57C
		public static int NativeFunctionCall_Int_IntPtr_IntPtr(IntPtr function, IntPtr p0, IntPtr p1, out int error)
		{
			return BurstLike.NativeFunctionCall_Int_IntPtr_IntPtrDelegateField(function, p0, p1, out error);
		}

		// Token: 0x0600368B RID: 13963 RVA: 0x000AF3B8 File Offset: 0x000AD5B8
		public static IntPtr StaticDataGetOrCreate(int key, int sizeInBytes, out int error)
		{
			return BurstLike.StaticDataGetOrCreateDelegateField(key, sizeInBytes, out error);
		}

		// Token: 0x0400242B RID: 9259
		private static readonly BurstLike.NativeFunctionCall_Int_IntPtr_IntPtrDelegate NativeFunctionCall_Int_IntPtr_IntPtrDelegateField = IL2CPP.ResolveICall<BurstLike.NativeFunctionCall_Int_IntPtr_IntPtrDelegate>("Unity.Collections.LowLevel.Unsafe.BurstLike::NativeFunctionCall_Int_IntPtr_IntPtr");

		// Token: 0x0400242C RID: 9260
		private static readonly BurstLike.StaticDataGetOrCreateDelegate StaticDataGetOrCreateDelegateField = IL2CPP.ResolveICall<BurstLike.StaticDataGetOrCreateDelegate>("Unity.Collections.LowLevel.Unsafe.BurstLike::StaticDataGetOrCreate");

		// Token: 0x02000A5E RID: 2654
		// (Invoke) Token: 0x0600368D RID: 13965
		private delegate int NativeFunctionCall_Int_IntPtr_IntPtrDelegate(IntPtr function, IntPtr p0, IntPtr p1, [Out] IntPtr error);

		// Token: 0x02000A5F RID: 2655
		// (Invoke) Token: 0x0600368F RID: 13967
		private delegate IntPtr StaticDataGetOrCreateDelegate(int key, int sizeInBytes, [Out] IntPtr error);
	}
}
