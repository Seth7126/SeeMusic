using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.InteropServices;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000082 RID: 130
	public class MethodOrPropertySymbol : ParentSymbol
	{
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x00026D80 File Offset: 0x00024F80
		// (set) Token: 0x0600062F RID: 1583 RVA: 0x00026DD8 File Offset: 0x00024FD8
		public unsafe List<Name> ParameterNames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodOrPropertySymbol.NativeMethodInfoPtr_get_ParameterNames_Public_get_List_1_Name_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Name>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodOrPropertySymbol.NativeMethodInfoPtr_set_ParameterNames_Private_set_Void_List_1_Name_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x00026E34 File Offset: 0x00025034
		// (set) Token: 0x06000631 RID: 1585 RVA: 0x00026E8C File Offset: 0x0002508C
		public unsafe TypeArray Params
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodOrPropertySymbol.NativeMethodInfoPtr_get_Params_Public_get_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 972380, RefRangeEnd = 972381, XrefRangeStart = 972332, XrefRangeEnd = 972380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodOrPropertySymbol.NativeMethodInfoPtr_set_Params_Public_set_Void_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00026EE8 File Offset: 0x000250E8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 972390, RefRangeEnd = 972397, XrefRangeStart = 972381, XrefRangeEnd = 972390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethodOrPropertySymbol()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodOrPropertySymbol.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00026F34 File Offset: 0x00025134
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 972397, RefRangeEnd = 972401, XrefRangeStart = 972397, XrefRangeEnd = 972397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsParameterOptional(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodOrPropertySymbol.NativeMethodInfoPtr_IsParameterOptional_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00026F98 File Offset: 0x00025198
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972401, RefRangeEnd = 972402, XrefRangeStart = 972401, XrefRangeEnd = 972401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetOptionalParameter(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodOrPropertySymbol.NativeMethodInfoPtr_SetOptionalParameter_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00026FEC File Offset: 0x000251EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972403, RefRangeEnd = 972404, XrefRangeStart = 972402, XrefRangeEnd = 972403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasOptionalParameters()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodOrPropertySymbol.NativeMethodInfoPtr_HasOptionalParameters_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0002703C File Offset: 0x0002523C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972404, RefRangeEnd = 972405, XrefRangeStart = 972404, XrefRangeEnd = 972404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasDefaultParameterValue(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodOrPropertySymbol.NativeMethodInfoPtr_HasDefaultParameterValue_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x000270A0 File Offset: 0x000252A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972412, RefRangeEnd = 972413, XrefRangeStart = 972405, XrefRangeEnd = 972412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDefaultParameterValue(int index, CType type, ConstVal cv)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cv));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodOrPropertySymbol.NativeMethodInfoPtr_SetDefaultParameterValue_Public_Void_Int32_CType_ConstVal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0002712C File Offset: 0x0002532C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972413, RefRangeEnd = 972414, XrefRangeStart = 972413, XrefRangeEnd = 972413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConstVal GetDefaultParameterValue(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodOrPropertySymbol.NativeMethodInfoPtr_GetDefaultParameterValue_Public_ConstVal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ConstVal(intPtr);
			}
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0002718C File Offset: 0x0002538C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972414, RefRangeEnd = 972415, XrefRangeStart = 972414, XrefRangeEnd = 972414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CType GetDefaultParameterValueConstValType(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodOrPropertySymbol.NativeMethodInfoPtr_GetDefaultParameterValueConstValType_Public_CType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x000271F4 File Offset: 0x000253F4
		[CallerCount(0)]
		public unsafe bool IsMarshalAsParameter(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodOrPropertySymbol.NativeMethodInfoPtr_IsMarshalAsParameter_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x00027258 File Offset: 0x00025458
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972415, RefRangeEnd = 972416, XrefRangeStart = 972415, XrefRangeEnd = 972415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMarshalAsParameter(int index, UnmanagedType umt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref umt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodOrPropertySymbol.NativeMethodInfoPtr_SetMarshalAsParameter_Public_Void_Int32_UnmanagedType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x000272C0 File Offset: 0x000254C0
		[CallerCount(0)]
		public unsafe UnmanagedType GetMarshalAsParameterValue(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodOrPropertySymbol.NativeMethodInfoPtr_GetMarshalAsParameterValue_Private_UnmanagedType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x00027324 File Offset: 0x00025524
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972416, RefRangeEnd = 972417, XrefRangeStart = 972416, XrefRangeEnd = 972416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MarshalAsObject(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodOrPropertySymbol.NativeMethodInfoPtr_MarshalAsObject_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00027388 File Offset: 0x00025588
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 972418, RefRangeEnd = 972420, XrefRangeStart = 972417, XrefRangeEnd = 972418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateSymbol getClass()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodOrPropertySymbol.NativeMethodInfoPtr_getClass_Public_AggregateSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr3) : null;
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x000273E0 File Offset: 0x000255E0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 588952, RefRangeEnd = 588955, XrefRangeStart = 588952, XrefRangeEnd = 588955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsExpImpl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodOrPropertySymbol.NativeMethodInfoPtr_IsExpImpl_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00027430 File Offset: 0x00025630
		// Note: this type is marked as 'beforefieldinit'.
		static MethodOrPropertySymbol()
		{
			Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "MethodOrPropertySymbol");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr);
			MethodOrPropertySymbol.NativeFieldInfoPtr_modOptCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, "modOptCount");
			MethodOrPropertySymbol.NativeFieldInfoPtr_isStatic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, "isStatic");
			MethodOrPropertySymbol.NativeFieldInfoPtr_isOverride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, "isOverride");
			MethodOrPropertySymbol.NativeFieldInfoPtr_isOperator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, "isOperator");
			MethodOrPropertySymbol.NativeFieldInfoPtr_isParamArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, "isParamArray");
			MethodOrPropertySymbol.NativeFieldInfoPtr_isHideByName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, "isHideByName");
			MethodOrPropertySymbol.NativeFieldInfoPtr_field_Private_List_1_Name_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, "<ParameterNames>k__BackingField");
			MethodOrPropertySymbol.NativeFieldInfoPtr__optionalParameterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, "_optionalParameterIndex");
			MethodOrPropertySymbol.NativeFieldInfoPtr__defaultParameterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, "_defaultParameterIndex");
			MethodOrPropertySymbol.NativeFieldInfoPtr__defaultParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, "_defaultParameters");
			MethodOrPropertySymbol.NativeFieldInfoPtr__defaultParameterConstValTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, "_defaultParameterConstValTypes");
			MethodOrPropertySymbol.NativeFieldInfoPtr__marshalAsIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, "_marshalAsIndex");
			MethodOrPropertySymbol.NativeFieldInfoPtr__marshalAsBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, "_marshalAsBuffer");
			MethodOrPropertySymbol.NativeFieldInfoPtr_swtSlot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, "swtSlot");
			MethodOrPropertySymbol.NativeFieldInfoPtr_RetType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, "RetType");
			MethodOrPropertySymbol.NativeFieldInfoPtr__Params = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, "_Params");
			MethodOrPropertySymbol.NativeMethodInfoPtr_get_ParameterNames_Public_get_List_1_Name_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, 100664160);
			MethodOrPropertySymbol.NativeMethodInfoPtr_set_ParameterNames_Private_set_Void_List_1_Name_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, 100664161);
			MethodOrPropertySymbol.NativeMethodInfoPtr_get_Params_Public_get_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, 100664162);
			MethodOrPropertySymbol.NativeMethodInfoPtr_set_Params_Public_set_Void_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, 100664163);
			MethodOrPropertySymbol.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, 100664164);
			MethodOrPropertySymbol.NativeMethodInfoPtr_IsParameterOptional_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, 100664165);
			MethodOrPropertySymbol.NativeMethodInfoPtr_SetOptionalParameter_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, 100664166);
			MethodOrPropertySymbol.NativeMethodInfoPtr_HasOptionalParameters_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, 100664167);
			MethodOrPropertySymbol.NativeMethodInfoPtr_HasDefaultParameterValue_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, 100664168);
			MethodOrPropertySymbol.NativeMethodInfoPtr_SetDefaultParameterValue_Public_Void_Int32_CType_ConstVal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, 100664169);
			MethodOrPropertySymbol.NativeMethodInfoPtr_GetDefaultParameterValue_Public_ConstVal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, 100664170);
			MethodOrPropertySymbol.NativeMethodInfoPtr_GetDefaultParameterValueConstValType_Public_CType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, 100664171);
			MethodOrPropertySymbol.NativeMethodInfoPtr_IsMarshalAsParameter_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, 100664172);
			MethodOrPropertySymbol.NativeMethodInfoPtr_SetMarshalAsParameter_Public_Void_Int32_UnmanagedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, 100664173);
			MethodOrPropertySymbol.NativeMethodInfoPtr_GetMarshalAsParameterValue_Private_UnmanagedType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, 100664174);
			MethodOrPropertySymbol.NativeMethodInfoPtr_MarshalAsObject_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, 100664175);
			MethodOrPropertySymbol.NativeMethodInfoPtr_getClass_Public_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, 100664176);
			MethodOrPropertySymbol.NativeMethodInfoPtr_IsExpImpl_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodOrPropertySymbol>.NativeClassPtr, 100664177);
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00027708 File Offset: 0x00025908
		public MethodOrPropertySymbol(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x00027714 File Offset: 0x00025914
		// (set) Token: 0x06000643 RID: 1603 RVA: 0x0002773C File Offset: 0x0002593C
		public unsafe uint modOptCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr_modOptCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr_modOptCount)) = value;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x00027760 File Offset: 0x00025960
		// (set) Token: 0x06000645 RID: 1605 RVA: 0x00027788 File Offset: 0x00025988
		public new unsafe bool isStatic
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr_isStatic);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr_isStatic)) = value;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x000277AC File Offset: 0x000259AC
		// (set) Token: 0x06000647 RID: 1607 RVA: 0x000277D4 File Offset: 0x000259D4
		public unsafe bool isOverride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr_isOverride);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr_isOverride)) = value;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x000277F8 File Offset: 0x000259F8
		// (set) Token: 0x06000649 RID: 1609 RVA: 0x00027820 File Offset: 0x00025A20
		public unsafe bool isOperator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr_isOperator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr_isOperator)) = value;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x00027844 File Offset: 0x00025A44
		// (set) Token: 0x0600064B RID: 1611 RVA: 0x0002786C File Offset: 0x00025A6C
		public unsafe bool isParamArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr_isParamArray);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr_isParamArray)) = value;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x00027890 File Offset: 0x00025A90
		// (set) Token: 0x0600064D RID: 1613 RVA: 0x000278B8 File Offset: 0x00025AB8
		public unsafe bool isHideByName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr_isHideByName);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr_isHideByName)) = value;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x000278DC File Offset: 0x00025ADC
		// (set) Token: 0x0600064F RID: 1615 RVA: 0x00027910 File Offset: 0x00025B10
		public unsafe List<Name> field_Private_List_1_Name_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr_field_Private_List_1_Name_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Name>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr_field_Private_List_1_Name_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x00027938 File Offset: 0x00025B38
		// (set) Token: 0x06000651 RID: 1617 RVA: 0x0002796C File Offset: 0x00025B6C
		public unsafe Il2CppStructArray<bool> _optionalParameterIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr__optionalParameterIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr__optionalParameterIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x00027994 File Offset: 0x00025B94
		// (set) Token: 0x06000653 RID: 1619 RVA: 0x000279C8 File Offset: 0x00025BC8
		public unsafe Il2CppStructArray<bool> _defaultParameterIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr__defaultParameterIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr__defaultParameterIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x000279F0 File Offset: 0x00025BF0
		// (set) Token: 0x06000655 RID: 1621 RVA: 0x00027A24 File Offset: 0x00025C24
		public unsafe Il2CppReferenceArray<ConstVal> _defaultParameters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr__defaultParameters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ConstVal>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr__defaultParameters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x00027A4C File Offset: 0x00025C4C
		// (set) Token: 0x06000657 RID: 1623 RVA: 0x00027A80 File Offset: 0x00025C80
		public unsafe Il2CppReferenceArray<CType> _defaultParameterConstValTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr__defaultParameterConstValTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr__defaultParameterConstValTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x00027AA8 File Offset: 0x00025CA8
		// (set) Token: 0x06000659 RID: 1625 RVA: 0x00027ADC File Offset: 0x00025CDC
		public unsafe Il2CppStructArray<bool> _marshalAsIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr__marshalAsIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr__marshalAsIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x00027B04 File Offset: 0x00025D04
		// (set) Token: 0x0600065B RID: 1627 RVA: 0x00027B38 File Offset: 0x00025D38
		public unsafe Il2CppStructArray<UnmanagedType> _marshalAsBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr__marshalAsBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<UnmanagedType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr__marshalAsBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x00027B60 File Offset: 0x00025D60
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x00027B94 File Offset: 0x00025D94
		public unsafe SymWithType swtSlot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr_swtSlot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SymWithType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr_swtSlot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x00027BBC File Offset: 0x00025DBC
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x00027BF0 File Offset: 0x00025DF0
		public unsafe CType RetType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr_RetType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr_RetType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x00027C18 File Offset: 0x00025E18
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x00027C4C File Offset: 0x00025E4C
		public unsafe TypeArray _Params
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr__Params);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodOrPropertySymbol.NativeFieldInfoPtr__Params), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000778 RID: 1912
		private static readonly IntPtr NativeFieldInfoPtr_modOptCount;

		// Token: 0x04000779 RID: 1913
		private static readonly IntPtr NativeFieldInfoPtr_isStatic;

		// Token: 0x0400077A RID: 1914
		private static readonly IntPtr NativeFieldInfoPtr_isOverride;

		// Token: 0x0400077B RID: 1915
		private static readonly IntPtr NativeFieldInfoPtr_isOperator;

		// Token: 0x0400077C RID: 1916
		private static readonly IntPtr NativeFieldInfoPtr_isParamArray;

		// Token: 0x0400077D RID: 1917
		private static readonly IntPtr NativeFieldInfoPtr_isHideByName;

		// Token: 0x0400077E RID: 1918
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_Name_0;

		// Token: 0x0400077F RID: 1919
		private static readonly IntPtr NativeFieldInfoPtr__optionalParameterIndex;

		// Token: 0x04000780 RID: 1920
		private static readonly IntPtr NativeFieldInfoPtr__defaultParameterIndex;

		// Token: 0x04000781 RID: 1921
		private static readonly IntPtr NativeFieldInfoPtr__defaultParameters;

		// Token: 0x04000782 RID: 1922
		private static readonly IntPtr NativeFieldInfoPtr__defaultParameterConstValTypes;

		// Token: 0x04000783 RID: 1923
		private static readonly IntPtr NativeFieldInfoPtr__marshalAsIndex;

		// Token: 0x04000784 RID: 1924
		private static readonly IntPtr NativeFieldInfoPtr__marshalAsBuffer;

		// Token: 0x04000785 RID: 1925
		private static readonly IntPtr NativeFieldInfoPtr_swtSlot;

		// Token: 0x04000786 RID: 1926
		private static readonly IntPtr NativeFieldInfoPtr_RetType;

		// Token: 0x04000787 RID: 1927
		private static readonly IntPtr NativeFieldInfoPtr__Params;

		// Token: 0x04000788 RID: 1928
		private static readonly IntPtr NativeMethodInfoPtr_get_ParameterNames_Public_get_List_1_Name_0;

		// Token: 0x04000789 RID: 1929
		private static readonly IntPtr NativeMethodInfoPtr_set_ParameterNames_Private_set_Void_List_1_Name_0;

		// Token: 0x0400078A RID: 1930
		private static readonly IntPtr NativeMethodInfoPtr_get_Params_Public_get_TypeArray_0;

		// Token: 0x0400078B RID: 1931
		private static readonly IntPtr NativeMethodInfoPtr_set_Params_Public_set_Void_TypeArray_0;

		// Token: 0x0400078C RID: 1932
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400078D RID: 1933
		private static readonly IntPtr NativeMethodInfoPtr_IsParameterOptional_Public_Boolean_Int32_0;

		// Token: 0x0400078E RID: 1934
		private static readonly IntPtr NativeMethodInfoPtr_SetOptionalParameter_Public_Void_Int32_0;

		// Token: 0x0400078F RID: 1935
		private static readonly IntPtr NativeMethodInfoPtr_HasOptionalParameters_Public_Boolean_0;

		// Token: 0x04000790 RID: 1936
		private static readonly IntPtr NativeMethodInfoPtr_HasDefaultParameterValue_Public_Boolean_Int32_0;

		// Token: 0x04000791 RID: 1937
		private static readonly IntPtr NativeMethodInfoPtr_SetDefaultParameterValue_Public_Void_Int32_CType_ConstVal_0;

		// Token: 0x04000792 RID: 1938
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultParameterValue_Public_ConstVal_Int32_0;

		// Token: 0x04000793 RID: 1939
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultParameterValueConstValType_Public_CType_Int32_0;

		// Token: 0x04000794 RID: 1940
		private static readonly IntPtr NativeMethodInfoPtr_IsMarshalAsParameter_Private_Boolean_Int32_0;

		// Token: 0x04000795 RID: 1941
		private static readonly IntPtr NativeMethodInfoPtr_SetMarshalAsParameter_Public_Void_Int32_UnmanagedType_0;

		// Token: 0x04000796 RID: 1942
		private static readonly IntPtr NativeMethodInfoPtr_GetMarshalAsParameterValue_Private_UnmanagedType_Int32_0;

		// Token: 0x04000797 RID: 1943
		private static readonly IntPtr NativeMethodInfoPtr_MarshalAsObject_Public_Boolean_Int32_0;

		// Token: 0x04000798 RID: 1944
		private static readonly IntPtr NativeMethodInfoPtr_getClass_Public_AggregateSymbol_0;

		// Token: 0x04000799 RID: 1945
		private static readonly IntPtr NativeMethodInfoPtr_IsExpImpl_Public_Boolean_0;
	}
}
