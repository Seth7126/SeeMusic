using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000056 RID: 86
	public static class CConversions : Object
	{
		// Token: 0x0600044D RID: 1101 RVA: 0x0001CA8C File Offset: 0x0001AC8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970104, RefRangeEnd = 970105, XrefRangeStart = 970104, XrefRangeEnd = 970104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool FImpRefConv(CType typeSrc, CType typeDst)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDst);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CConversions.NativeMethodInfoPtr_FImpRefConv_Public_Static_Boolean_CType_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0001CAFC File Offset: 0x0001ACFC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 970139, RefRangeEnd = 970146, XrefRangeStart = 970105, XrefRangeEnd = 970139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool FExpRefConv(CType typeSrc, CType typeDst)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDst);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CConversions.NativeMethodInfoPtr_FExpRefConv_Public_Static_Boolean_CType_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0001CB6C File Offset: 0x0001AD6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970163, RefRangeEnd = 970164, XrefRangeStart = 970146, XrefRangeEnd = 970163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasGenericDelegateExplicitReferenceConversion(CType source, CType target)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CConversions.NativeMethodInfoPtr_HasGenericDelegateExplicitReferenceConversion_Public_Static_Boolean_CType_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0001CBDC File Offset: 0x0001ADDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970180, RefRangeEnd = 970181, XrefRangeStart = 970164, XrefRangeEnd = 970180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasGenericDelegateExplicitReferenceConversion(CType pSource, AggregateType pTarget)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pTarget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CConversions.NativeMethodInfoPtr_HasGenericDelegateExplicitReferenceConversion_Public_Static_Boolean_CType_AggregateType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0001CC4C File Offset: 0x0001AE4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 970181, XrefRangeEnd = 970183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool FWrappingConv(CType typeSrc, CType typeDst)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDst);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CConversions.NativeMethodInfoPtr_FWrappingConv_Public_Static_Boolean_CType_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0001CCBC File Offset: 0x0001AEBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 970183, XrefRangeEnd = 970185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool FUnwrappingConv(CType typeSrc, CType typeDst)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDst);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CConversions.NativeMethodInfoPtr_FUnwrappingConv_Public_Static_Boolean_CType_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0001CD2C File Offset: 0x0001AF2C
		// Note: this type is marked as 'beforefieldinit'.
		static CConversions()
		{
			Il2CppClassPointerStore<CConversions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "CConversions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CConversions>.NativeClassPtr);
			CConversions.NativeMethodInfoPtr_FImpRefConv_Public_Static_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CConversions>.NativeClassPtr, 100663925);
			CConversions.NativeMethodInfoPtr_FExpRefConv_Public_Static_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CConversions>.NativeClassPtr, 100663926);
			CConversions.NativeMethodInfoPtr_HasGenericDelegateExplicitReferenceConversion_Public_Static_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CConversions>.NativeClassPtr, 100663927);
			CConversions.NativeMethodInfoPtr_HasGenericDelegateExplicitReferenceConversion_Public_Static_Boolean_CType_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CConversions>.NativeClassPtr, 100663928);
			CConversions.NativeMethodInfoPtr_FWrappingConv_Public_Static_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CConversions>.NativeClassPtr, 100663929);
			CConversions.NativeMethodInfoPtr_FUnwrappingConv_Public_Static_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CConversions>.NativeClassPtr, 100663930);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x000020F4 File Offset: 0x000002F4
		public CConversions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004AD RID: 1197
		private static readonly IntPtr NativeMethodInfoPtr_FImpRefConv_Public_Static_Boolean_CType_CType_0;

		// Token: 0x040004AE RID: 1198
		private static readonly IntPtr NativeMethodInfoPtr_FExpRefConv_Public_Static_Boolean_CType_CType_0;

		// Token: 0x040004AF RID: 1199
		private static readonly IntPtr NativeMethodInfoPtr_HasGenericDelegateExplicitReferenceConversion_Public_Static_Boolean_CType_CType_0;

		// Token: 0x040004B0 RID: 1200
		private static readonly IntPtr NativeMethodInfoPtr_HasGenericDelegateExplicitReferenceConversion_Public_Static_Boolean_CType_AggregateType_0;

		// Token: 0x040004B1 RID: 1201
		private static readonly IntPtr NativeMethodInfoPtr_FWrappingConv_Public_Static_Boolean_CType_CType_0;

		// Token: 0x040004B2 RID: 1202
		private static readonly IntPtr NativeMethodInfoPtr_FUnwrappingConv_Public_Static_Boolean_CType_CType_0;
	}
}
