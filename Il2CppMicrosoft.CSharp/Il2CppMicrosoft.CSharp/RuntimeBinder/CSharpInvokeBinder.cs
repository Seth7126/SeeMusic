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
	// Token: 0x02000013 RID: 19
	public sealed class CSharpInvokeBinder : InvokeBinder
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000082 RID: 130 RVA: 0x0000511C File Offset: 0x0000331C
		public unsafe BindingFlag BindingFlags
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeBinder.NativeMethodInfoPtr_get_BindingFlags_Public_Virtual_Final_New_get_BindingFlag_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000516C File Offset: 0x0000336C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960484, XrefRangeEnd = 960488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeBinder.NativeMethodInfoPtr_DispatchPayload_Public_Virtual_Final_New_Expr_RuntimeBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00005210 File Offset: 0x00003410
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960488, XrefRangeEnd = 960492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeBinder.NativeMethodInfoPtr_PopulateSymbolTableWithName_Public_Virtual_Final_New_Void_Type_Il2CppReferenceArray_1_ArgumentObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00005284 File Offset: 0x00003484
		public unsafe bool IsBinderThatCanHaveRefReceiver
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeBinder.NativeMethodInfoPtr_get_IsBinderThatCanHaveRefReceiver_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000086 RID: 134 RVA: 0x000052D4 File Offset: 0x000034D4
		public unsafe bool Microsoft.CSharp.RuntimeBinder.ICSharpInvokeOrInvokeMemberBinder.StaticCall
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpInvokeOrInvokeMemberBinder_get_StaticCall_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00005324 File Offset: 0x00003524
		public unsafe string Microsoft.CSharp.RuntimeBinder.ICSharpBinder.Name
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960492, XrefRangeEnd = 960494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpBinder_get_Name_Private_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00005370 File Offset: 0x00003570
		public unsafe Il2CppReferenceArray<Type> Microsoft.CSharp.RuntimeBinder.ICSharpInvokeOrInvokeMemberBinder.TypeArguments
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960494, XrefRangeEnd = 960497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpInvokeOrInvokeMemberBinder_get_TypeArguments_Private_Virtual_Final_New_get_Il2CppReferenceArray_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr3) : null;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000089 RID: 137 RVA: 0x000053C8 File Offset: 0x000035C8
		public unsafe CSharpCallFlags Microsoft.CSharp.RuntimeBinder.ICSharpInvokeOrInvokeMemberBinder.Flags
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpInvokeOrInvokeMemberBinder_get_Flags_Private_Virtual_Final_New_get_CSharpCallFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00005418 File Offset: 0x00003618
		[CallerCount(0)]
		public unsafe CSharpArgumentInfo Microsoft_CSharp_RuntimeBinder_ICSharpBinder_GetArgumentInfo(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpBinder_GetArgumentInfo_Private_Virtual_Final_New_CSharpArgumentInfo_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CSharpArgumentInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00005480 File Offset: 0x00003680
		public unsafe bool Microsoft.CSharp.RuntimeBinder.ICSharpInvokeOrInvokeMemberBinder.ResultDiscarded
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpInvokeOrInvokeMemberBinder_get_ResultDiscarded_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000054D0 File Offset: 0x000036D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 960507, RefRangeEnd = 960509, XrefRangeStart = 960497, XrefRangeEnd = 960507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CSharpInvokeBinder(CSharpCallFlags flags, Type callingContext, IEnumerable<CSharpArgumentInfo> argumentInfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CSharpInvokeBinder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callingContext);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeBinder.NativeMethodInfoPtr__ctor_Public_Void_CSharpCallFlags_Type_IEnumerable_1_CSharpArgumentInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00005560 File Offset: 0x00003760
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960509, XrefRangeEnd = 960519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject FallbackInvoke(DynamicMetaObject target, Il2CppReferenceArray<DynamicMetaObject> args, DynamicMetaObject errorSuggestion)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorSuggestion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeBinder.NativeMethodInfoPtr_FallbackInvoke_Public_Virtual_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00005600 File Offset: 0x00003800
		// Note: this type is marked as 'beforefieldinit'.
		static CSharpInvokeBinder()
		{
			Il2CppClassPointerStore<CSharpInvokeBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder", "CSharpInvokeBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CSharpInvokeBinder>.NativeClassPtr);
			CSharpInvokeBinder.NativeFieldInfoPtr__flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpInvokeBinder>.NativeClassPtr, "_flags");
			CSharpInvokeBinder.NativeFieldInfoPtr__argumentInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpInvokeBinder>.NativeClassPtr, "_argumentInfo");
			CSharpInvokeBinder.NativeFieldInfoPtr__binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpInvokeBinder>.NativeClassPtr, "_binder");
			CSharpInvokeBinder.NativeMethodInfoPtr_get_BindingFlags_Public_Virtual_Final_New_get_BindingFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeBinder>.NativeClassPtr, 100663369);
			CSharpInvokeBinder.NativeMethodInfoPtr_DispatchPayload_Public_Virtual_Final_New_Expr_RuntimeBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeBinder>.NativeClassPtr, 100663370);
			CSharpInvokeBinder.NativeMethodInfoPtr_PopulateSymbolTableWithName_Public_Virtual_Final_New_Void_Type_Il2CppReferenceArray_1_ArgumentObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeBinder>.NativeClassPtr, 100663371);
			CSharpInvokeBinder.NativeMethodInfoPtr_get_IsBinderThatCanHaveRefReceiver_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeBinder>.NativeClassPtr, 100663372);
			CSharpInvokeBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpInvokeOrInvokeMemberBinder_get_StaticCall_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeBinder>.NativeClassPtr, 100663373);
			CSharpInvokeBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpBinder_get_Name_Private_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeBinder>.NativeClassPtr, 100663374);
			CSharpInvokeBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpInvokeOrInvokeMemberBinder_get_TypeArguments_Private_Virtual_Final_New_get_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeBinder>.NativeClassPtr, 100663375);
			CSharpInvokeBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpInvokeOrInvokeMemberBinder_get_Flags_Private_Virtual_Final_New_get_CSharpCallFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeBinder>.NativeClassPtr, 100663376);
			CSharpInvokeBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpBinder_GetArgumentInfo_Private_Virtual_Final_New_CSharpArgumentInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeBinder>.NativeClassPtr, 100663377);
			CSharpInvokeBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpInvokeOrInvokeMemberBinder_get_ResultDiscarded_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeBinder>.NativeClassPtr, 100663378);
			CSharpInvokeBinder.NativeMethodInfoPtr__ctor_Public_Void_CSharpCallFlags_Type_IEnumerable_1_CSharpArgumentInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeBinder>.NativeClassPtr, 100663379);
			CSharpInvokeBinder.NativeMethodInfoPtr_FallbackInvoke_Public_Virtual_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeBinder>.NativeClassPtr, 100663380);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000575C File Offset: 0x0000395C
		public CSharpInvokeBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00005768 File Offset: 0x00003968
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00005790 File Offset: 0x00003990
		public unsafe CSharpCallFlags _flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpInvokeBinder.NativeFieldInfoPtr__flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpInvokeBinder.NativeFieldInfoPtr__flags)) = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000092 RID: 146 RVA: 0x000057B4 File Offset: 0x000039B4
		// (set) Token: 0x06000093 RID: 147 RVA: 0x000057E8 File Offset: 0x000039E8
		public unsafe Il2CppReferenceArray<CSharpArgumentInfo> _argumentInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpInvokeBinder.NativeFieldInfoPtr__argumentInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CSharpArgumentInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpInvokeBinder.NativeFieldInfoPtr__argumentInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00005810 File Offset: 0x00003A10
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00005842 File Offset: 0x00003A42
		public RuntimeBinder _binder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpInvokeBinder.NativeFieldInfoPtr__binder);
				return new RuntimeBinder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpInvokeBinder.NativeFieldInfoPtr__binder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeFieldInfoPtr__flags;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeFieldInfoPtr__argumentInfo;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeFieldInfoPtr__binder;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_get_BindingFlags_Public_Virtual_Final_New_get_BindingFlag_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_DispatchPayload_Public_Virtual_Final_New_Expr_RuntimeBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_PopulateSymbolTableWithName_Public_Virtual_Final_New_Void_Type_Il2CppReferenceArray_1_ArgumentObject_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_get_IsBinderThatCanHaveRefReceiver_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpInvokeOrInvokeMemberBinder_get_StaticCall_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpBinder_get_Name_Private_Virtual_Final_New_get_String_0;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpInvokeOrInvokeMemberBinder_get_TypeArguments_Private_Virtual_Final_New_get_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpInvokeOrInvokeMemberBinder_get_Flags_Private_Virtual_Final_New_get_CSharpCallFlags_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpBinder_GetArgumentInfo_Private_Virtual_Final_New_CSharpArgumentInfo_Int32_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpInvokeOrInvokeMemberBinder_get_ResultDiscarded_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CSharpCallFlags_Type_IEnumerable_1_CSharpArgumentInfo_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr_FallbackInvoke_Public_Virtual_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_DynamicMetaObject_0;
	}
}
