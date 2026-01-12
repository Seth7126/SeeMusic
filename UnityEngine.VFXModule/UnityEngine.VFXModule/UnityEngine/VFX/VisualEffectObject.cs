using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.VFX
{
	// Token: 0x0200003A RID: 58
	public class VisualEffectObject : Object
	{
		// Token: 0x0600011C RID: 284 RVA: 0x00004D44 File Offset: 0x00002F44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174539, XrefRangeEnd = 1174543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualEffectObject()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualEffectObject>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffectObject.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00004D8F File Offset: 0x00002F8F
		// Note: this type is marked as 'beforefieldinit'.
		static VisualEffectObject()
		{
			Il2CppClassPointerStore<VisualEffectObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.VFXModule.dll", "UnityEngine.VFX", "VisualEffectObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualEffectObject>.NativeClassPtr);
			VisualEffectObject.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffectObject>.NativeClassPtr, 100663361);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00004DC8 File Offset: 0x00002FC8
		public VisualEffectObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
