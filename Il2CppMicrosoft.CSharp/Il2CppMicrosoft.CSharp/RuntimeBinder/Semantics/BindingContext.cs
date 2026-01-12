using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000047 RID: 71
	public sealed class BindingContext : ValueType
	{
		// Token: 0x060003F0 RID: 1008 RVA: 0x0001AEF0 File Offset: 0x000190F0
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 696692, RefRangeEnd = 696708, XrefRangeStart = 696692, XrefRangeEnd = 696708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BindingContext(AggregateSymbol context, bool isChecked)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BindingContext>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isChecked;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingContext.NativeMethodInfoPtr__ctor_Public_Void_AggregateSymbol_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0001AF6C File Offset: 0x0001916C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 969204, RefRangeEnd = 969206, XrefRangeStart = 969203, XrefRangeEnd = 969204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BindingContext(BindingContext parent)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BindingContext>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(parent));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingContext.NativeMethodInfoPtr__ctor_Public_Void_BindingContext_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x0001AFD8 File Offset: 0x000191D8
		public unsafe AggregateSymbol ContextForMemberLookup
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingContext.NativeMethodInfoPtr_get_ContextForMemberLookup_Public_get_AggregateSymbol_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr3) : null;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x0001B034 File Offset: 0x00019234
		public unsafe bool Checked
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingContext.NativeMethodInfoPtr_get_Checked_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0001B08C File Offset: 0x0001928C
		// Note: this type is marked as 'beforefieldinit'.
		static BindingContext()
		{
			Il2CppClassPointerStore<BindingContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "BindingContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BindingContext>.NativeClassPtr);
			BindingContext.NativeFieldInfoPtr_field_Private_AggregateSymbol_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingContext>.NativeClassPtr, "<ContextForMemberLookup>k__BackingField");
			BindingContext.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingContext>.NativeClassPtr, "<Checked>k__BackingField");
			BindingContext.NativeMethodInfoPtr__ctor_Public_Void_AggregateSymbol_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingContext>.NativeClassPtr, 100663878);
			BindingContext.NativeMethodInfoPtr__ctor_Public_Void_BindingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingContext>.NativeClassPtr, 100663879);
			BindingContext.NativeMethodInfoPtr_get_ContextForMemberLookup_Public_get_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingContext>.NativeClassPtr, 100663880);
			BindingContext.NativeMethodInfoPtr_get_Checked_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingContext>.NativeClassPtr, 100663881);
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00002218 File Offset: 0x00000418
		public BindingContext(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0001B134 File Offset: 0x00019334
		public BindingContext()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BindingContext>.NativeClassPtr))
		{
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x0001B148 File Offset: 0x00019348
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x0001B17C File Offset: 0x0001937C
		public unsafe AggregateSymbol field_Private_AggregateSymbol_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingContext.NativeFieldInfoPtr_field_Private_AggregateSymbol_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingContext.NativeFieldInfoPtr_field_Private_AggregateSymbol_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x0001B1A4 File Offset: 0x000193A4
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x0001B1CC File Offset: 0x000193CC
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingContext.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingContext.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04000444 RID: 1092
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_AggregateSymbol_0;

		// Token: 0x04000445 RID: 1093
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000446 RID: 1094
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AggregateSymbol_Boolean_0;

		// Token: 0x04000447 RID: 1095
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BindingContext_0;

		// Token: 0x04000448 RID: 1096
		private static readonly IntPtr NativeMethodInfoPtr_get_ContextForMemberLookup_Public_get_AggregateSymbol_0;

		// Token: 0x04000449 RID: 1097
		private static readonly IntPtr NativeMethodInfoPtr_get_Checked_Public_get_Boolean_0;
	}
}
