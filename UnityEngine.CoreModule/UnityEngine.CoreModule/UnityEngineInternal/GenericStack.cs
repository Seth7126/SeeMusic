using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Collections;

namespace UnityEngineInternal
{
	// Token: 0x02000008 RID: 8
	public class GenericStack : Stack
	{
		// Token: 0x06000019 RID: 25 RVA: 0x000024FC File Offset: 0x000006FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 748463, RefRangeEnd = 748464, XrefRangeStart = 748462, XrefRangeEnd = 748463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GenericStack()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GenericStack>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericStack.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002547 File Offset: 0x00000747
		// Note: this type is marked as 'beforefieldinit'.
		static GenericStack()
		{
			Il2CppClassPointerStore<GenericStack>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngineInternal", "GenericStack");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GenericStack>.NativeClassPtr);
			GenericStack.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStack>.NativeClassPtr, 100663304);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002580 File Offset: 0x00000780
		public GenericStack(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
