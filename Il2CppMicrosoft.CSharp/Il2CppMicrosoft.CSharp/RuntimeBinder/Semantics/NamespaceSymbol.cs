using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000085 RID: 133
	public sealed class NamespaceSymbol : NamespaceOrAggregateSymbol
	{
		// Token: 0x0600068B RID: 1675 RVA: 0x00028828 File Offset: 0x00026A28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 972449, XrefRangeEnd = 972458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NamespaceSymbol GetRootNamespaceSymbol()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceSymbol.NativeMethodInfoPtr_GetRootNamespaceSymbol_Private_Static_NamespaceSymbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NamespaceSymbol>(intPtr3) : null;
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00028870 File Offset: 0x00026A70
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NamespaceSymbol()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NamespaceSymbol>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceSymbol.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x000288BC File Offset: 0x00026ABC
		// Note: this type is marked as 'beforefieldinit'.
		static NamespaceSymbol()
		{
			Il2CppClassPointerStore<NamespaceSymbol>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "NamespaceSymbol");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NamespaceSymbol>.NativeClassPtr);
			NamespaceSymbol.NativeFieldInfoPtr_Root = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamespaceSymbol>.NativeClassPtr, "Root");
			NamespaceSymbol.NativeMethodInfoPtr_GetRootNamespaceSymbol_Private_Static_NamespaceSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceSymbol>.NativeClassPtr, 100664197);
			NamespaceSymbol.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceSymbol>.NativeClassPtr, 100664198);
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x00025CD8 File Offset: 0x00023ED8
		public NamespaceSymbol(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x00028928 File Offset: 0x00026B28
		// (set) Token: 0x06000690 RID: 1680 RVA: 0x00028953 File Offset: 0x00026B53
		public unsafe static NamespaceSymbol Root
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NamespaceSymbol.NativeFieldInfoPtr_Root, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NamespaceSymbol>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NamespaceSymbol.NativeFieldInfoPtr_Root, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007B6 RID: 1974
		private static readonly IntPtr NativeFieldInfoPtr_Root;

		// Token: 0x040007B7 RID: 1975
		private static readonly IntPtr NativeMethodInfoPtr_GetRootNamespaceSymbol_Private_Static_NamespaceSymbol_0;

		// Token: 0x040007B8 RID: 1976
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
