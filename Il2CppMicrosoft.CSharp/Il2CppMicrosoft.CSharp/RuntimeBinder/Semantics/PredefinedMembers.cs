using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000079 RID: 121
	public static class PredefinedMembers : Object
	{
		// Token: 0x06000581 RID: 1409 RVA: 0x00023730 File Offset: 0x00021930
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 971915, RefRangeEnd = 971916, XrefRangeStart = 971890, XrefRangeEnd = 971915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PropertySymbol LoadProperty(EnumPrivateSealedvaPP3vPPUnique property)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref property;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedMembers.NativeMethodInfoPtr_LoadProperty_Private_Static_PropertySymbol_EnumPrivateSealedvaPP3vPPUnique_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertySymbol>(intPtr3) : null;
			}
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x0002378C File Offset: 0x0002198C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971916, XrefRangeEnd = 971933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PropertySymbol LoadProperty(EnumPrivateSealedvaPP3vPPUnique predefProp, Name propertyName, EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique propertyGetter)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref predefProp;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(propertyName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref propertyGetter;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedMembers.NativeMethodInfoPtr_LoadProperty_Private_Static_PropertySymbol_EnumPrivateSealedvaPP3vPPUnique_Name_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertySymbol>(intPtr3) : null;
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00023810 File Offset: 0x00021A10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971933, XrefRangeEnd = 971934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateSymbol GetPredefAgg(PredefinedType pt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedMembers.NativeMethodInfoPtr_GetPredefAgg_Private_Static_AggregateSymbol_PredefinedType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr3) : null;
			}
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0002386C File Offset: 0x00021A6C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 971961, RefRangeEnd = 971965, XrefRangeStart = 971934, XrefRangeEnd = 971961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CType LoadTypeFromSignature(Il2CppStructArray<int> signature, ref int indexIntoSignatures, TypeArray classTyVars)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(signature);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexIntoSignatures;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(classTyVars);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedMembers.NativeMethodInfoPtr_LoadTypeFromSignature_Private_Static_CType_Il2CppStructArray_1_Int32_byref_Int32_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x000238F8 File Offset: 0x00021AF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971965, XrefRangeEnd = 971983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeArray LoadTypeArrayFromSignature(Il2CppStructArray<int> signature, ref int indexIntoSignatures, TypeArray classTyVars)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(signature);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexIntoSignatures;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(classTyVars);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedMembers.NativeMethodInfoPtr_LoadTypeArrayFromSignature_Private_Static_TypeArray_Il2CppStructArray_1_Int32_byref_Int32_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x00023984 File Offset: 0x00021B84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971983, XrefRangeEnd = 971992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PropertySymbol GetProperty(EnumPrivateSealedvaPP3vPPUnique property)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref property;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedMembers.NativeMethodInfoPtr_GetProperty_Public_Static_PropertySymbol_EnumPrivateSealedvaPP3vPPUnique_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertySymbol>(intPtr3) : null;
			}
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x000239E0 File Offset: 0x00021BE0
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 972010, RefRangeEnd = 972022, XrefRangeStart = 971992, XrefRangeEnd = 972010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodSymbol GetMethod(EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique method)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedMembers.NativeMethodInfoPtr_GetMethod_Public_Static_MethodSymbol_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr3) : null;
			}
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x00023A3C File Offset: 0x00021C3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 972048, RefRangeEnd = 972050, XrefRangeStart = 972022, XrefRangeEnd = 972048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodSymbol LoadMethod(AggregateSymbol type, Il2CppStructArray<int> signature, int cMethodTyVars, Name methodName, EnumPrivateSealedvaAC8vACACACACACACUnique methodAccess, bool isStatic, bool isVirtual)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(signature);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cMethodTyVars;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(methodName);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref methodAccess;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isStatic;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isVirtual;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedMembers.NativeMethodInfoPtr_LoadMethod_Private_Static_MethodSymbol_AggregateSymbol_Il2CppStructArray_1_Int32_Int32_Name_EnumPrivateSealedvaAC8vACACACACACACUnique_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr3) : null;
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00023B18 File Offset: 0x00021D18
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 972062, RefRangeEnd = 972064, XrefRangeStart = 972050, XrefRangeEnd = 972062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodSymbol LookupMethodWhileLoading(AggregateSymbol type, int cMethodTyVars, Name methodName, EnumPrivateSealedvaAC8vACACACACACACUnique methodAccess, bool isStatic, bool isVirtual, CType returnType, TypeArray argumentTypes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cMethodTyVars;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(methodName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref methodAccess;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isStatic;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isVirtual;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(returnType);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentTypes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedMembers.NativeMethodInfoPtr_LookupMethodWhileLoading_Private_Static_MethodSymbol_AggregateSymbol_Int32_Name_EnumPrivateSealedvaAC8vACACACACACACUnique_Boolean_Boolean_CType_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr3) : null;
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x00023C0C File Offset: 0x00021E0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 972064, XrefRangeEnd = 972074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodSymbol LoadMethod(EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique method)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedMembers.NativeMethodInfoPtr_LoadMethod_Private_Static_MethodSymbol_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr3) : null;
			}
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00023C68 File Offset: 0x00021E68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 972074, XrefRangeEnd = 972078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique GetPropGetter(EnumPrivateSealedvaPP3vPPUnique property)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref property;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedMembers.NativeMethodInfoPtr_GetPropGetter_Private_Static_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_EnumPrivateSealedvaPP3vPPUnique_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00023CBC File Offset: 0x00021EBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 972078, XrefRangeEnd = 972086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PredefinedType GetPropPredefType(EnumPrivateSealedvaPP3vPPUnique property)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref property;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedMembers.NativeMethodInfoPtr_GetPropPredefType_Private_Static_PredefinedType_EnumPrivateSealedvaPP3vPPUnique_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00023D10 File Offset: 0x00021F10
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 972090, RefRangeEnd = 972095, XrefRangeStart = 972086, XrefRangeEnd = 972090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PredefinedPropertyInfo GetPropInfo(EnumPrivateSealedvaPP3vPPUnique property)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref property;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedMembers.NativeMethodInfoPtr_GetPropInfo_Private_Static_PredefinedPropertyInfo_EnumPrivateSealedvaPP3vPPUnique_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PredefinedPropertyInfo>(intPtr3) : null;
			}
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00023D6C File Offset: 0x00021F6C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 972099, RefRangeEnd = 972104, XrefRangeStart = 972095, XrefRangeEnd = 972099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PredefinedMethodInfo GetMethInfo(EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique method)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedMembers.NativeMethodInfoPtr_GetMethInfo_Private_Static_PredefinedMethodInfo_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PredefinedMethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00023DC8 File Offset: 0x00021FC8
		// Note: this type is marked as 'beforefieldinit'.
		static PredefinedMembers()
		{
			Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "PredefinedMembers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr);
			PredefinedMembers.NativeFieldInfoPtr__methods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr, "_methods");
			PredefinedMembers.NativeFieldInfoPtr__properties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr, "_properties");
			PredefinedMembers.NativeFieldInfoPtr_s_predefinedProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr, "s_predefinedProperties");
			PredefinedMembers.NativeFieldInfoPtr_s_predefinedMethods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr, "s_predefinedMethods");
			PredefinedMembers.NativeMethodInfoPtr_LoadProperty_Private_Static_PropertySymbol_EnumPrivateSealedvaPP3vPPUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr, 100664076);
			PredefinedMembers.NativeMethodInfoPtr_LoadProperty_Private_Static_PropertySymbol_EnumPrivateSealedvaPP3vPPUnique_Name_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr, 100664077);
			PredefinedMembers.NativeMethodInfoPtr_GetPredefAgg_Private_Static_AggregateSymbol_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr, 100664078);
			PredefinedMembers.NativeMethodInfoPtr_LoadTypeFromSignature_Private_Static_CType_Il2CppStructArray_1_Int32_byref_Int32_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr, 100664079);
			PredefinedMembers.NativeMethodInfoPtr_LoadTypeArrayFromSignature_Private_Static_TypeArray_Il2CppStructArray_1_Int32_byref_Int32_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr, 100664080);
			PredefinedMembers.NativeMethodInfoPtr_GetProperty_Public_Static_PropertySymbol_EnumPrivateSealedvaPP3vPPUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr, 100664081);
			PredefinedMembers.NativeMethodInfoPtr_GetMethod_Public_Static_MethodSymbol_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr, 100664082);
			PredefinedMembers.NativeMethodInfoPtr_LoadMethod_Private_Static_MethodSymbol_AggregateSymbol_Il2CppStructArray_1_Int32_Int32_Name_EnumPrivateSealedvaAC8vACACACACACACUnique_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr, 100664083);
			PredefinedMembers.NativeMethodInfoPtr_LookupMethodWhileLoading_Private_Static_MethodSymbol_AggregateSymbol_Int32_Name_EnumPrivateSealedvaAC8vACACACACACACUnique_Boolean_Boolean_CType_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr, 100664084);
			PredefinedMembers.NativeMethodInfoPtr_LoadMethod_Private_Static_MethodSymbol_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr, 100664085);
			PredefinedMembers.NativeMethodInfoPtr_GetPropGetter_Private_Static_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_EnumPrivateSealedvaPP3vPPUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr, 100664086);
			PredefinedMembers.NativeMethodInfoPtr_GetPropPredefType_Private_Static_PredefinedType_EnumPrivateSealedvaPP3vPPUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr, 100664087);
			PredefinedMembers.NativeMethodInfoPtr_GetPropInfo_Private_Static_PredefinedPropertyInfo_EnumPrivateSealedvaPP3vPPUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr, 100664088);
			PredefinedMembers.NativeMethodInfoPtr_GetMethInfo_Private_Static_PredefinedMethodInfo_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedMembers>.NativeClassPtr, 100664089);
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x000020F4 File Offset: 0x000002F4
		public PredefinedMembers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x00023F60 File Offset: 0x00022160
		// (set) Token: 0x06000592 RID: 1426 RVA: 0x00023F8B File Offset: 0x0002218B
		public unsafe static Il2CppReferenceArray<MethodSymbol> _methods
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PredefinedMembers.NativeFieldInfoPtr__methods, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MethodSymbol>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PredefinedMembers.NativeFieldInfoPtr__methods, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x00023FA0 File Offset: 0x000221A0
		// (set) Token: 0x06000594 RID: 1428 RVA: 0x00023FCB File Offset: 0x000221CB
		public unsafe static Il2CppReferenceArray<PropertySymbol> _properties
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PredefinedMembers.NativeFieldInfoPtr__properties, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PropertySymbol>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PredefinedMembers.NativeFieldInfoPtr__properties, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x00023FE0 File Offset: 0x000221E0
		// (set) Token: 0x06000596 RID: 1430 RVA: 0x0002400B File Offset: 0x0002220B
		public unsafe static Il2CppReferenceArray<PredefinedPropertyInfo> s_predefinedProperties
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PredefinedMembers.NativeFieldInfoPtr_s_predefinedProperties, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PredefinedPropertyInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PredefinedMembers.NativeFieldInfoPtr_s_predefinedProperties, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x00024020 File Offset: 0x00022220
		// (set) Token: 0x06000598 RID: 1432 RVA: 0x0002404B File Offset: 0x0002224B
		public unsafe static Il2CppReferenceArray<PredefinedMethodInfo> s_predefinedMethods
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PredefinedMembers.NativeFieldInfoPtr_s_predefinedMethods, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PredefinedMethodInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PredefinedMembers.NativeFieldInfoPtr_s_predefinedMethods, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006FC RID: 1788
		private static readonly IntPtr NativeFieldInfoPtr__methods;

		// Token: 0x040006FD RID: 1789
		private static readonly IntPtr NativeFieldInfoPtr__properties;

		// Token: 0x040006FE RID: 1790
		private static readonly IntPtr NativeFieldInfoPtr_s_predefinedProperties;

		// Token: 0x040006FF RID: 1791
		private static readonly IntPtr NativeFieldInfoPtr_s_predefinedMethods;

		// Token: 0x04000700 RID: 1792
		private static readonly IntPtr NativeMethodInfoPtr_LoadProperty_Private_Static_PropertySymbol_EnumPrivateSealedvaPP3vPPUnique_0;

		// Token: 0x04000701 RID: 1793
		private static readonly IntPtr NativeMethodInfoPtr_LoadProperty_Private_Static_PropertySymbol_EnumPrivateSealedvaPP3vPPUnique_Name_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0;

		// Token: 0x04000702 RID: 1794
		private static readonly IntPtr NativeMethodInfoPtr_GetPredefAgg_Private_Static_AggregateSymbol_PredefinedType_0;

		// Token: 0x04000703 RID: 1795
		private static readonly IntPtr NativeMethodInfoPtr_LoadTypeFromSignature_Private_Static_CType_Il2CppStructArray_1_Int32_byref_Int32_TypeArray_0;

		// Token: 0x04000704 RID: 1796
		private static readonly IntPtr NativeMethodInfoPtr_LoadTypeArrayFromSignature_Private_Static_TypeArray_Il2CppStructArray_1_Int32_byref_Int32_TypeArray_0;

		// Token: 0x04000705 RID: 1797
		private static readonly IntPtr NativeMethodInfoPtr_GetProperty_Public_Static_PropertySymbol_EnumPrivateSealedvaPP3vPPUnique_0;

		// Token: 0x04000706 RID: 1798
		private static readonly IntPtr NativeMethodInfoPtr_GetMethod_Public_Static_MethodSymbol_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0;

		// Token: 0x04000707 RID: 1799
		private static readonly IntPtr NativeMethodInfoPtr_LoadMethod_Private_Static_MethodSymbol_AggregateSymbol_Il2CppStructArray_1_Int32_Int32_Name_EnumPrivateSealedvaAC8vACACACACACACUnique_Boolean_Boolean_0;

		// Token: 0x04000708 RID: 1800
		private static readonly IntPtr NativeMethodInfoPtr_LookupMethodWhileLoading_Private_Static_MethodSymbol_AggregateSymbol_Int32_Name_EnumPrivateSealedvaAC8vACACACACACACUnique_Boolean_Boolean_CType_TypeArray_0;

		// Token: 0x04000709 RID: 1801
		private static readonly IntPtr NativeMethodInfoPtr_LoadMethod_Private_Static_MethodSymbol_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0;

		// Token: 0x0400070A RID: 1802
		private static readonly IntPtr NativeMethodInfoPtr_GetPropGetter_Private_Static_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_EnumPrivateSealedvaPP3vPPUnique_0;

		// Token: 0x0400070B RID: 1803
		private static readonly IntPtr NativeMethodInfoPtr_GetPropPredefType_Private_Static_PredefinedType_EnumPrivateSealedvaPP3vPPUnique_0;

		// Token: 0x0400070C RID: 1804
		private static readonly IntPtr NativeMethodInfoPtr_GetPropInfo_Private_Static_PredefinedPropertyInfo_EnumPrivateSealedvaPP3vPPUnique_0;

		// Token: 0x0400070D RID: 1805
		private static readonly IntPtr NativeMethodInfoPtr_GetMethInfo_Private_Static_PredefinedMethodInfo_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0;
	}
}
