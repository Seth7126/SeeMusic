using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000CD RID: 205
	public sealed class TypeParameterType : CType
	{
		// Token: 0x06000A60 RID: 2656 RVA: 0x0003DE8C File Offset: 0x0003C08C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975485, XrefRangeEnd = 975489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeParameterType(TypeParameterSymbol symbol)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(symbol);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterType.NativeMethodInfoPtr__ctor_Public_Void_TypeParameterSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000A61 RID: 2657 RVA: 0x0003DEF0 File Offset: 0x0003C0F0
		public unsafe TypeParameterSymbol Symbol
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterType.NativeMethodInfoPtr_get_Symbol_Public_get_TypeParameterSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeParameterSymbol>(intPtr3) : null;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x0003DF48 File Offset: 0x0003C148
		public unsafe ParentSymbol OwningSymbol
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 503573, RefRangeEnd = 503575, XrefRangeStart = 503573, XrefRangeEnd = 503575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterType.NativeMethodInfoPtr_get_OwningSymbol_Public_get_ParentSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParentSymbol>(intPtr3) : null;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x0003DFA0 File Offset: 0x0003C1A0
		public unsafe Name Name
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterType.NativeMethodInfoPtr_get_Name_Public_get_Name_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Name>(intPtr3) : null;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x0003DFF8 File Offset: 0x0003C1F8
		public unsafe bool Covariant
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 975489, RefRangeEnd = 975495, XrefRangeStart = 975489, XrefRangeEnd = 975489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterType.NativeMethodInfoPtr_get_Covariant_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x0003E048 File Offset: 0x0003C248
		public unsafe bool Invariant
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 975495, RefRangeEnd = 975497, XrefRangeStart = 975495, XrefRangeEnd = 975495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterType.NativeMethodInfoPtr_get_Invariant_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x0003E098 File Offset: 0x0003C298
		public unsafe bool Contravariant
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 975497, RefRangeEnd = 975503, XrefRangeStart = 975497, XrefRangeEnd = 975497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterType.NativeMethodInfoPtr_get_Contravariant_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000A67 RID: 2663 RVA: 0x0003E0E8 File Offset: 0x0003C2E8
		public unsafe override bool IsValueType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterType.NativeMethodInfoPtr_get_IsValueType_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x0003E138 File Offset: 0x0003C338
		public unsafe override bool IsReferenceType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterType.NativeMethodInfoPtr_get_IsReferenceType_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x0003E188 File Offset: 0x0003C388
		public unsafe override bool IsNonNullableValueType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterType.NativeMethodInfoPtr_get_IsNonNullableValueType_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x0003E1D8 File Offset: 0x0003C3D8
		public unsafe bool HasNewConstraint
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterType.NativeMethodInfoPtr_get_HasNewConstraint_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x0003E228 File Offset: 0x0003C428
		public unsafe bool HasRefConstraint
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterType.NativeMethodInfoPtr_get_HasRefConstraint_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x0003E278 File Offset: 0x0003C478
		public unsafe bool HasValConstraint
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterType.NativeMethodInfoPtr_get_HasValConstraint_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x0003E2C8 File Offset: 0x0003C4C8
		public unsafe bool IsMethodTypeParameter
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 975503, RefRangeEnd = 975509, XrefRangeStart = 975503, XrefRangeEnd = 975503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterType.NativeMethodInfoPtr_get_IsMethodTypeParameter_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x0003E318 File Offset: 0x0003C518
		public unsafe int IndexInOwnParameters
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterType.NativeMethodInfoPtr_get_IndexInOwnParameters_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x0003E368 File Offset: 0x0003C568
		public unsafe int IndexInTotalParameters
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 975509, RefRangeEnd = 975525, XrefRangeStart = 975509, XrefRangeEnd = 975509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterType.NativeMethodInfoPtr_get_IndexInTotalParameters_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x0003E3B8 File Offset: 0x0003C5B8
		public unsafe TypeArray Bounds
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 975525, RefRangeEnd = 975526, XrefRangeStart = 975525, XrefRangeEnd = 975525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterType.NativeMethodInfoPtr_get_Bounds_Public_get_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000A71 RID: 2673 RVA: 0x0003E410 File Offset: 0x0003C610
		public unsafe override Type AssociatedSystemType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975526, XrefRangeEnd = 975533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterType.NativeMethodInfoPtr_get_AssociatedSystemType_Public_Virtual_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x0003E468 File Offset: 0x0003C668
		public unsafe override EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique FundamentalType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterType.NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x0003E4B8 File Offset: 0x0003C6B8
		// Note: this type is marked as 'beforefieldinit'.
		static TypeParameterType()
		{
			Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "TypeParameterType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr);
			TypeParameterType.NativeFieldInfoPtr_field_Private_TypeParameterSymbol_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, "<Symbol>k__BackingField");
			TypeParameterType.NativeMethodInfoPtr__ctor_Public_Void_TypeParameterSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, 100664769);
			TypeParameterType.NativeMethodInfoPtr_get_Symbol_Public_get_TypeParameterSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, 100664770);
			TypeParameterType.NativeMethodInfoPtr_get_OwningSymbol_Public_get_ParentSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, 100664771);
			TypeParameterType.NativeMethodInfoPtr_get_Name_Public_get_Name_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, 100664772);
			TypeParameterType.NativeMethodInfoPtr_get_Covariant_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, 100664773);
			TypeParameterType.NativeMethodInfoPtr_get_Invariant_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, 100664774);
			TypeParameterType.NativeMethodInfoPtr_get_Contravariant_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, 100664775);
			TypeParameterType.NativeMethodInfoPtr_get_IsValueType_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, 100664776);
			TypeParameterType.NativeMethodInfoPtr_get_IsReferenceType_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, 100664777);
			TypeParameterType.NativeMethodInfoPtr_get_IsNonNullableValueType_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, 100664778);
			TypeParameterType.NativeMethodInfoPtr_get_HasNewConstraint_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, 100664779);
			TypeParameterType.NativeMethodInfoPtr_get_HasRefConstraint_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, 100664780);
			TypeParameterType.NativeMethodInfoPtr_get_HasValConstraint_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, 100664781);
			TypeParameterType.NativeMethodInfoPtr_get_IsMethodTypeParameter_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, 100664782);
			TypeParameterType.NativeMethodInfoPtr_get_IndexInOwnParameters_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, 100664783);
			TypeParameterType.NativeMethodInfoPtr_get_IndexInTotalParameters_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, 100664784);
			TypeParameterType.NativeMethodInfoPtr_get_Bounds_Public_get_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, 100664785);
			TypeParameterType.NativeMethodInfoPtr_get_AssociatedSystemType_Public_Virtual_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, 100664786);
			TypeParameterType.NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterType>.NativeClassPtr, 100664787);
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x00038470 File Offset: 0x00036670
		public TypeParameterType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000A75 RID: 2677 RVA: 0x0003E678 File Offset: 0x0003C878
		// (set) Token: 0x06000A76 RID: 2678 RVA: 0x0003E6AC File Offset: 0x0003C8AC
		public unsafe TypeParameterSymbol field_Private_TypeParameterSymbol_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeParameterType.NativeFieldInfoPtr_field_Private_TypeParameterSymbol_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeParameterSymbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeParameterType.NativeFieldInfoPtr_field_Private_TypeParameterSymbol_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000AB0 RID: 2736
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TypeParameterSymbol_0;

		// Token: 0x04000AB1 RID: 2737
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TypeParameterSymbol_0;

		// Token: 0x04000AB2 RID: 2738
		private static readonly IntPtr NativeMethodInfoPtr_get_Symbol_Public_get_TypeParameterSymbol_0;

		// Token: 0x04000AB3 RID: 2739
		private static readonly IntPtr NativeMethodInfoPtr_get_OwningSymbol_Public_get_ParentSymbol_0;

		// Token: 0x04000AB4 RID: 2740
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_Name_0;

		// Token: 0x04000AB5 RID: 2741
		private static readonly IntPtr NativeMethodInfoPtr_get_Covariant_Public_get_Boolean_0;

		// Token: 0x04000AB6 RID: 2742
		private static readonly IntPtr NativeMethodInfoPtr_get_Invariant_Public_get_Boolean_0;

		// Token: 0x04000AB7 RID: 2743
		private static readonly IntPtr NativeMethodInfoPtr_get_Contravariant_Public_get_Boolean_0;

		// Token: 0x04000AB8 RID: 2744
		private static readonly IntPtr NativeMethodInfoPtr_get_IsValueType_Public_Virtual_get_Boolean_0;

		// Token: 0x04000AB9 RID: 2745
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReferenceType_Public_Virtual_get_Boolean_0;

		// Token: 0x04000ABA RID: 2746
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNonNullableValueType_Public_Virtual_get_Boolean_0;

		// Token: 0x04000ABB RID: 2747
		private static readonly IntPtr NativeMethodInfoPtr_get_HasNewConstraint_Public_get_Boolean_0;

		// Token: 0x04000ABC RID: 2748
		private static readonly IntPtr NativeMethodInfoPtr_get_HasRefConstraint_Public_get_Boolean_0;

		// Token: 0x04000ABD RID: 2749
		private static readonly IntPtr NativeMethodInfoPtr_get_HasValConstraint_Public_get_Boolean_0;

		// Token: 0x04000ABE RID: 2750
		private static readonly IntPtr NativeMethodInfoPtr_get_IsMethodTypeParameter_Public_get_Boolean_0;

		// Token: 0x04000ABF RID: 2751
		private static readonly IntPtr NativeMethodInfoPtr_get_IndexInOwnParameters_Public_get_Int32_0;

		// Token: 0x04000AC0 RID: 2752
		private static readonly IntPtr NativeMethodInfoPtr_get_IndexInTotalParameters_Public_get_Int32_0;

		// Token: 0x04000AC1 RID: 2753
		private static readonly IntPtr NativeMethodInfoPtr_get_Bounds_Public_get_TypeArray_0;

		// Token: 0x04000AC2 RID: 2754
		private static readonly IntPtr NativeMethodInfoPtr_get_AssociatedSystemType_Public_Virtual_get_Type_0;

		// Token: 0x04000AC3 RID: 2755
		private static readonly IntPtr NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0;
	}
}
