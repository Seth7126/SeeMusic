using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Services.Core.Threading.Internal
{
	// Token: 0x02000002 RID: 2
	public class UnityThreadUtilsInternal : Object
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityThreadUtilsInternal()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityThreadUtilsInternal>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityThreadUtilsInternal.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000209B File Offset: 0x0000029B
		// Note: this type is marked as 'beforefieldinit'.
		static UnityThreadUtilsInternal()
		{
			Il2CppClassPointerStore<UnityThreadUtilsInternal>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Threading.dll", "Unity.Services.Core.Threading.Internal", "UnityThreadUtilsInternal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityThreadUtilsInternal>.NativeClassPtr);
			UnityThreadUtilsInternal.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityThreadUtilsInternal>.NativeClassPtr, 100663297);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020D4 File Offset: 0x000002D4
		public UnityThreadUtilsInternal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
