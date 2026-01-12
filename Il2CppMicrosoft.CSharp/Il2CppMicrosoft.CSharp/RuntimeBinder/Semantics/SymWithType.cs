using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000D2 RID: 210
	public class SymWithType : Object
	{
		// Token: 0x06000AA0 RID: 2720 RVA: 0x0003F5B8 File Offset: 0x0003D7B8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SymWithType()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SymWithType>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymWithType.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x0003F604 File Offset: 0x0003D804
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 975663, RefRangeEnd = 975676, XrefRangeStart = 975660, XrefRangeEnd = 975663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SymWithType(Symbol sym, AggregateType ats)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SymWithType>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sym);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ats);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymWithType.NativeMethodInfoPtr__ctor_Public_Void_Symbol_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x0003F680 File Offset: 0x0003D880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975676, XrefRangeEnd = 975678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymWithType.NativeMethodInfoPtr_Clear_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000AA3 RID: 2723 RVA: 0x0003F6D0 File Offset: 0x0003D8D0
		public unsafe AggregateType Ats
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymWithType.NativeMethodInfoPtr_get_Ats_Public_get_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x0003F728 File Offset: 0x0003D928
		public unsafe Symbol Sym
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymWithType.NativeMethodInfoPtr_get_Sym_Public_get_Symbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Symbol>(intPtr3) : null;
			}
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x0003F780 File Offset: 0x0003D980
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe AggregateType GetIl2CppType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymWithType.NativeMethodInfoPtr_GetIl2CppType_Public_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x0003F7D8 File Offset: 0x0003D9D8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 975678, RefRangeEnd = 975682, XrefRangeStart = 975678, XrefRangeEnd = 975678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(SymWithType swt1, SymWithType swt2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(swt1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(swt2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymWithType.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SymWithType_SymWithType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x0003F848 File Offset: 0x0003DA48
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 975682, RefRangeEnd = 975685, XrefRangeStart = 975682, XrefRangeEnd = 975682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(SymWithType swt1, SymWithType swt2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(swt1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(swt2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymWithType.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SymWithType_SymWithType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x0003F8B8 File Offset: 0x0003DAB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975685, XrefRangeEnd = 975687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymWithType.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x0003F92C File Offset: 0x0003DB2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975687, XrefRangeEnd = 975688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymWithType.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x0003F988 File Offset: 0x0003DB88
		[CallerCount(33)]
		[CachedScanResults(RefRangeStart = 975688, RefRangeEnd = 975721, XrefRangeStart = 975688, XrefRangeEnd = 975688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator bool(SymWithType swt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(swt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymWithType.NativeMethodInfoPtr_op_Implicit_Public_Static_Boolean_SymWithType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x0003F9E0 File Offset: 0x0003DBE0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 975722, RefRangeEnd = 975730, XrefRangeStart = 975721, XrefRangeEnd = 975722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethodOrPropertySymbol MethProp()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymWithType.NativeMethodInfoPtr_MethProp_Public_MethodOrPropertySymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodOrPropertySymbol>(intPtr3) : null;
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x0003FA38 File Offset: 0x0003DC38
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 975732, RefRangeEnd = 975759, XrefRangeStart = 975730, XrefRangeEnd = 975732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethodSymbol Meth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymWithType.NativeMethodInfoPtr_Meth_Public_MethodSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr3) : null;
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x0003FA90 File Offset: 0x0003DC90
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 975760, RefRangeEnd = 975770, XrefRangeStart = 975759, XrefRangeEnd = 975760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PropertySymbol Prop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymWithType.NativeMethodInfoPtr_Prop_Public_PropertySymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertySymbol>(intPtr3) : null;
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x0003FAE8 File Offset: 0x0003DCE8
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 975771, RefRangeEnd = 975781, XrefRangeStart = 975770, XrefRangeEnd = 975771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FieldSymbol Field()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymWithType.NativeMethodInfoPtr_Field_Public_FieldSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FieldSymbol>(intPtr3) : null;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x0003FB40 File Offset: 0x0003DD40
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 975783, RefRangeEnd = 975789, XrefRangeStart = 975781, XrefRangeEnd = 975783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventSymbol Event()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymWithType.NativeMethodInfoPtr_Event_Public_EventSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventSymbol>(intPtr3) : null;
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x0003FB98 File Offset: 0x0003DD98
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 975791, RefRangeEnd = 975796, XrefRangeStart = 975789, XrefRangeEnd = 975791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Set(Symbol sym, AggregateType ats)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sym);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ats);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymWithType.NativeMethodInfoPtr_Set_Public_Void_Symbol_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0003FC0C File Offset: 0x0003DE0C
		// Note: this type is marked as 'beforefieldinit'.
		static SymWithType()
		{
			Il2CppClassPointerStore<SymWithType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "SymWithType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SymWithType>.NativeClassPtr);
			SymWithType.NativeFieldInfoPtr__ats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymWithType>.NativeClassPtr, "_ats");
			SymWithType.NativeFieldInfoPtr__sym = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymWithType>.NativeClassPtr, "_sym");
			SymWithType.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymWithType>.NativeClassPtr, 100664807);
			SymWithType.NativeMethodInfoPtr__ctor_Public_Void_Symbol_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymWithType>.NativeClassPtr, 100664808);
			SymWithType.NativeMethodInfoPtr_Clear_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymWithType>.NativeClassPtr, 100664809);
			SymWithType.NativeMethodInfoPtr_get_Ats_Public_get_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymWithType>.NativeClassPtr, 100664810);
			SymWithType.NativeMethodInfoPtr_get_Sym_Public_get_Symbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymWithType>.NativeClassPtr, 100664811);
			SymWithType.NativeMethodInfoPtr_GetIl2CppType_Public_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymWithType>.NativeClassPtr, 100664812);
			SymWithType.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SymWithType_SymWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymWithType>.NativeClassPtr, 100664813);
			SymWithType.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SymWithType_SymWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymWithType>.NativeClassPtr, 100664814);
			SymWithType.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymWithType>.NativeClassPtr, 100664815);
			SymWithType.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymWithType>.NativeClassPtr, 100664816);
			SymWithType.NativeMethodInfoPtr_op_Implicit_Public_Static_Boolean_SymWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymWithType>.NativeClassPtr, 100664817);
			SymWithType.NativeMethodInfoPtr_MethProp_Public_MethodOrPropertySymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymWithType>.NativeClassPtr, 100664818);
			SymWithType.NativeMethodInfoPtr_Meth_Public_MethodSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymWithType>.NativeClassPtr, 100664819);
			SymWithType.NativeMethodInfoPtr_Prop_Public_PropertySymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymWithType>.NativeClassPtr, 100664820);
			SymWithType.NativeMethodInfoPtr_Field_Public_FieldSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymWithType>.NativeClassPtr, 100664821);
			SymWithType.NativeMethodInfoPtr_Event_Public_EventSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymWithType>.NativeClassPtr, 100664822);
			SymWithType.NativeMethodInfoPtr_Set_Public_Void_Symbol_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymWithType>.NativeClassPtr, 100664823);
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x000020F4 File Offset: 0x000002F4
		public SymWithType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x0003FDB8 File Offset: 0x0003DFB8
		// (set) Token: 0x06000AB4 RID: 2740 RVA: 0x0003FDEC File Offset: 0x0003DFEC
		public unsafe AggregateType _ats
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymWithType.NativeFieldInfoPtr__ats);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymWithType.NativeFieldInfoPtr__ats), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x0003FE14 File Offset: 0x0003E014
		// (set) Token: 0x06000AB6 RID: 2742 RVA: 0x0003FE48 File Offset: 0x0003E048
		public unsafe Symbol _sym
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymWithType.NativeFieldInfoPtr__sym);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Symbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymWithType.NativeFieldInfoPtr__sym), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000ADE RID: 2782
		private static readonly IntPtr NativeFieldInfoPtr__ats;

		// Token: 0x04000ADF RID: 2783
		private static readonly IntPtr NativeFieldInfoPtr__sym;

		// Token: 0x04000AE0 RID: 2784
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000AE1 RID: 2785
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Symbol_AggregateType_0;

		// Token: 0x04000AE2 RID: 2786
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Virtual_New_Void_0;

		// Token: 0x04000AE3 RID: 2787
		private static readonly IntPtr NativeMethodInfoPtr_get_Ats_Public_get_AggregateType_0;

		// Token: 0x04000AE4 RID: 2788
		private static readonly IntPtr NativeMethodInfoPtr_get_Sym_Public_get_Symbol_0;

		// Token: 0x04000AE5 RID: 2789
		private static readonly IntPtr NativeMethodInfoPtr_GetIl2CppType_Public_AggregateType_0;

		// Token: 0x04000AE6 RID: 2790
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SymWithType_SymWithType_0;

		// Token: 0x04000AE7 RID: 2791
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SymWithType_SymWithType_0;

		// Token: 0x04000AE8 RID: 2792
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000AE9 RID: 2793
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000AEA RID: 2794
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Boolean_SymWithType_0;

		// Token: 0x04000AEB RID: 2795
		private static readonly IntPtr NativeMethodInfoPtr_MethProp_Public_MethodOrPropertySymbol_0;

		// Token: 0x04000AEC RID: 2796
		private static readonly IntPtr NativeMethodInfoPtr_Meth_Public_MethodSymbol_0;

		// Token: 0x04000AED RID: 2797
		private static readonly IntPtr NativeMethodInfoPtr_Prop_Public_PropertySymbol_0;

		// Token: 0x04000AEE RID: 2798
		private static readonly IntPtr NativeMethodInfoPtr_Field_Public_FieldSymbol_0;

		// Token: 0x04000AEF RID: 2799
		private static readonly IntPtr NativeMethodInfoPtr_Event_Public_EventSymbol_0;

		// Token: 0x04000AF0 RID: 2800
		private static readonly IntPtr NativeMethodInfoPtr_Set_Public_Void_Symbol_AggregateType_0;
	}
}
