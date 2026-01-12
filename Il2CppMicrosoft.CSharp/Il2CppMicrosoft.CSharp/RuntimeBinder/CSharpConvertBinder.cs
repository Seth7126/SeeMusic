using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics;
using Il2CppSystem;
using Il2CppSystem.Dynamic;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder
{
	// Token: 0x02000010 RID: 16
	public sealed class CSharpConvertBinder : ConvertBinder
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00004058 File Offset: 0x00002258
		public unsafe string Name
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpConvertBinder.NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000056 RID: 86 RVA: 0x000040A4 File Offset: 0x000022A4
		public unsafe BindingFlag BindingFlags
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpConvertBinder.NativeMethodInfoPtr_get_BindingFlags_Public_Virtual_Final_New_get_BindingFlag_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000040F4 File Offset: 0x000022F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960396, XrefRangeEnd = 960403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr DispatchPayload(RuntimeBinder runtimeBinder, Il2CppReferenceArray<ArgumentObject> arguments, Il2CppReferenceArray<LocalVariableSymbol> locals)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(runtimeBinder));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(locals);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpConvertBinder.NativeMethodInfoPtr_DispatchPayload_Public_Virtual_Final_New_Expr_RuntimeBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00004198 File Offset: 0x00002398
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopulateSymbolTableWithName(Type callingType, Il2CppReferenceArray<ArgumentObject> arguments)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callingType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpConvertBinder.NativeMethodInfoPtr_PopulateSymbolTableWithName_Public_Virtual_Final_New_Void_Type_Il2CppReferenceArray_1_ArgumentObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000059 RID: 89 RVA: 0x0000420C File Offset: 0x0000240C
		public unsafe bool IsBinderThatCanHaveRefReceiver
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpConvertBinder.NativeMethodInfoPtr_get_IsBinderThatCanHaveRefReceiver_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000425C File Offset: 0x0000245C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960403, XrefRangeEnd = 960407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CSharpArgumentInfo Microsoft_CSharp_RuntimeBinder_ICSharpBinder_GetArgumentInfo(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpConvertBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpBinder_GetArgumentInfo_Private_Virtual_Final_New_CSharpArgumentInfo_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CSharpArgumentInfo>(intPtr3) : null;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600005B RID: 91 RVA: 0x000042C4 File Offset: 0x000024C4
		public unsafe CSharpConversionKind ConversionKind
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpConvertBinder.NativeMethodInfoPtr_get_ConversionKind_Private_get_CSharpConversionKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00004314 File Offset: 0x00002514
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960407, XrefRangeEnd = 960410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CSharpConvertBinder(Type type, CSharpConversionKind conversionKind, bool isChecked, Type callingContext)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CSharpConvertBinder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref conversionKind;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isChecked;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callingContext);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpConvertBinder.NativeMethodInfoPtr__ctor_Public_Void_Type_CSharpConversionKind_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000043B4 File Offset: 0x000025B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960410, XrefRangeEnd = 960419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject FallbackConvert(DynamicMetaObject target, DynamicMetaObject errorSuggestion)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorSuggestion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpConvertBinder.NativeMethodInfoPtr_FallbackConvert_Public_Virtual_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000443C File Offset: 0x0000263C
		// Note: this type is marked as 'beforefieldinit'.
		static CSharpConvertBinder()
		{
			Il2CppClassPointerStore<CSharpConvertBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder", "CSharpConvertBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CSharpConvertBinder>.NativeClassPtr);
			CSharpConvertBinder.NativeFieldInfoPtr_field_Private_CSharpConversionKind_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpConvertBinder>.NativeClassPtr, "<ConversionKind>k__BackingField");
			CSharpConvertBinder.NativeFieldInfoPtr__binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpConvertBinder>.NativeClassPtr, "_binder");
			CSharpConvertBinder.NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpConvertBinder>.NativeClassPtr, 100663344);
			CSharpConvertBinder.NativeMethodInfoPtr_get_BindingFlags_Public_Virtual_Final_New_get_BindingFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpConvertBinder>.NativeClassPtr, 100663345);
			CSharpConvertBinder.NativeMethodInfoPtr_DispatchPayload_Public_Virtual_Final_New_Expr_RuntimeBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpConvertBinder>.NativeClassPtr, 100663346);
			CSharpConvertBinder.NativeMethodInfoPtr_PopulateSymbolTableWithName_Public_Virtual_Final_New_Void_Type_Il2CppReferenceArray_1_ArgumentObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpConvertBinder>.NativeClassPtr, 100663347);
			CSharpConvertBinder.NativeMethodInfoPtr_get_IsBinderThatCanHaveRefReceiver_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpConvertBinder>.NativeClassPtr, 100663348);
			CSharpConvertBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpBinder_GetArgumentInfo_Private_Virtual_Final_New_CSharpArgumentInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpConvertBinder>.NativeClassPtr, 100663349);
			CSharpConvertBinder.NativeMethodInfoPtr_get_ConversionKind_Private_get_CSharpConversionKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpConvertBinder>.NativeClassPtr, 100663350);
			CSharpConvertBinder.NativeMethodInfoPtr__ctor_Public_Void_Type_CSharpConversionKind_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpConvertBinder>.NativeClassPtr, 100663351);
			CSharpConvertBinder.NativeMethodInfoPtr_FallbackConvert_Public_Virtual_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpConvertBinder>.NativeClassPtr, 100663352);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00004548 File Offset: 0x00002748
		public CSharpConvertBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00004554 File Offset: 0x00002754
		// (set) Token: 0x06000061 RID: 97 RVA: 0x0000457C File Offset: 0x0000277C
		public unsafe CSharpConversionKind field_Private_CSharpConversionKind_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpConvertBinder.NativeFieldInfoPtr_field_Private_CSharpConversionKind_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpConvertBinder.NativeFieldInfoPtr_field_Private_CSharpConversionKind_0)) = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000045A0 File Offset: 0x000027A0
		// (set) Token: 0x06000063 RID: 99 RVA: 0x000045D2 File Offset: 0x000027D2
		public RuntimeBinder _binder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpConvertBinder.NativeFieldInfoPtr__binder);
				return new RuntimeBinder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpConvertBinder.NativeFieldInfoPtr__binder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CSharpConversionKind_0;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeFieldInfoPtr__binder;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeMethodInfoPtr_get_BindingFlags_Public_Virtual_Final_New_get_BindingFlag_0;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeMethodInfoPtr_DispatchPayload_Public_Virtual_Final_New_Expr_RuntimeBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeMethodInfoPtr_PopulateSymbolTableWithName_Public_Virtual_Final_New_Void_Type_Il2CppReferenceArray_1_ArgumentObject_0;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeMethodInfoPtr_get_IsBinderThatCanHaveRefReceiver_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpBinder_GetArgumentInfo_Private_Virtual_Final_New_CSharpArgumentInfo_Int32_0;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeMethodInfoPtr_get_ConversionKind_Private_get_CSharpConversionKind_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_CSharpConversionKind_Boolean_Type_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_FallbackConvert_Public_Virtual_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0;
	}
}
