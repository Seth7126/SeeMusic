using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000238 RID: 568
	[StructLayout(2)]
	public struct EventDebuggerLogExecuteDefaultAction
	{
		// Token: 0x06001C95 RID: 7317 RVA: 0x00087A7C File Offset: 0x00085C7C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventDebuggerLogExecuteDefaultAction(EventBase evt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDebuggerLogExecuteDefaultAction.NativeMethodInfoPtr__ctor_Public_Void_EventBase_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x00087AC8 File Offset: 0x00085CC8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDebuggerLogExecuteDefaultAction.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x00087AFC File Offset: 0x00085CFC
		// Note: this type is marked as 'beforefieldinit'.
		static EventDebuggerLogExecuteDefaultAction()
		{
			Il2CppClassPointerStore<EventDebuggerLogExecuteDefaultAction>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "EventDebuggerLogExecuteDefaultAction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventDebuggerLogExecuteDefaultAction>.NativeClassPtr);
			EventDebuggerLogExecuteDefaultAction.NativeMethodInfoPtr__ctor_Public_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDebuggerLogExecuteDefaultAction>.NativeClassPtr, 100666648);
			EventDebuggerLogExecuteDefaultAction.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDebuggerLogExecuteDefaultAction>.NativeClassPtr, 100666649);
		}

		// Token: 0x06001C98 RID: 7320 RVA: 0x00087B54 File Offset: 0x00085D54
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EventDebuggerLogExecuteDefaultAction>.NativeClassPtr, ref this));
		}

		// Token: 0x040013AD RID: 5037
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_EventBase_0;

		// Token: 0x040013AE RID: 5038
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;
	}
}
