using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000246 RID: 582
	public sealed class AutoResetEvent : EventWaitHandle
	{
		// Token: 0x06001CEC RID: 7404 RVA: 0x000AD894 File Offset: 0x000ABA94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1289054, RefRangeEnd = 1289056, XrefRangeStart = 1289040, XrefRangeEnd = 1289054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AutoResetEvent(bool initialState)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AutoResetEvent>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref initialState;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoResetEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001CED RID: 7405 RVA: 0x000AD8F1 File Offset: 0x000ABAF1
		// Note: this type is marked as 'beforefieldinit'.
		static AutoResetEvent()
		{
			Il2CppClassPointerStore<AutoResetEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "AutoResetEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AutoResetEvent>.NativeClassPtr);
			AutoResetEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoResetEvent>.NativeClassPtr, 100667779);
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x000AD92A File Offset: 0x000ABB2A
		public AutoResetEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001C7F RID: 7295
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;
	}
}
