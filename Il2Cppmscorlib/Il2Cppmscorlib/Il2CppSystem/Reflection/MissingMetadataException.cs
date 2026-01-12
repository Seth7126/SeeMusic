using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x0200061C RID: 1564
	public sealed class MissingMetadataException : TypeAccessException
	{
		// Token: 0x060048B0 RID: 18608 RVA: 0x00188908 File Offset: 0x00186B08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1342381, RefRangeEnd = 1342382, XrefRangeStart = 1342380, XrefRangeEnd = 1342381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MissingMetadataException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MissingMetadataException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MissingMetadataException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060048B1 RID: 18609 RVA: 0x00188953 File Offset: 0x00186B53
		// Note: this type is marked as 'beforefieldinit'.
		static MissingMetadataException()
		{
			Il2CppClassPointerStore<MissingMetadataException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "MissingMetadataException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MissingMetadataException>.NativeClassPtr);
			MissingMetadataException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MissingMetadataException>.NativeClassPtr, 100673000);
		}

		// Token: 0x060048B2 RID: 18610 RVA: 0x0018898C File Offset: 0x00186B8C
		public MissingMetadataException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003CDD RID: 15581
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
