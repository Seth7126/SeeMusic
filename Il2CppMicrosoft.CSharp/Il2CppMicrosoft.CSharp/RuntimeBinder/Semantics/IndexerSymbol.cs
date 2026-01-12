using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000080 RID: 128
	public sealed class IndexerSymbol : PropertySymbol
	{
		// Token: 0x06000624 RID: 1572 RVA: 0x00026B14 File Offset: 0x00024D14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 972331, XrefRangeEnd = 972332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IndexerSymbol()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IndexerSymbol>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexerSymbol.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00026B5F File Offset: 0x00024D5F
		// Note: this type is marked as 'beforefieldinit'.
		static IndexerSymbol()
		{
			Il2CppClassPointerStore<IndexerSymbol>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "IndexerSymbol");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IndexerSymbol>.NativeClassPtr);
			IndexerSymbol.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexerSymbol>.NativeClassPtr, 100664156);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00026B98 File Offset: 0x00024D98
		public IndexerSymbol(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000773 RID: 1907
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
