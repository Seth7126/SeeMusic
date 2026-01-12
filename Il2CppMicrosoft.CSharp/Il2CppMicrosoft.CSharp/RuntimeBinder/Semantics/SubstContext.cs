using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200007C RID: 124
	public sealed class SubstContext : Object
	{
		// Token: 0x060005A2 RID: 1442 RVA: 0x000244A0 File Offset: 0x000226A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 972183, XrefRangeEnd = 972191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SubstContext(TypeArray typeArgsCls, TypeArray typeArgsMeth, bool denormMeth)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SubstContext>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeArgsCls);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsMeth);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denormMeth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubstContext.NativeMethodInfoPtr__ctor_Public_Void_TypeArray_TypeArray_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x00024530 File Offset: 0x00022730
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972200, RefRangeEnd = 972201, XrefRangeStart = 972191, XrefRangeEnd = 972200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SubstContext(AggregateType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SubstContext>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubstContext.NativeMethodInfoPtr__ctor_Public_Void_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00024594 File Offset: 0x00022794
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 972210, RefRangeEnd = 972212, XrefRangeStart = 972201, XrefRangeEnd = 972210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SubstContext(AggregateType type, TypeArray typeArgsMeth)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SubstContext>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsMeth);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubstContext.NativeMethodInfoPtr__ctor_Public_Void_AggregateType_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00024610 File Offset: 0x00022810
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 972212, XrefRangeEnd = 972221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SubstContext(AggregateType type, TypeArray typeArgsMeth, bool denormMeth)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SubstContext>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsMeth);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denormMeth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubstContext.NativeMethodInfoPtr__ctor_Private_Void_AggregateType_TypeArray_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x000246A0 File Offset: 0x000228A0
		public unsafe bool IsNop
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 972221, RefRangeEnd = 972223, XrefRangeStart = 972221, XrefRangeEnd = 972221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubstContext.NativeMethodInfoPtr_get_IsNop_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x000246F0 File Offset: 0x000228F0
		// Note: this type is marked as 'beforefieldinit'.
		static SubstContext()
		{
			Il2CppClassPointerStore<SubstContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "SubstContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SubstContext>.NativeClassPtr);
			SubstContext.NativeFieldInfoPtr_ClassTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubstContext>.NativeClassPtr, "ClassTypes");
			SubstContext.NativeFieldInfoPtr_MethodTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubstContext>.NativeClassPtr, "MethodTypes");
			SubstContext.NativeFieldInfoPtr_DenormMeth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubstContext>.NativeClassPtr, "DenormMeth");
			SubstContext.NativeMethodInfoPtr__ctor_Public_Void_TypeArray_TypeArray_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubstContext>.NativeClassPtr, 100664098);
			SubstContext.NativeMethodInfoPtr__ctor_Public_Void_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubstContext>.NativeClassPtr, 100664099);
			SubstContext.NativeMethodInfoPtr__ctor_Public_Void_AggregateType_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubstContext>.NativeClassPtr, 100664100);
			SubstContext.NativeMethodInfoPtr__ctor_Private_Void_AggregateType_TypeArray_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubstContext>.NativeClassPtr, 100664101);
			SubstContext.NativeMethodInfoPtr_get_IsNop_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubstContext>.NativeClassPtr, 100664102);
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x000020F4 File Offset: 0x000002F4
		public SubstContext(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x000247C0 File Offset: 0x000229C0
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x000247F4 File Offset: 0x000229F4
		public unsafe Il2CppReferenceArray<CType> ClassTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubstContext.NativeFieldInfoPtr_ClassTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubstContext.NativeFieldInfoPtr_ClassTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x0002481C File Offset: 0x00022A1C
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x00024850 File Offset: 0x00022A50
		public unsafe Il2CppReferenceArray<CType> MethodTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubstContext.NativeFieldInfoPtr_MethodTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubstContext.NativeFieldInfoPtr_MethodTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x00024878 File Offset: 0x00022A78
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x000248A0 File Offset: 0x00022AA0
		public unsafe bool DenormMeth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubstContext.NativeFieldInfoPtr_DenormMeth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubstContext.NativeFieldInfoPtr_DenormMeth)) = value;
			}
		}

		// Token: 0x04000719 RID: 1817
		private static readonly IntPtr NativeFieldInfoPtr_ClassTypes;

		// Token: 0x0400071A RID: 1818
		private static readonly IntPtr NativeFieldInfoPtr_MethodTypes;

		// Token: 0x0400071B RID: 1819
		private static readonly IntPtr NativeFieldInfoPtr_DenormMeth;

		// Token: 0x0400071C RID: 1820
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TypeArray_TypeArray_Boolean_0;

		// Token: 0x0400071D RID: 1821
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AggregateType_0;

		// Token: 0x0400071E RID: 1822
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AggregateType_TypeArray_0;

		// Token: 0x0400071F RID: 1823
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_AggregateType_TypeArray_Boolean_0;

		// Token: 0x04000720 RID: 1824
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNop_Public_get_Boolean_0;
	}
}
