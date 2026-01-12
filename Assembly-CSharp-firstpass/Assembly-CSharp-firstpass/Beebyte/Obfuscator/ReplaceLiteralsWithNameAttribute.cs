using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Beebyte.Obfuscator
{
	// Token: 0x020000B6 RID: 182
	public class ReplaceLiteralsWithNameAttribute : Attribute
	{
		// Token: 0x06000BEF RID: 3055 RVA: 0x000373D8 File Offset: 0x000355D8
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReplaceLiteralsWithNameAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReplaceLiteralsWithNameAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReplaceLiteralsWithNameAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x00037423 File Offset: 0x00035623
		// Note: this type is marked as 'beforefieldinit'.
		static ReplaceLiteralsWithNameAttribute()
		{
			Il2CppClassPointerStore<ReplaceLiteralsWithNameAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Beebyte.Obfuscator", "ReplaceLiteralsWithNameAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReplaceLiteralsWithNameAttribute>.NativeClassPtr);
			ReplaceLiteralsWithNameAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReplaceLiteralsWithNameAttribute>.NativeClassPtr, 100664506);
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0003717C File Offset: 0x0003537C
		public ReplaceLiteralsWithNameAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000858 RID: 2136
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
