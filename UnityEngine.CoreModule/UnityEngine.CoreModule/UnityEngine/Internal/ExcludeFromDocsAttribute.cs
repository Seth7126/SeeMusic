using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Internal
{
	// Token: 0x02000804 RID: 2052
	[Serializable]
	public class ExcludeFromDocsAttribute : Attribute
	{
		// Token: 0x060029E7 RID: 10727 RVA: 0x00085390 File Offset: 0x00083590
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExcludeFromDocsAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExcludeFromDocsAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExcludeFromDocsAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060029E8 RID: 10728 RVA: 0x000853DB File Offset: 0x000835DB
		// Note: this type is marked as 'beforefieldinit'.
		static ExcludeFromDocsAttribute()
		{
			Il2CppClassPointerStore<ExcludeFromDocsAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Internal", "ExcludeFromDocsAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExcludeFromDocsAttribute>.NativeClassPtr);
			ExcludeFromDocsAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExcludeFromDocsAttribute>.NativeClassPtr, 100666337);
		}

		// Token: 0x060029E9 RID: 10729 RVA: 0x000020D4 File Offset: 0x000002D4
		public ExcludeFromDocsAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400188D RID: 6285
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
