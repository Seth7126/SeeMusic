using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000093 RID: 147
	public sealed class TypeParameterSymbol : Symbol
	{
		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000701 RID: 1793 RVA: 0x0002B070 File Offset: 0x00029270
		public unsafe bool Invariant
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterSymbol.NativeMethodInfoPtr_get_Invariant_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0002B0C0 File Offset: 0x000292C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTypeParameterType(TypeParameterType pType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterSymbol.NativeMethodInfoPtr_SetTypeParameterType_Public_Void_TypeParameterType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0002B11C File Offset: 0x0002931C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeParameterType GetTypeParameterType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterSymbol.NativeMethodInfoPtr_GetTypeParameterType_Public_TypeParameterType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeParameterType>(intPtr3) : null;
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x0002B174 File Offset: 0x00029374
		[CallerCount(0)]
		public unsafe bool IsMethodTypeParameter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterSymbol.NativeMethodInfoPtr_IsMethodTypeParameter_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0002B1C4 File Offset: 0x000293C4
		[CallerCount(0)]
		public unsafe void SetIsMethodTypeParameter(bool b)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterSymbol.NativeMethodInfoPtr_SetIsMethodTypeParameter_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x0002B218 File Offset: 0x00029418
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 75131, RefRangeEnd = 75134, XrefRangeStart = 75131, XrefRangeEnd = 75134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetIndexInOwnParameters()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterSymbol.NativeMethodInfoPtr_GetIndexInOwnParameters_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0002B268 File Offset: 0x00029468
		[CallerCount(0)]
		public unsafe void SetIndexInOwnParameters(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterSymbol.NativeMethodInfoPtr_SetIndexInOwnParameters_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x0002B2BC File Offset: 0x000294BC
		[CallerCount(0)]
		public unsafe int GetIndexInTotalParameters()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterSymbol.NativeMethodInfoPtr_GetIndexInTotalParameters_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x0002B30C File Offset: 0x0002950C
		[CallerCount(0)]
		public unsafe void SetIndexInTotalParameters(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterSymbol.NativeMethodInfoPtr_SetIndexInTotalParameters_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x0002B360 File Offset: 0x00029560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBounds(TypeArray pBounds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pBounds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterSymbol.NativeMethodInfoPtr_SetBounds_Public_Void_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x0002B3BC File Offset: 0x000295BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeArray GetBounds()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterSymbol.NativeMethodInfoPtr_GetBounds_Public_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x0002B414 File Offset: 0x00029614
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 173242, RefRangeEnd = 173254, XrefRangeStart = 173242, XrefRangeEnd = 173254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetConstraints(SpecCons constraints)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref constraints;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterSymbol.NativeMethodInfoPtr_SetConstraints_Public_Void_SpecCons_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0002B468 File Offset: 0x00029668
		[CallerCount(0)]
		public unsafe bool IsValueType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterSymbol.NativeMethodInfoPtr_IsValueType_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x0002B4B8 File Offset: 0x000296B8
		[CallerCount(0)]
		public unsafe bool IsReferenceType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterSymbol.NativeMethodInfoPtr_IsReferenceType_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x0002B508 File Offset: 0x00029708
		[CallerCount(0)]
		public unsafe bool IsNonNullableValueType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterSymbol.NativeMethodInfoPtr_IsNonNullableValueType_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x0002B558 File Offset: 0x00029758
		[CallerCount(0)]
		public unsafe bool HasNewConstraint()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterSymbol.NativeMethodInfoPtr_HasNewConstraint_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x0002B5A8 File Offset: 0x000297A8
		[CallerCount(0)]
		public unsafe bool HasRefConstraint()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterSymbol.NativeMethodInfoPtr_HasRefConstraint_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x0002B5F8 File Offset: 0x000297F8
		[CallerCount(0)]
		public unsafe bool HasValConstraint()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterSymbol.NativeMethodInfoPtr_HasValConstraint_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x0002B648 File Offset: 0x00029848
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeParameterSymbol()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeParameterSymbol.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x0002B694 File Offset: 0x00029894
		// Note: this type is marked as 'beforefieldinit'.
		static TypeParameterSymbol()
		{
			Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "TypeParameterSymbol");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr);
			TypeParameterSymbol.NativeFieldInfoPtr__bIsMethodTypeParameter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, "_bIsMethodTypeParameter");
			TypeParameterSymbol.NativeFieldInfoPtr__constraints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, "_constraints");
			TypeParameterSymbol.NativeFieldInfoPtr__pTypeParameterType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, "_pTypeParameterType");
			TypeParameterSymbol.NativeFieldInfoPtr__nIndexInOwnParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, "_nIndexInOwnParameters");
			TypeParameterSymbol.NativeFieldInfoPtr__nIndexInTotalParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, "_nIndexInTotalParameters");
			TypeParameterSymbol.NativeFieldInfoPtr__pBounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, "_pBounds");
			TypeParameterSymbol.NativeFieldInfoPtr_Covariant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, "Covariant");
			TypeParameterSymbol.NativeFieldInfoPtr_Contravariant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, "Contravariant");
			TypeParameterSymbol.NativeMethodInfoPtr_get_Invariant_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, 100664266);
			TypeParameterSymbol.NativeMethodInfoPtr_SetTypeParameterType_Public_Void_TypeParameterType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, 100664267);
			TypeParameterSymbol.NativeMethodInfoPtr_GetTypeParameterType_Public_TypeParameterType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, 100664268);
			TypeParameterSymbol.NativeMethodInfoPtr_IsMethodTypeParameter_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, 100664269);
			TypeParameterSymbol.NativeMethodInfoPtr_SetIsMethodTypeParameter_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, 100664270);
			TypeParameterSymbol.NativeMethodInfoPtr_GetIndexInOwnParameters_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, 100664271);
			TypeParameterSymbol.NativeMethodInfoPtr_SetIndexInOwnParameters_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, 100664272);
			TypeParameterSymbol.NativeMethodInfoPtr_GetIndexInTotalParameters_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, 100664273);
			TypeParameterSymbol.NativeMethodInfoPtr_SetIndexInTotalParameters_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, 100664274);
			TypeParameterSymbol.NativeMethodInfoPtr_SetBounds_Public_Void_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, 100664275);
			TypeParameterSymbol.NativeMethodInfoPtr_GetBounds_Public_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, 100664276);
			TypeParameterSymbol.NativeMethodInfoPtr_SetConstraints_Public_Void_SpecCons_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, 100664277);
			TypeParameterSymbol.NativeMethodInfoPtr_IsValueType_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, 100664278);
			TypeParameterSymbol.NativeMethodInfoPtr_IsReferenceType_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, 100664279);
			TypeParameterSymbol.NativeMethodInfoPtr_IsNonNullableValueType_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, 100664280);
			TypeParameterSymbol.NativeMethodInfoPtr_HasNewConstraint_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, 100664281);
			TypeParameterSymbol.NativeMethodInfoPtr_HasRefConstraint_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, 100664282);
			TypeParameterSymbol.NativeMethodInfoPtr_HasValConstraint_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, 100664283);
			TypeParameterSymbol.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeParameterSymbol>.NativeClassPtr, 100664284);
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x000264D4 File Offset: 0x000246D4
		public TypeParameterSymbol(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x0002B8E0 File Offset: 0x00029AE0
		// (set) Token: 0x06000717 RID: 1815 RVA: 0x0002B908 File Offset: 0x00029B08
		public unsafe bool _bIsMethodTypeParameter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeParameterSymbol.NativeFieldInfoPtr__bIsMethodTypeParameter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeParameterSymbol.NativeFieldInfoPtr__bIsMethodTypeParameter)) = value;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x0002B92C File Offset: 0x00029B2C
		// (set) Token: 0x06000719 RID: 1817 RVA: 0x0002B954 File Offset: 0x00029B54
		public unsafe SpecCons _constraints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeParameterSymbol.NativeFieldInfoPtr__constraints);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeParameterSymbol.NativeFieldInfoPtr__constraints)) = value;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x0002B978 File Offset: 0x00029B78
		// (set) Token: 0x0600071B RID: 1819 RVA: 0x0002B9AC File Offset: 0x00029BAC
		public unsafe TypeParameterType _pTypeParameterType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeParameterSymbol.NativeFieldInfoPtr__pTypeParameterType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeParameterType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeParameterSymbol.NativeFieldInfoPtr__pTypeParameterType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x0002B9D4 File Offset: 0x00029BD4
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x0002B9FC File Offset: 0x00029BFC
		public unsafe int _nIndexInOwnParameters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeParameterSymbol.NativeFieldInfoPtr__nIndexInOwnParameters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeParameterSymbol.NativeFieldInfoPtr__nIndexInOwnParameters)) = value;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600071E RID: 1822 RVA: 0x0002BA20 File Offset: 0x00029C20
		// (set) Token: 0x0600071F RID: 1823 RVA: 0x0002BA48 File Offset: 0x00029C48
		public unsafe int _nIndexInTotalParameters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeParameterSymbol.NativeFieldInfoPtr__nIndexInTotalParameters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeParameterSymbol.NativeFieldInfoPtr__nIndexInTotalParameters)) = value;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x0002BA6C File Offset: 0x00029C6C
		// (set) Token: 0x06000721 RID: 1825 RVA: 0x0002BAA0 File Offset: 0x00029CA0
		public unsafe TypeArray _pBounds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeParameterSymbol.NativeFieldInfoPtr__pBounds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeParameterSymbol.NativeFieldInfoPtr__pBounds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x0002BAC8 File Offset: 0x00029CC8
		// (set) Token: 0x06000723 RID: 1827 RVA: 0x0002BAF0 File Offset: 0x00029CF0
		public unsafe bool Covariant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeParameterSymbol.NativeFieldInfoPtr_Covariant);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeParameterSymbol.NativeFieldInfoPtr_Covariant)) = value;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x0002BB14 File Offset: 0x00029D14
		// (set) Token: 0x06000725 RID: 1829 RVA: 0x0002BB3C File Offset: 0x00029D3C
		public unsafe bool Contravariant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeParameterSymbol.NativeFieldInfoPtr_Contravariant);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeParameterSymbol.NativeFieldInfoPtr_Contravariant)) = value;
			}
		}

		// Token: 0x04000833 RID: 2099
		private static readonly IntPtr NativeFieldInfoPtr__bIsMethodTypeParameter;

		// Token: 0x04000834 RID: 2100
		private static readonly IntPtr NativeFieldInfoPtr__constraints;

		// Token: 0x04000835 RID: 2101
		private static readonly IntPtr NativeFieldInfoPtr__pTypeParameterType;

		// Token: 0x04000836 RID: 2102
		private static readonly IntPtr NativeFieldInfoPtr__nIndexInOwnParameters;

		// Token: 0x04000837 RID: 2103
		private static readonly IntPtr NativeFieldInfoPtr__nIndexInTotalParameters;

		// Token: 0x04000838 RID: 2104
		private static readonly IntPtr NativeFieldInfoPtr__pBounds;

		// Token: 0x04000839 RID: 2105
		private static readonly IntPtr NativeFieldInfoPtr_Covariant;

		// Token: 0x0400083A RID: 2106
		private static readonly IntPtr NativeFieldInfoPtr_Contravariant;

		// Token: 0x0400083B RID: 2107
		private static readonly IntPtr NativeMethodInfoPtr_get_Invariant_Public_get_Boolean_0;

		// Token: 0x0400083C RID: 2108
		private static readonly IntPtr NativeMethodInfoPtr_SetTypeParameterType_Public_Void_TypeParameterType_0;

		// Token: 0x0400083D RID: 2109
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeParameterType_Public_TypeParameterType_0;

		// Token: 0x0400083E RID: 2110
		private static readonly IntPtr NativeMethodInfoPtr_IsMethodTypeParameter_Public_Boolean_0;

		// Token: 0x0400083F RID: 2111
		private static readonly IntPtr NativeMethodInfoPtr_SetIsMethodTypeParameter_Public_Void_Boolean_0;

		// Token: 0x04000840 RID: 2112
		private static readonly IntPtr NativeMethodInfoPtr_GetIndexInOwnParameters_Public_Int32_0;

		// Token: 0x04000841 RID: 2113
		private static readonly IntPtr NativeMethodInfoPtr_SetIndexInOwnParameters_Public_Void_Int32_0;

		// Token: 0x04000842 RID: 2114
		private static readonly IntPtr NativeMethodInfoPtr_GetIndexInTotalParameters_Public_Int32_0;

		// Token: 0x04000843 RID: 2115
		private static readonly IntPtr NativeMethodInfoPtr_SetIndexInTotalParameters_Public_Void_Int32_0;

		// Token: 0x04000844 RID: 2116
		private static readonly IntPtr NativeMethodInfoPtr_SetBounds_Public_Void_TypeArray_0;

		// Token: 0x04000845 RID: 2117
		private static readonly IntPtr NativeMethodInfoPtr_GetBounds_Public_TypeArray_0;

		// Token: 0x04000846 RID: 2118
		private static readonly IntPtr NativeMethodInfoPtr_SetConstraints_Public_Void_SpecCons_0;

		// Token: 0x04000847 RID: 2119
		private static readonly IntPtr NativeMethodInfoPtr_IsValueType_Public_Boolean_0;

		// Token: 0x04000848 RID: 2120
		private static readonly IntPtr NativeMethodInfoPtr_IsReferenceType_Public_Boolean_0;

		// Token: 0x04000849 RID: 2121
		private static readonly IntPtr NativeMethodInfoPtr_IsNonNullableValueType_Public_Boolean_0;

		// Token: 0x0400084A RID: 2122
		private static readonly IntPtr NativeMethodInfoPtr_HasNewConstraint_Public_Boolean_0;

		// Token: 0x0400084B RID: 2123
		private static readonly IntPtr NativeMethodInfoPtr_HasRefConstraint_Public_Boolean_0;

		// Token: 0x0400084C RID: 2124
		private static readonly IntPtr NativeMethodInfoPtr_HasValConstraint_Public_Boolean_0;

		// Token: 0x0400084D RID: 2125
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
