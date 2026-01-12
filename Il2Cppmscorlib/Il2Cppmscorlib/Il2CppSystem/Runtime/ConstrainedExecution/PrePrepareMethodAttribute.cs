using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.ConstrainedExecution
{
	// Token: 0x0200055D RID: 1373
	public sealed class PrePrepareMethodAttribute : Attribute
	{
		// Token: 0x060042BE RID: 17086 RVA: 0x001698CC File Offset: 0x00167ACC
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PrePrepareMethodAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrePrepareMethodAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrePrepareMethodAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060042BF RID: 17087 RVA: 0x00169917 File Offset: 0x00167B17
		// Note: this type is marked as 'beforefieldinit'.
		static PrePrepareMethodAttribute()
		{
			Il2CppClassPointerStore<PrePrepareMethodAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.ConstrainedExecution", "PrePrepareMethodAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PrePrepareMethodAttribute>.NativeClassPtr);
			PrePrepareMethodAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrePrepareMethodAttribute>.NativeClassPtr, 100672188);
		}

		// Token: 0x060042C0 RID: 17088 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public PrePrepareMethodAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400380C RID: 14348
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
