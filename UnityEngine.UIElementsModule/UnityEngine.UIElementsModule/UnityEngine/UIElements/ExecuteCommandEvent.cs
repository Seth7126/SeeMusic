using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001CD RID: 461
	public class ExecuteCommandEvent : CommandEventBase<ExecuteCommandEvent>
	{
		// Token: 0x060018A9 RID: 6313 RVA: 0x00074B18 File Offset: 0x00072D18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648907, XrefRangeEnd = 648910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExecuteCommandEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExecuteCommandEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteCommandEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x00074B63 File Offset: 0x00072D63
		// Note: this type is marked as 'beforefieldinit'.
		static ExecuteCommandEvent()
		{
			Il2CppClassPointerStore<ExecuteCommandEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ExecuteCommandEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExecuteCommandEvent>.NativeClassPtr);
			ExecuteCommandEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteCommandEvent>.NativeClassPtr, 100666090);
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x00074B9C File Offset: 0x00072D9C
		public ExecuteCommandEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040010CE RID: 4302
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
