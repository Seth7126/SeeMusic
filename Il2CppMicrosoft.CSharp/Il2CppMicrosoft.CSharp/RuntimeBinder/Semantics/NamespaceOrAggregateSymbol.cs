using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000084 RID: 132
	public class NamespaceOrAggregateSymbol : ParentSymbol
	{
		// Token: 0x06000688 RID: 1672 RVA: 0x000287A4 File Offset: 0x000269A4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NamespaceOrAggregateSymbol()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NamespaceOrAggregateSymbol>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceOrAggregateSymbol.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x000287EF File Offset: 0x000269EF
		// Note: this type is marked as 'beforefieldinit'.
		static NamespaceOrAggregateSymbol()
		{
			Il2CppClassPointerStore<NamespaceOrAggregateSymbol>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "NamespaceOrAggregateSymbol");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NamespaceOrAggregateSymbol>.NativeClassPtr);
			NamespaceOrAggregateSymbol.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceOrAggregateSymbol>.NativeClassPtr, 100664196);
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00027708 File Offset: 0x00025908
		public NamespaceOrAggregateSymbol(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040007B5 RID: 1973
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
