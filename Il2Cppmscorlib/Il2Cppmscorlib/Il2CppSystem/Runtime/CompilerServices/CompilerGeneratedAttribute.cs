using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000567 RID: 1383
	[Serializable]
	public sealed class CompilerGeneratedAttribute : Attribute
	{
		// Token: 0x060042F0 RID: 17136 RVA: 0x0016A5A8 File Offset: 0x001687A8
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CompilerGeneratedAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CompilerGeneratedAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompilerGeneratedAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060042F1 RID: 17137 RVA: 0x0016A5F3 File Offset: 0x001687F3
		// Note: this type is marked as 'beforefieldinit'.
		static CompilerGeneratedAttribute()
		{
			Il2CppClassPointerStore<CompilerGeneratedAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "CompilerGeneratedAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CompilerGeneratedAttribute>.NativeClassPtr);
			CompilerGeneratedAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompilerGeneratedAttribute>.NativeClassPtr, 100672202);
		}

		// Token: 0x060042F2 RID: 17138 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public CompilerGeneratedAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003824 RID: 14372
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
