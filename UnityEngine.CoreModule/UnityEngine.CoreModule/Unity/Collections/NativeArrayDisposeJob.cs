using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Collections
{
	// Token: 0x02000077 RID: 119
	[StructLayout(2)]
	public struct NativeArrayDisposeJob
	{
		// Token: 0x06000251 RID: 593 RVA: 0x00008D1C File Offset: 0x00006F1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 749086, RefRangeEnd = 749087, XrefRangeStart = 749086, XrefRangeEnd = 749087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Execute()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeArrayDisposeJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00008D50 File Offset: 0x00006F50
		// Note: this type is marked as 'beforefieldinit'.
		static NativeArrayDisposeJob()
		{
			Il2CppClassPointerStore<NativeArrayDisposeJob>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Collections", "NativeArrayDisposeJob");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeArrayDisposeJob>.NativeClassPtr);
			NativeArrayDisposeJob.NativeFieldInfoPtr_Data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeArrayDisposeJob>.NativeClassPtr, "Data");
			NativeArrayDisposeJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeArrayDisposeJob>.NativeClassPtr, 100663434);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00008DA8 File Offset: 0x00006FA8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArrayDisposeJob>.NativeClassPtr, ref this));
		}

		// Token: 0x04000189 RID: 393
		private static readonly IntPtr NativeFieldInfoPtr_Data;

		// Token: 0x0400018A RID: 394
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400018B RID: 395
		[FieldOffset(0)]
		public NativeArrayDispose Data;
	}
}
