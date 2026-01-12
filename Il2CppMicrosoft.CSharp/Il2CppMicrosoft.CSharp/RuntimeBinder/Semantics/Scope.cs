using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000088 RID: 136
	public sealed class Scope : ParentSymbol
	{
		// Token: 0x060006AC RID: 1708 RVA: 0x000290E8 File Offset: 0x000272E8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Scope()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Scope>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scope.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00029133 File Offset: 0x00027333
		// Note: this type is marked as 'beforefieldinit'.
		static Scope()
		{
			Il2CppClassPointerStore<Scope>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "Scope");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Scope>.NativeClassPtr);
			Scope.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scope>.NativeClassPtr, 100664211);
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00027708 File Offset: 0x00025908
		public Scope(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040007CA RID: 1994
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
