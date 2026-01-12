using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x02000535 RID: 1333
	public sealed class ComImportAttribute : Attribute
	{
		// Token: 0x0600418D RID: 16781 RVA: 0x00163D5C File Offset: 0x00161F5C
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComImportAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ComImportAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComImportAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600418E RID: 16782 RVA: 0x00163DA7 File Offset: 0x00161FA7
		// Note: this type is marked as 'beforefieldinit'.
		static ComImportAttribute()
		{
			Il2CppClassPointerStore<ComImportAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "ComImportAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComImportAttribute>.NativeClassPtr);
			ComImportAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComImportAttribute>.NativeClassPtr, 100672037);
		}

		// Token: 0x0600418F RID: 16783 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public ComImportAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400372C RID: 14124
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
