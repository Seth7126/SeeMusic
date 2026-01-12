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
	// Token: 0x02000014 RID: 20
	public sealed class CSharpInvokeConstructorBinder : DynamicMetaObjectBinder
	{
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00005878 File Offset: 0x00003A78
		public unsafe BindingFlag BindingFlags
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeConstructorBinder.NativeMethodInfoPtr_get_BindingFlags_Public_Virtual_Final_New_get_BindingFlag_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000058C8 File Offset: 0x00003AC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960519, XrefRangeEnd = 960523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeConstructorBinder.NativeMethodInfoPtr_DispatchPayload_Public_Virtual_Final_New_Expr_RuntimeBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000596C File Offset: 0x00003B6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960523, XrefRangeEnd = 960527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeConstructorBinder.NativeMethodInfoPtr_PopulateSymbolTableWithName_Public_Virtual_Final_New_Void_Type_Il2CppReferenceArray_1_ArgumentObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000099 RID: 153 RVA: 0x000059E0 File Offset: 0x00003BE0
		public unsafe bool IsBinderThatCanHaveRefReceiver
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeConstructorBinder.NativeMethodInfoPtr_get_IsBinderThatCanHaveRefReceiver_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00005A30 File Offset: 0x00003C30
		public unsafe CSharpCallFlags Flags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeConstructorBinder.NativeMethodInfoPtr_get_Flags_Public_Virtual_Final_New_get_CSharpCallFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00005A80 File Offset: 0x00003C80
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeConstructorBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpBinder_GetArgumentInfo_Private_Virtual_Final_New_CSharpArgumentInfo_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CSharpArgumentInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00005AE8 File Offset: 0x00003CE8
		public unsafe bool StaticCall
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeConstructorBinder.NativeMethodInfoPtr_get_StaticCall_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00005B38 File Offset: 0x00003D38
		public unsafe Il2CppReferenceArray<Type> TypeArguments
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960527, XrefRangeEnd = 960530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeConstructorBinder.NativeMethodInfoPtr_get_TypeArguments_Public_Virtual_Final_New_get_Il2CppReferenceArray_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr3) : null;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00005B90 File Offset: 0x00003D90
		public unsafe string Name
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960530, XrefRangeEnd = 960532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeConstructorBinder.NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00005BDC File Offset: 0x00003DDC
		public unsafe bool Microsoft.CSharp.RuntimeBinder.ICSharpInvokeOrInvokeMemberBinder.ResultDiscarded
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeConstructorBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpInvokeOrInvokeMemberBinder_get_ResultDiscarded_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00005C2C File Offset: 0x00003E2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960532, XrefRangeEnd = 960539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CSharpInvokeConstructorBinder(CSharpCallFlags flags, Type callingContext, IEnumerable<CSharpArgumentInfo> argumentInfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CSharpInvokeConstructorBinder>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeConstructorBinder.NativeMethodInfoPtr__ctor_Public_Void_CSharpCallFlags_Type_IEnumerable_1_CSharpArgumentInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00005CBC File Offset: 0x00003EBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960539, XrefRangeEnd = 960549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject Bind(DynamicMetaObject target, Il2CppReferenceArray<DynamicMetaObject> args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpInvokeConstructorBinder.NativeMethodInfoPtr_Bind_Public_Virtual_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00005D44 File Offset: 0x00003F44
		// Note: this type is marked as 'beforefieldinit'.
		static CSharpInvokeConstructorBinder()
		{
			Il2CppClassPointerStore<CSharpInvokeConstructorBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder", "CSharpInvokeConstructorBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CSharpInvokeConstructorBinder>.NativeClassPtr);
			CSharpInvokeConstructorBinder.NativeFieldInfoPtr_field_Private_CSharpCallFlags_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpInvokeConstructorBinder>.NativeClassPtr, "<Flags>k__BackingField");
			CSharpInvokeConstructorBinder.NativeFieldInfoPtr__argumentInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpInvokeConstructorBinder>.NativeClassPtr, "_argumentInfo");
			CSharpInvokeConstructorBinder.NativeFieldInfoPtr__binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpInvokeConstructorBinder>.NativeClassPtr, "_binder");
			CSharpInvokeConstructorBinder.NativeMethodInfoPtr_get_BindingFlags_Public_Virtual_Final_New_get_BindingFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeConstructorBinder>.NativeClassPtr, 100663381);
			CSharpInvokeConstructorBinder.NativeMethodInfoPtr_DispatchPayload_Public_Virtual_Final_New_Expr_RuntimeBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeConstructorBinder>.NativeClassPtr, 100663382);
			CSharpInvokeConstructorBinder.NativeMethodInfoPtr_PopulateSymbolTableWithName_Public_Virtual_Final_New_Void_Type_Il2CppReferenceArray_1_ArgumentObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeConstructorBinder>.NativeClassPtr, 100663383);
			CSharpInvokeConstructorBinder.NativeMethodInfoPtr_get_IsBinderThatCanHaveRefReceiver_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeConstructorBinder>.NativeClassPtr, 100663384);
			CSharpInvokeConstructorBinder.NativeMethodInfoPtr_get_Flags_Public_Virtual_Final_New_get_CSharpCallFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeConstructorBinder>.NativeClassPtr, 100663385);
			CSharpInvokeConstructorBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpBinder_GetArgumentInfo_Private_Virtual_Final_New_CSharpArgumentInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeConstructorBinder>.NativeClassPtr, 100663386);
			CSharpInvokeConstructorBinder.NativeMethodInfoPtr_get_StaticCall_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeConstructorBinder>.NativeClassPtr, 100663387);
			CSharpInvokeConstructorBinder.NativeMethodInfoPtr_get_TypeArguments_Public_Virtual_Final_New_get_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeConstructorBinder>.NativeClassPtr, 100663388);
			CSharpInvokeConstructorBinder.NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeConstructorBinder>.NativeClassPtr, 100663389);
			CSharpInvokeConstructorBinder.NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpInvokeOrInvokeMemberBinder_get_ResultDiscarded_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeConstructorBinder>.NativeClassPtr, 100663390);
			CSharpInvokeConstructorBinder.NativeMethodInfoPtr__ctor_Public_Void_CSharpCallFlags_Type_IEnumerable_1_CSharpArgumentInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeConstructorBinder>.NativeClassPtr, 100663391);
			CSharpInvokeConstructorBinder.NativeMethodInfoPtr_Bind_Public_Virtual_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpInvokeConstructorBinder>.NativeClassPtr, 100663392);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00005EA0 File Offset: 0x000040A0
		public CSharpInvokeConstructorBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00005EAC File Offset: 0x000040AC
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x00005ED4 File Offset: 0x000040D4
		public unsafe CSharpCallFlags field_Private_CSharpCallFlags_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpInvokeConstructorBinder.NativeFieldInfoPtr_field_Private_CSharpCallFlags_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpInvokeConstructorBinder.NativeFieldInfoPtr_field_Private_CSharpCallFlags_0)) = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00005EF8 File Offset: 0x000040F8
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x00005F2C File Offset: 0x0000412C
		public unsafe Il2CppReferenceArray<CSharpArgumentInfo> _argumentInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpInvokeConstructorBinder.NativeFieldInfoPtr__argumentInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CSharpArgumentInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpInvokeConstructorBinder.NativeFieldInfoPtr__argumentInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00005F54 File Offset: 0x00004154
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x00005F86 File Offset: 0x00004186
		public RuntimeBinder _binder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpInvokeConstructorBinder.NativeFieldInfoPtr__binder);
				return new RuntimeBinder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpInvokeConstructorBinder.NativeFieldInfoPtr__binder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CSharpCallFlags_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeFieldInfoPtr__argumentInfo;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeFieldInfoPtr__binder;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr_get_BindingFlags_Public_Virtual_Final_New_get_BindingFlag_0;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeMethodInfoPtr_DispatchPayload_Public_Virtual_Final_New_Expr_RuntimeBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeMethodInfoPtr_PopulateSymbolTableWithName_Public_Virtual_Final_New_Void_Type_Il2CppReferenceArray_1_ArgumentObject_0;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeMethodInfoPtr_get_IsBinderThatCanHaveRefReceiver_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_get_Flags_Public_Virtual_Final_New_get_CSharpCallFlags_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpBinder_GetArgumentInfo_Private_Virtual_Final_New_CSharpArgumentInfo_Int32_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_get_StaticCall_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeArguments_Public_Virtual_Final_New_get_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_Microsoft_CSharp_RuntimeBinder_ICSharpInvokeOrInvokeMemberBinder_get_ResultDiscarded_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CSharpCallFlags_Type_IEnumerable_1_CSharpArgumentInfo_0;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeMethodInfoPtr_Bind_Public_Virtual_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_0;
	}
}
