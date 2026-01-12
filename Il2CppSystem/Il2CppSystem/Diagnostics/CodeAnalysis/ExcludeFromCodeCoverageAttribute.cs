using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics.CodeAnalysis
{
	// Token: 0x02000134 RID: 308
	public sealed class ExcludeFromCodeCoverageAttribute : Attribute
	{
		// Token: 0x0600123C RID: 4668 RVA: 0x0005E3A4 File Offset: 0x0005C5A4
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExcludeFromCodeCoverageAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExcludeFromCodeCoverageAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExcludeFromCodeCoverageAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600123D RID: 4669 RVA: 0x0005E3EF File Offset: 0x0005C5EF
		// Note: this type is marked as 'beforefieldinit'.
		static ExcludeFromCodeCoverageAttribute()
		{
			Il2CppClassPointerStore<ExcludeFromCodeCoverageAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics.CodeAnalysis", "ExcludeFromCodeCoverageAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExcludeFromCodeCoverageAttribute>.NativeClassPtr);
			ExcludeFromCodeCoverageAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExcludeFromCodeCoverageAttribute>.NativeClassPtr, 100665623);
		}

		// Token: 0x0600123E RID: 4670 RVA: 0x00003353 File Offset: 0x00001553
		public ExcludeFromCodeCoverageAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000E66 RID: 3686
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
