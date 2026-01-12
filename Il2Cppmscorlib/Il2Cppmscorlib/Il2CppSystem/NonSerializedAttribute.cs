using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000129 RID: 297
	public sealed class NonSerializedAttribute : Attribute
	{
		// Token: 0x06000EEA RID: 3818 RVA: 0x000598CC File Offset: 0x00057ACC
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NonSerializedAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NonSerializedAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NonSerializedAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x00059917 File Offset: 0x00057B17
		// Note: this type is marked as 'beforefieldinit'.
		static NonSerializedAttribute()
		{
			Il2CppClassPointerStore<NonSerializedAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "NonSerializedAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NonSerializedAttribute>.NativeClassPtr);
			NonSerializedAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NonSerializedAttribute>.NativeClassPtr, 100665583);
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public NonSerializedAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000DD3 RID: 3539
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
