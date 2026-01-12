using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Dynamic;
using Il2CppSystem.Linq.Expressions;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder
{
	// Token: 0x02000018 RID: 24
	public sealed class CSharpUnaryOperationBinder : UnaryOperationBinder
	{
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00007654 File Offset: 0x00005854
		public unsafe string Name
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpUnaryOperationBinder.NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x000076A0 File Offset: 0x000058A0
		public unsafe BindingFlag BindingFlags
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpUnaryOperationBinder.NativeMethodInfoPtr_get_BindingFlags_Public_Virtual_Final_New_get_BindingFlag_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000076F0 File Offset: 0x000058F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960660, XrefRangeEnd = 960664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpUnaryOperationBinder.NativeMethodInfoPtr_DispatchPayload_Public_Virtual_Final_New_Expr_RuntimeBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00007794 File Offset: 0x00005994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960664, XrefRangeEnd = 960671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpUnaryOperationBinder.NativeMethodInfoPtr_PopulateSymbolTableWithName_Public_Virtual_Final_New_Void_Type_Il2CppReferenceArray_1_ArgumentObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00007808 File Offset: 0x00005A08
		public unsafe bool IsBinderThatCanHaveRefReceiver
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpUnaryOperationBinder.NativeMethodInfoPtr_get_IsBinderThatCanHaveRefReceiver_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00007858 File Offset: 0x00005A58
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 960434, RefRangeEnd = 960436, XrefRangeStart = 960434, XrefRangeEnd = 960436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CSharpArgumentInfo Microsoft_CSharp_RuntimeBinder_ICSharpBinder_GetArgumentInfo(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpUnaryOperationBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpBinder_GetArgumentInfo_Private_Virtual_Final_New_CSharpArgumentInfo_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CSharpArgumentInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000078C0 File Offset: 0x00005AC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960671, XrefRangeEnd = 960678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CSharpUnaryOperationBinder(ExpressionType operation, bool isChecked, Type callingContext, IEnumerable<CSharpArgumentInfo> argumentInfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CSharpUnaryOperationBinder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref operation;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isChecked;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callingContext);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpUnaryOperationBinder.NativeMethodInfoPtr__ctor_Public_Void_ExpressionType_Boolean_Type_IEnumerable_1_CSharpArgumentInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00007960 File Offset: 0x00005B60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960678, XrefRangeEnd = 960687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject FallbackUnaryOperation(DynamicMetaObject target, DynamicMetaObject errorSuggestion)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpUnaryOperationBinder.NativeMethodInfoPtr_FallbackUnaryOperation_Public_Virtual_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000079E8 File Offset: 0x00005BE8
		// Note: this type is marked as 'beforefieldinit'.
		static CSharpUnaryOperationBinder()
		{
			Il2CppClassPointerStore<CSharpUnaryOperationBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder", "CSharpUnaryOperationBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CSharpUnaryOperationBinder>.NativeClassPtr);
			CSharpUnaryOperationBinder.NativeFieldInfoPtr__argumentInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpUnaryOperationBinder>.NativeClassPtr, "_argumentInfo");
			CSharpUnaryOperationBinder.NativeFieldInfoPtr__binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpUnaryOperationBinder>.NativeClassPtr, "_binder");
			CSharpUnaryOperationBinder.NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpUnaryOperationBinder>.NativeClassPtr, 100663426);
			CSharpUnaryOperationBinder.NativeMethodInfoPtr_get_BindingFlags_Public_Virtual_Final_New_get_BindingFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpUnaryOperationBinder>.NativeClassPtr, 100663427);
			CSharpUnaryOperationBinder.NativeMethodInfoPtr_DispatchPayload_Public_Virtual_Final_New_Expr_RuntimeBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpUnaryOperationBinder>.NativeClassPtr, 100663428);
			CSharpUnaryOperationBinder.NativeMethodInfoPtr_PopulateSymbolTableWithName_Public_Virtual_Final_New_Void_Type_Il2CppReferenceArray_1_ArgumentObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpUnaryOperationBinder>.NativeClassPtr, 100663429);
			CSharpUnaryOperationBinder.NativeMethodInfoPtr_get_IsBinderThatCanHaveRefReceiver_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpUnaryOperationBinder>.NativeClassPtr, 100663430);
			CSharpUnaryOperationBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpBinder_GetArgumentInfo_Private_Virtual_Final_New_CSharpArgumentInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpUnaryOperationBinder>.NativeClassPtr, 100663431);
			CSharpUnaryOperationBinder.NativeMethodInfoPtr__ctor_Public_Void_ExpressionType_Boolean_Type_IEnumerable_1_CSharpArgumentInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpUnaryOperationBinder>.NativeClassPtr, 100663432);
			CSharpUnaryOperationBinder.NativeMethodInfoPtr_FallbackUnaryOperation_Public_Virtual_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpUnaryOperationBinder>.NativeClassPtr, 100663433);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00007AE0 File Offset: 0x00005CE0
		public CSharpUnaryOperationBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00007AEC File Offset: 0x00005CEC
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00007B20 File Offset: 0x00005D20
		public unsafe Il2CppReferenceArray<CSharpArgumentInfo> _argumentInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpUnaryOperationBinder.NativeFieldInfoPtr__argumentInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CSharpArgumentInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpUnaryOperationBinder.NativeFieldInfoPtr__argumentInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00007B48 File Offset: 0x00005D48
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00007B7A File Offset: 0x00005D7A
		public RuntimeBinder _binder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpUnaryOperationBinder.NativeFieldInfoPtr__binder);
				return new RuntimeBinder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpUnaryOperationBinder.NativeFieldInfoPtr__binder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeFieldInfoPtr__argumentInfo;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeFieldInfoPtr__binder;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeMethodInfoPtr_get_BindingFlags_Public_Virtual_Final_New_get_BindingFlag_0;

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeMethodInfoPtr_DispatchPayload_Public_Virtual_Final_New_Expr_RuntimeBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeMethodInfoPtr_PopulateSymbolTableWithName_Public_Virtual_Final_New_Void_Type_Il2CppReferenceArray_1_ArgumentObject_0;

		// Token: 0x040000CD RID: 205
		private static readonly IntPtr NativeMethodInfoPtr_get_IsBinderThatCanHaveRefReceiver_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040000CE RID: 206
		private static readonly IntPtr NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpBinder_GetArgumentInfo_Private_Virtual_Final_New_CSharpArgumentInfo_Int32_0;

		// Token: 0x040000CF RID: 207
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ExpressionType_Boolean_Type_IEnumerable_1_CSharpArgumentInfo_0;

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeMethodInfoPtr_FallbackUnaryOperation_Public_Virtual_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0;
	}
}
