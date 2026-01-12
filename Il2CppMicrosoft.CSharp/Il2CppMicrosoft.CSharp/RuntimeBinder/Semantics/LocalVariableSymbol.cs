using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000081 RID: 129
	public sealed class LocalVariableSymbol : VariableSymbol
	{
		// Token: 0x06000627 RID: 1575 RVA: 0x00026BA4 File Offset: 0x00024DA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetType(CType pType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalVariableSymbol.NativeMethodInfoPtr_SetType_Public_Void_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00026C00 File Offset: 0x00024E00
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe CType GetIl2CppType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalVariableSymbol.NativeMethodInfoPtr_GetIl2CppType_Public_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00026C58 File Offset: 0x00024E58
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalVariableSymbol()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LocalVariableSymbol>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalVariableSymbol.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00026CA4 File Offset: 0x00024EA4
		// Note: this type is marked as 'beforefieldinit'.
		static LocalVariableSymbol()
		{
			Il2CppClassPointerStore<LocalVariableSymbol>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "LocalVariableSymbol");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LocalVariableSymbol>.NativeClassPtr);
			LocalVariableSymbol.NativeFieldInfoPtr_wrap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalVariableSymbol>.NativeClassPtr, "wrap");
			LocalVariableSymbol.NativeMethodInfoPtr_SetType_Public_Void_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalVariableSymbol>.NativeClassPtr, 100664157);
			LocalVariableSymbol.NativeMethodInfoPtr_GetIl2CppType_Public_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalVariableSymbol>.NativeClassPtr, 100664158);
			LocalVariableSymbol.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalVariableSymbol>.NativeClassPtr, 100664159);
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x000269C8 File Offset: 0x00024BC8
		public LocalVariableSymbol(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x00026D24 File Offset: 0x00024F24
		// (set) Token: 0x0600062D RID: 1581 RVA: 0x00026D58 File Offset: 0x00024F58
		public unsafe ExprWrap wrap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariableSymbol.NativeFieldInfoPtr_wrap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExprWrap>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariableSymbol.NativeFieldInfoPtr_wrap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000774 RID: 1908
		private static readonly IntPtr NativeFieldInfoPtr_wrap;

		// Token: 0x04000775 RID: 1909
		private static readonly IntPtr NativeMethodInfoPtr_SetType_Public_Void_CType_0;

		// Token: 0x04000776 RID: 1910
		private static readonly IntPtr NativeMethodInfoPtr_GetIl2CppType_Public_CType_0;

		// Token: 0x04000777 RID: 1911
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
