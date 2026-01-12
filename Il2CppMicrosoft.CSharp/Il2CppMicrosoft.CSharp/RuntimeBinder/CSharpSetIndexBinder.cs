using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Dynamic;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder
{
	// Token: 0x02000016 RID: 22
	public sealed class CSharpSetIndexBinder : SetIndexBinder
	{
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x000069B4 File Offset: 0x00004BB4
		public unsafe string Name
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960592, XrefRangeEnd = 960594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSetIndexBinder.NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00006A00 File Offset: 0x00004C00
		public unsafe BindingFlag BindingFlags
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSetIndexBinder.NativeMethodInfoPtr_get_BindingFlags_Public_Virtual_Final_New_get_BindingFlag_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00006A50 File Offset: 0x00004C50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960594, XrefRangeEnd = 960598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSetIndexBinder.NativeMethodInfoPtr_DispatchPayload_Public_Virtual_Final_New_Expr_RuntimeBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00006AF4 File Offset: 0x00004CF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960598, XrefRangeEnd = 960606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSetIndexBinder.NativeMethodInfoPtr_PopulateSymbolTableWithName_Public_Virtual_Final_New_Void_Type_Il2CppReferenceArray_1_ArgumentObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00006B68 File Offset: 0x00004D68
		public unsafe bool IsBinderThatCanHaveRefReceiver
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSetIndexBinder.NativeMethodInfoPtr_get_IsBinderThatCanHaveRefReceiver_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00006BB8 File Offset: 0x00004DB8
		public unsafe bool IsCompoundAssignment
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSetIndexBinder.NativeMethodInfoPtr_get_IsCompoundAssignment_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00006C08 File Offset: 0x00004E08
		[CallerCount(0)]
		public unsafe CSharpArgumentInfo Microsoft_CSharp_RuntimeBinder_ICSharpBinder_GetArgumentInfo(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSetIndexBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpBinder_GetArgumentInfo_Private_Virtual_Final_New_CSharpArgumentInfo_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CSharpArgumentInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00006C70 File Offset: 0x00004E70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960606, XrefRangeEnd = 960616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CSharpSetIndexBinder(bool isCompoundAssignment, bool isChecked, Type callingContext, IEnumerable<CSharpArgumentInfo> argumentInfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CSharpSetIndexBinder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isCompoundAssignment;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isChecked;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callingContext);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSetIndexBinder.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Type_IEnumerable_1_CSharpArgumentInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00006D10 File Offset: 0x00004F10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960616, XrefRangeEnd = 960629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject FallbackSetIndex(DynamicMetaObject target, Il2CppReferenceArray<DynamicMetaObject> indexes, DynamicMetaObject value, DynamicMetaObject errorSuggestion)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indexes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorSuggestion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSetIndexBinder.NativeMethodInfoPtr_FallbackSetIndex_Public_Virtual_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00006DC8 File Offset: 0x00004FC8
		// Note: this type is marked as 'beforefieldinit'.
		static CSharpSetIndexBinder()
		{
			Il2CppClassPointerStore<CSharpSetIndexBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder", "CSharpSetIndexBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CSharpSetIndexBinder>.NativeClassPtr);
			CSharpSetIndexBinder.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSetIndexBinder>.NativeClassPtr, "<IsCompoundAssignment>k__BackingField");
			CSharpSetIndexBinder.NativeFieldInfoPtr__argumentInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSetIndexBinder>.NativeClassPtr, "_argumentInfo");
			CSharpSetIndexBinder.NativeFieldInfoPtr__binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSetIndexBinder>.NativeClassPtr, "_binder");
			CSharpSetIndexBinder.NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSetIndexBinder>.NativeClassPtr, 100663408);
			CSharpSetIndexBinder.NativeMethodInfoPtr_get_BindingFlags_Public_Virtual_Final_New_get_BindingFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSetIndexBinder>.NativeClassPtr, 100663409);
			CSharpSetIndexBinder.NativeMethodInfoPtr_DispatchPayload_Public_Virtual_Final_New_Expr_RuntimeBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSetIndexBinder>.NativeClassPtr, 100663410);
			CSharpSetIndexBinder.NativeMethodInfoPtr_PopulateSymbolTableWithName_Public_Virtual_Final_New_Void_Type_Il2CppReferenceArray_1_ArgumentObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSetIndexBinder>.NativeClassPtr, 100663411);
			CSharpSetIndexBinder.NativeMethodInfoPtr_get_IsBinderThatCanHaveRefReceiver_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSetIndexBinder>.NativeClassPtr, 100663412);
			CSharpSetIndexBinder.NativeMethodInfoPtr_get_IsCompoundAssignment_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSetIndexBinder>.NativeClassPtr, 100663413);
			CSharpSetIndexBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpBinder_GetArgumentInfo_Private_Virtual_Final_New_CSharpArgumentInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSetIndexBinder>.NativeClassPtr, 100663414);
			CSharpSetIndexBinder.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Type_IEnumerable_1_CSharpArgumentInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSetIndexBinder>.NativeClassPtr, 100663415);
			CSharpSetIndexBinder.NativeMethodInfoPtr_FallbackSetIndex_Public_Virtual_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSetIndexBinder>.NativeClassPtr, 100663416);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00006EE8 File Offset: 0x000050E8
		public CSharpSetIndexBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00006EF4 File Offset: 0x000050F4
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00006F1C File Offset: 0x0000511C
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSetIndexBinder.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSetIndexBinder.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00006F40 File Offset: 0x00005140
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x00006F74 File Offset: 0x00005174
		public unsafe Il2CppReferenceArray<CSharpArgumentInfo> _argumentInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSetIndexBinder.NativeFieldInfoPtr__argumentInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CSharpArgumentInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSetIndexBinder.NativeFieldInfoPtr__argumentInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00006F9C File Offset: 0x0000519C
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00006FCE File Offset: 0x000051CE
		public RuntimeBinder _binder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSetIndexBinder.NativeFieldInfoPtr__binder);
				return new RuntimeBinder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSetIndexBinder.NativeFieldInfoPtr__binder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeFieldInfoPtr__argumentInfo;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeFieldInfoPtr__binder;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeMethodInfoPtr_get_BindingFlags_Public_Virtual_Final_New_get_BindingFlag_0;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeMethodInfoPtr_DispatchPayload_Public_Virtual_Final_New_Expr_RuntimeBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeMethodInfoPtr_PopulateSymbolTableWithName_Public_Virtual_Final_New_Void_Type_Il2CppReferenceArray_1_ArgumentObject_0;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr_get_IsBinderThatCanHaveRefReceiver_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCompoundAssignment_Internal_get_Boolean_0;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpBinder_GetArgumentInfo_Private_Virtual_Final_New_CSharpArgumentInfo_Int32_0;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Type_IEnumerable_1_CSharpArgumentInfo_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr_FallbackSetIndex_Public_Virtual_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0;
	}
}
