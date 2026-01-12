using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000251 RID: 593
	public sealed class ManualResetEvent : EventWaitHandle
	{
		// Token: 0x06001D03 RID: 7427 RVA: 0x000AE1A4 File Offset: 0x000AC3A4
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1289124, RefRangeEnd = 1289141, XrefRangeStart = 1289110, XrefRangeEnd = 1289124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ManualResetEvent(bool initialState)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ManualResetEvent>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref initialState;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D04 RID: 7428 RVA: 0x000AE201 File Offset: 0x000AC401
		// Note: this type is marked as 'beforefieldinit'.
		static ManualResetEvent()
		{
			Il2CppClassPointerStore<ManualResetEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "ManualResetEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ManualResetEvent>.NativeClassPtr);
			ManualResetEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEvent>.NativeClassPtr, 100667790);
		}

		// Token: 0x06001D05 RID: 7429 RVA: 0x000AD92A File Offset: 0x000ABB2A
		public ManualResetEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001C97 RID: 7319
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;
	}
}
