using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000557 RID: 1367
	public class ExcludeFromPresetAttribute : Attribute
	{
		// Token: 0x06001C81 RID: 7297 RVA: 0x00059F70 File Offset: 0x00058170
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExcludeFromPresetAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExcludeFromPresetAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExcludeFromPresetAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C82 RID: 7298 RVA: 0x00059FBB File Offset: 0x000581BB
		// Note: this type is marked as 'beforefieldinit'.
		static ExcludeFromPresetAttribute()
		{
			Il2CppClassPointerStore<ExcludeFromPresetAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "ExcludeFromPresetAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExcludeFromPresetAttribute>.NativeClassPtr);
			ExcludeFromPresetAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExcludeFromPresetAttribute>.NativeClassPtr, 100665338);
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x000020D4 File Offset: 0x000002D4
		public ExcludeFromPresetAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040011D8 RID: 4568
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
