using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x0200015B RID: 347
	public sealed class ReloadGroupAttribute : Attribute
	{
		// Token: 0x0600110A RID: 4362 RVA: 0x00053A44 File Offset: 0x00051C44
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReloadGroupAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReloadGroupAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReloadGroupAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x00053A8F File Offset: 0x00051C8F
		// Note: this type is marked as 'beforefieldinit'.
		static ReloadGroupAttribute()
		{
			Il2CppClassPointerStore<ReloadGroupAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "ReloadGroupAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReloadGroupAttribute>.NativeClassPtr);
			ReloadGroupAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReloadGroupAttribute>.NativeClassPtr, 100665129);
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x000020D4 File Offset: 0x000002D4
		public ReloadGroupAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000CA5 RID: 3237
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
