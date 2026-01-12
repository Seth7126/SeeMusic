using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Unity.Services.Core.Internal
{
	// Token: 0x02000012 RID: 18
	public class CircularDependencyException : ServicesInitializationException
	{
		// Token: 0x0600003B RID: 59 RVA: 0x00002E74 File Offset: 0x00001074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159488, XrefRangeEnd = 1159489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CircularDependencyException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CircularDependencyException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CircularDependencyException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002EBF File Offset: 0x000010BF
		// Note: this type is marked as 'beforefieldinit'.
		static CircularDependencyException()
		{
			Il2CppClassPointerStore<CircularDependencyException>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "CircularDependencyException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CircularDependencyException>.NativeClassPtr);
			CircularDependencyException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CircularDependencyException>.NativeClassPtr, 100663319);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002EF8 File Offset: 0x000010F8
		public CircularDependencyException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
