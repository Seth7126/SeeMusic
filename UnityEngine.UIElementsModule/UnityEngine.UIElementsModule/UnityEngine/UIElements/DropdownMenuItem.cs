using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000021 RID: 33
	public class DropdownMenuItem : Object
	{
		// Token: 0x0600017F RID: 383 RVA: 0x00008E48 File Offset: 0x00007048
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DropdownMenuItem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DropdownMenuItem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMenuItem.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00008E93 File Offset: 0x00007093
		// Note: this type is marked as 'beforefieldinit'.
		static DropdownMenuItem()
		{
			Il2CppClassPointerStore<DropdownMenuItem>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DropdownMenuItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DropdownMenuItem>.NativeClassPtr);
			DropdownMenuItem.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMenuItem>.NativeClassPtr, 100663466);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x000022B4 File Offset: 0x000004B4
		public DropdownMenuItem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000FD RID: 253
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
