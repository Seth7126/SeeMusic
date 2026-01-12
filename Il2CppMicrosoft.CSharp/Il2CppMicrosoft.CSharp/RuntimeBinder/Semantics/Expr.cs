using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000A1 RID: 161
	public class Expr : Object
	{
		// Token: 0x060007C0 RID: 1984 RVA: 0x0002EB88 File Offset: 0x0002CD88
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 973308, RefRangeEnd = 973311, XrefRangeStart = 973307, XrefRangeEnd = 973308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr(ExpressionKind kind)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Expr>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expr.NativeMethodInfoPtr__ctor_Protected_Void_ExpressionKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x0002EBE8 File Offset: 0x0002CDE8
		// (set) Token: 0x060007C2 RID: 1986 RVA: 0x0002EC40 File Offset: 0x0002CE40
		public unsafe Object RuntimeObject
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expr.NativeMethodInfoPtr_get_RuntimeObject_Internal_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expr.NativeMethodInfoPtr_set_RuntimeObject_Internal_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x0002EC9C File Offset: 0x0002CE9C
		// (set) Token: 0x060007C4 RID: 1988 RVA: 0x0002ECF4 File Offset: 0x0002CEF4
		public unsafe CType RuntimeObjectActualType
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expr.NativeMethodInfoPtr_get_RuntimeObjectActualType_Internal_get_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expr.NativeMethodInfoPtr_set_RuntimeObjectActualType_Internal_set_Void_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x0002ED50 File Offset: 0x0002CF50
		public unsafe ExpressionKind Kind
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expr.NativeMethodInfoPtr_get_Kind_Public_get_ExpressionKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x0002EDA0 File Offset: 0x0002CFA0
		// (set) Token: 0x060007C7 RID: 1991 RVA: 0x0002EDF0 File Offset: 0x0002CFF0
		public unsafe EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique Flags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expr.NativeMethodInfoPtr_get_Flags_Public_get_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expr.NativeMethodInfoPtr_set_Flags_Public_set_Void_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x0002EE44 File Offset: 0x0002D044
		// (set) Token: 0x060007C9 RID: 1993 RVA: 0x0002EE94 File Offset: 0x0002D094
		public unsafe bool IsOptionalArgument
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expr.NativeMethodInfoPtr_get_IsOptionalArgument_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expr.NativeMethodInfoPtr_set_IsOptionalArgument_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x0002EEE8 File Offset: 0x0002D0E8
		// (set) Token: 0x060007CB RID: 1995 RVA: 0x0002EF34 File Offset: 0x0002D134
		public unsafe string ErrorString
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expr.NativeMethodInfoPtr_get_ErrorString_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expr.NativeMethodInfoPtr_set_ErrorString_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060007CC RID: 1996 RVA: 0x0002EF90 File Offset: 0x0002D190
		// (set) Token: 0x060007CD RID: 1997 RVA: 0x0002EFE8 File Offset: 0x0002D1E8
		public unsafe CType Type
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expr.NativeMethodInfoPtr_get_Type_Public_get_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expr.NativeMethodInfoPtr_set_Type_Protected_set_Void_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x0002F044 File Offset: 0x0002D244
		public unsafe virtual Object Object
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973311, XrefRangeEnd = 973314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Expr.NativeMethodInfoPtr_get_Object_Public_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x0002F0A8 File Offset: 0x0002D2A8
		// Note: this type is marked as 'beforefieldinit'.
		static Expr()
		{
			Il2CppClassPointerStore<Expr>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "Expr");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expr>.NativeClassPtr);
			Expr.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Expr>.NativeClassPtr, "_type");
			Expr.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Expr>.NativeClassPtr, "<RuntimeObject>k__BackingField");
			Expr.NativeFieldInfoPtr_field_Private_CType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Expr>.NativeClassPtr, "<RuntimeObjectActualType>k__BackingField");
			Expr.NativeFieldInfoPtr_field_Private_ExpressionKind_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Expr>.NativeClassPtr, "<Kind>k__BackingField");
			Expr.NativeFieldInfoPtr_field_Private_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Expr>.NativeClassPtr, "<Flags>k__BackingField");
			Expr.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Expr>.NativeClassPtr, "<IsOptionalArgument>k__BackingField");
			Expr.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Expr>.NativeClassPtr, "<ErrorString>k__BackingField");
			Expr.NativeMethodInfoPtr__ctor_Protected_Void_ExpressionKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expr>.NativeClassPtr, 100664357);
			Expr.NativeMethodInfoPtr_get_RuntimeObject_Internal_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expr>.NativeClassPtr, 100664358);
			Expr.NativeMethodInfoPtr_set_RuntimeObject_Internal_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expr>.NativeClassPtr, 100664359);
			Expr.NativeMethodInfoPtr_get_RuntimeObjectActualType_Internal_get_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expr>.NativeClassPtr, 100664360);
			Expr.NativeMethodInfoPtr_set_RuntimeObjectActualType_Internal_set_Void_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expr>.NativeClassPtr, 100664361);
			Expr.NativeMethodInfoPtr_get_Kind_Public_get_ExpressionKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expr>.NativeClassPtr, 100664362);
			Expr.NativeMethodInfoPtr_get_Flags_Public_get_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expr>.NativeClassPtr, 100664363);
			Expr.NativeMethodInfoPtr_set_Flags_Public_set_Void_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expr>.NativeClassPtr, 100664364);
			Expr.NativeMethodInfoPtr_get_IsOptionalArgument_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expr>.NativeClassPtr, 100664365);
			Expr.NativeMethodInfoPtr_set_IsOptionalArgument_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expr>.NativeClassPtr, 100664366);
			Expr.NativeMethodInfoPtr_get_ErrorString_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expr>.NativeClassPtr, 100664367);
			Expr.NativeMethodInfoPtr_set_ErrorString_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expr>.NativeClassPtr, 100664368);
			Expr.NativeMethodInfoPtr_get_Type_Public_get_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expr>.NativeClassPtr, 100664369);
			Expr.NativeMethodInfoPtr_set_Type_Protected_set_Void_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expr>.NativeClassPtr, 100664370);
			Expr.NativeMethodInfoPtr_get_Object_Public_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expr>.NativeClassPtr, 100664371);
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x000020F4 File Offset: 0x000002F4
		public Expr(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x0002F290 File Offset: 0x0002D490
		// (set) Token: 0x060007D2 RID: 2002 RVA: 0x0002F2C4 File Offset: 0x0002D4C4
		public unsafe CType _type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expr.NativeFieldInfoPtr__type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expr.NativeFieldInfoPtr__type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060007D3 RID: 2003 RVA: 0x0002F2EC File Offset: 0x0002D4EC
		// (set) Token: 0x060007D4 RID: 2004 RVA: 0x0002F320 File Offset: 0x0002D520
		public unsafe Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expr.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expr.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060007D5 RID: 2005 RVA: 0x0002F348 File Offset: 0x0002D548
		// (set) Token: 0x060007D6 RID: 2006 RVA: 0x0002F37C File Offset: 0x0002D57C
		public unsafe CType field_Private_CType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expr.NativeFieldInfoPtr_field_Private_CType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expr.NativeFieldInfoPtr_field_Private_CType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060007D7 RID: 2007 RVA: 0x0002F3A4 File Offset: 0x0002D5A4
		// (set) Token: 0x060007D8 RID: 2008 RVA: 0x0002F3CC File Offset: 0x0002D5CC
		public unsafe ExpressionKind field_Private_ExpressionKind_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expr.NativeFieldInfoPtr_field_Private_ExpressionKind_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expr.NativeFieldInfoPtr_field_Private_ExpressionKind_0)) = value;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060007D9 RID: 2009 RVA: 0x0002F3F0 File Offset: 0x0002D5F0
		// (set) Token: 0x060007DA RID: 2010 RVA: 0x0002F418 File Offset: 0x0002D618
		public unsafe EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique field_Private_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expr.NativeFieldInfoPtr_field_Private_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expr.NativeFieldInfoPtr_field_Private_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0)) = value;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060007DB RID: 2011 RVA: 0x0002F43C File Offset: 0x0002D63C
		// (set) Token: 0x060007DC RID: 2012 RVA: 0x0002F464 File Offset: 0x0002D664
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expr.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expr.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060007DD RID: 2013 RVA: 0x0002F488 File Offset: 0x0002D688
		// (set) Token: 0x060007DE RID: 2014 RVA: 0x0002F4B1 File Offset: 0x0002D6B1
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expr.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expr.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040008B2 RID: 2226
		private static readonly IntPtr NativeFieldInfoPtr__type;

		// Token: 0x040008B3 RID: 2227
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x040008B4 RID: 2228
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CType_0;

		// Token: 0x040008B5 RID: 2229
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ExpressionKind_0;

		// Token: 0x040008B6 RID: 2230
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0;

		// Token: 0x040008B7 RID: 2231
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040008B8 RID: 2232
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040008B9 RID: 2233
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_ExpressionKind_0;

		// Token: 0x040008BA RID: 2234
		private static readonly IntPtr NativeMethodInfoPtr_get_RuntimeObject_Internal_get_Object_0;

		// Token: 0x040008BB RID: 2235
		private static readonly IntPtr NativeMethodInfoPtr_set_RuntimeObject_Internal_set_Void_Object_0;

		// Token: 0x040008BC RID: 2236
		private static readonly IntPtr NativeMethodInfoPtr_get_RuntimeObjectActualType_Internal_get_CType_0;

		// Token: 0x040008BD RID: 2237
		private static readonly IntPtr NativeMethodInfoPtr_set_RuntimeObjectActualType_Internal_set_Void_CType_0;

		// Token: 0x040008BE RID: 2238
		private static readonly IntPtr NativeMethodInfoPtr_get_Kind_Public_get_ExpressionKind_0;

		// Token: 0x040008BF RID: 2239
		private static readonly IntPtr NativeMethodInfoPtr_get_Flags_Public_get_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0;

		// Token: 0x040008C0 RID: 2240
		private static readonly IntPtr NativeMethodInfoPtr_set_Flags_Public_set_Void_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0;

		// Token: 0x040008C1 RID: 2241
		private static readonly IntPtr NativeMethodInfoPtr_get_IsOptionalArgument_Public_get_Boolean_0;

		// Token: 0x040008C2 RID: 2242
		private static readonly IntPtr NativeMethodInfoPtr_set_IsOptionalArgument_Public_set_Void_Boolean_0;

		// Token: 0x040008C3 RID: 2243
		private static readonly IntPtr NativeMethodInfoPtr_get_ErrorString_Public_get_String_0;

		// Token: 0x040008C4 RID: 2244
		private static readonly IntPtr NativeMethodInfoPtr_set_ErrorString_Public_set_Void_String_0;

		// Token: 0x040008C5 RID: 2245
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_get_CType_0;

		// Token: 0x040008C6 RID: 2246
		private static readonly IntPtr NativeMethodInfoPtr_set_Type_Protected_set_Void_CType_0;

		// Token: 0x040008C7 RID: 2247
		private static readonly IntPtr NativeMethodInfoPtr_get_Object_Public_Virtual_New_get_Object_0;
	}
}
