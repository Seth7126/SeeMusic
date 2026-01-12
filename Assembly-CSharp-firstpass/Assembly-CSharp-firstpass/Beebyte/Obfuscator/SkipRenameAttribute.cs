using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Beebyte.Obfuscator
{
	// Token: 0x020000B8 RID: 184
	public class SkipRenameAttribute : Attribute
	{
		// Token: 0x06000BF5 RID: 3061 RVA: 0x000374E0 File Offset: 0x000356E0
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SkipRenameAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SkipRenameAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkipRenameAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x0003752B File Offset: 0x0003572B
		// Note: this type is marked as 'beforefieldinit'.
		static SkipRenameAttribute()
		{
			Il2CppClassPointerStore<SkipRenameAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Beebyte.Obfuscator", "SkipRenameAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SkipRenameAttribute>.NativeClassPtr);
			SkipRenameAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkipRenameAttribute>.NativeClassPtr, 100664508);
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x0003717C File Offset: 0x0003537C
		public SkipRenameAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400085A RID: 2138
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
