using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Collections
{
	// Token: 0x02000076 RID: 118
	[StructLayout(2)]
	public struct NativeArrayDispose
	{
		// Token: 0x0600024E RID: 590 RVA: 0x00008C68 File Offset: 0x00006E68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 749086, RefRangeEnd = 749087, XrefRangeStart = 749084, XrefRangeEnd = 749086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeArrayDispose.NativeMethodInfoPtr_Dispose_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00008C9C File Offset: 0x00006E9C
		// Note: this type is marked as 'beforefieldinit'.
		static NativeArrayDispose()
		{
			Il2CppClassPointerStore<NativeArrayDispose>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Collections", "NativeArrayDispose");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeArrayDispose>.NativeClassPtr);
			NativeArrayDispose.NativeFieldInfoPtr_m_Buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeArrayDispose>.NativeClassPtr, "m_Buffer");
			NativeArrayDispose.NativeFieldInfoPtr_m_AllocatorLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeArrayDispose>.NativeClassPtr, "m_AllocatorLabel");
			NativeArrayDispose.NativeMethodInfoPtr_Dispose_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeArrayDispose>.NativeClassPtr, 100663433);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00008D08 File Offset: 0x00006F08
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArrayDispose>.NativeClassPtr, ref this));
		}

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeFieldInfoPtr_m_Buffer;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeFieldInfoPtr_m_AllocatorLabel;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Void_0;

		// Token: 0x04000187 RID: 391
		[FieldOffset(0)]
		public IntPtr m_Buffer;

		// Token: 0x04000188 RID: 392
		[FieldOffset(8)]
		public Allocator m_AllocatorLabel;
	}
}
