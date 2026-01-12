using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200008D RID: 141
	public class Symbol : Object
	{
		// Token: 0x060006BD RID: 1725 RVA: 0x00029870 File Offset: 0x00027A70
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 972775, RefRangeEnd = 972784, XrefRangeStart = 972775, XrefRangeEnd = 972775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Symbol LookupNext(symbmask_t kindmask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kindmask;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Symbol.NativeMethodInfoPtr_LookupNext_Public_Symbol_symbmask_t_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Symbol>(intPtr3) : null;
			}
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x000298D8 File Offset: 0x00027AD8
		[CallerCount(0)]
		public unsafe EnumPrivateSealedvaAC8vACACACACACACUnique GetAccess()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Symbol.NativeMethodInfoPtr_GetAccess_Public_EnumPrivateSealedvaAC8vACACACACACACUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00029928 File Offset: 0x00027B28
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 442484, RefRangeEnd = 442492, XrefRangeStart = 442484, XrefRangeEnd = 442492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAccess(EnumPrivateSealedvaAC8vACACACACACACUnique access)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref access;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Symbol.NativeMethodInfoPtr_SetAccess_Public_Void_EnumPrivateSealedvaAC8vACACACACACACUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x0002997C File Offset: 0x00027B7C
		[CallerCount(0)]
		public unsafe EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique getKind()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Symbol.NativeMethodInfoPtr_getKind_Public_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x000299CC File Offset: 0x00027BCC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void setKind(EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique kind)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Symbol.NativeMethodInfoPtr_setKind_Public_Void_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00029A20 File Offset: 0x00027C20
		[CallerCount(0)]
		public unsafe symbmask_t mask()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Symbol.NativeMethodInfoPtr_mask_Public_symbmask_t_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00029A70 File Offset: 0x00027C70
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 972788, RefRangeEnd = 972790, XrefRangeStart = 972784, XrefRangeEnd = 972788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CType getType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Symbol.NativeMethodInfoPtr_getType_Public_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x00029AC8 File Offset: 0x00027CC8
		public unsafe bool isStatic
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 972795, RefRangeEnd = 972801, XrefRangeStart = 972790, XrefRangeEnd = 972795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Symbol.NativeMethodInfoPtr_get_isStatic_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x00029B18 File Offset: 0x00027D18
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 972803, RefRangeEnd = 972805, XrefRangeStart = 972801, XrefRangeEnd = 972803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Assembly GetAssembly()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Symbol.NativeMethodInfoPtr_GetAssembly_Private_Assembly_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr3) : null;
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00029B70 File Offset: 0x00027D70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 972805, XrefRangeEnd = 972813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InternalsVisibleTo(Assembly assembly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assembly);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Symbol.NativeMethodInfoPtr_InternalsVisibleTo_Private_Boolean_Assembly_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00029BD8 File Offset: 0x00027DD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972816, RefRangeEnd = 972817, XrefRangeStart = 972813, XrefRangeEnd = 972816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SameAssemOrFriend(Symbol sym)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sym);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Symbol.NativeMethodInfoPtr_SameAssemOrFriend_Public_Boolean_Symbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00029C40 File Offset: 0x00027E40
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 972820, RefRangeEnd = 972823, XrefRangeStart = 972817, XrefRangeEnd = 972820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsOverride()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Symbol.NativeMethodInfoPtr_IsOverride_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00029C90 File Offset: 0x00027E90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972826, RefRangeEnd = 972827, XrefRangeStart = 972823, XrefRangeEnd = 972826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsHideByName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Symbol.NativeMethodInfoPtr_IsHideByName_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00029CE0 File Offset: 0x00027EE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972829, RefRangeEnd = 972830, XrefRangeStart = 972827, XrefRangeEnd = 972829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool isUserCallable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Symbol.NativeMethodInfoPtr_isUserCallable_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00029D30 File Offset: 0x00027F30
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Symbol()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Symbol>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Symbol.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00029D7C File Offset: 0x00027F7C
		// Note: this type is marked as 'beforefieldinit'.
		static Symbol()
		{
			Il2CppClassPointerStore<Symbol>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "Symbol");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Symbol>.NativeClassPtr);
			Symbol.NativeFieldInfoPtr__kind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Symbol>.NativeClassPtr, "_kind");
			Symbol.NativeFieldInfoPtr__access = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Symbol>.NativeClassPtr, "_access");
			Symbol.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Symbol>.NativeClassPtr, "name");
			Symbol.NativeFieldInfoPtr_parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Symbol>.NativeClassPtr, "parent");
			Symbol.NativeFieldInfoPtr_nextChild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Symbol>.NativeClassPtr, "nextChild");
			Symbol.NativeFieldInfoPtr_nextSameName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Symbol>.NativeClassPtr, "nextSameName");
			Symbol.NativeMethodInfoPtr_LookupNext_Public_Symbol_symbmask_t_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Symbol>.NativeClassPtr, 100664224);
			Symbol.NativeMethodInfoPtr_GetAccess_Public_EnumPrivateSealedvaAC8vACACACACACACUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Symbol>.NativeClassPtr, 100664225);
			Symbol.NativeMethodInfoPtr_SetAccess_Public_Void_EnumPrivateSealedvaAC8vACACACACACACUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Symbol>.NativeClassPtr, 100664226);
			Symbol.NativeMethodInfoPtr_getKind_Public_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Symbol>.NativeClassPtr, 100664227);
			Symbol.NativeMethodInfoPtr_setKind_Public_Void_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Symbol>.NativeClassPtr, 100664228);
			Symbol.NativeMethodInfoPtr_mask_Public_symbmask_t_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Symbol>.NativeClassPtr, 100664229);
			Symbol.NativeMethodInfoPtr_getType_Public_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Symbol>.NativeClassPtr, 100664230);
			Symbol.NativeMethodInfoPtr_get_isStatic_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Symbol>.NativeClassPtr, 100664231);
			Symbol.NativeMethodInfoPtr_GetAssembly_Private_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Symbol>.NativeClassPtr, 100664232);
			Symbol.NativeMethodInfoPtr_InternalsVisibleTo_Private_Boolean_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Symbol>.NativeClassPtr, 100664233);
			Symbol.NativeMethodInfoPtr_SameAssemOrFriend_Public_Boolean_Symbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Symbol>.NativeClassPtr, 100664234);
			Symbol.NativeMethodInfoPtr_IsOverride_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Symbol>.NativeClassPtr, 100664235);
			Symbol.NativeMethodInfoPtr_IsHideByName_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Symbol>.NativeClassPtr, 100664236);
			Symbol.NativeMethodInfoPtr_isUserCallable_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Symbol>.NativeClassPtr, 100664237);
			Symbol.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Symbol>.NativeClassPtr, 100664238);
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x000020F4 File Offset: 0x000002F4
		public Symbol(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x00029F50 File Offset: 0x00028150
		// (set) Token: 0x060006CF RID: 1743 RVA: 0x00029F78 File Offset: 0x00028178
		public unsafe EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique _kind
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Symbol.NativeFieldInfoPtr__kind);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Symbol.NativeFieldInfoPtr__kind)) = value;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x00029F9C File Offset: 0x0002819C
		// (set) Token: 0x060006D1 RID: 1745 RVA: 0x00029FC4 File Offset: 0x000281C4
		public unsafe EnumPrivateSealedvaAC8vACACACACACACUnique _access
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Symbol.NativeFieldInfoPtr__access);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Symbol.NativeFieldInfoPtr__access)) = value;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x00029FE8 File Offset: 0x000281E8
		// (set) Token: 0x060006D3 RID: 1747 RVA: 0x0002A01C File Offset: 0x0002821C
		public unsafe Name name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Symbol.NativeFieldInfoPtr_name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Name>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Symbol.NativeFieldInfoPtr_name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060006D4 RID: 1748 RVA: 0x0002A044 File Offset: 0x00028244
		// (set) Token: 0x060006D5 RID: 1749 RVA: 0x0002A078 File Offset: 0x00028278
		public unsafe ParentSymbol parent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Symbol.NativeFieldInfoPtr_parent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParentSymbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Symbol.NativeFieldInfoPtr_parent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x0002A0A0 File Offset: 0x000282A0
		// (set) Token: 0x060006D7 RID: 1751 RVA: 0x0002A0D4 File Offset: 0x000282D4
		public unsafe Symbol nextChild
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Symbol.NativeFieldInfoPtr_nextChild);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Symbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Symbol.NativeFieldInfoPtr_nextChild), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x0002A0FC File Offset: 0x000282FC
		// (set) Token: 0x060006D9 RID: 1753 RVA: 0x0002A130 File Offset: 0x00028330
		public unsafe Symbol nextSameName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Symbol.NativeFieldInfoPtr_nextSameName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Symbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Symbol.NativeFieldInfoPtr_nextSameName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007EC RID: 2028
		private static readonly IntPtr NativeFieldInfoPtr__kind;

		// Token: 0x040007ED RID: 2029
		private static readonly IntPtr NativeFieldInfoPtr__access;

		// Token: 0x040007EE RID: 2030
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x040007EF RID: 2031
		private static readonly IntPtr NativeFieldInfoPtr_parent;

		// Token: 0x040007F0 RID: 2032
		private static readonly IntPtr NativeFieldInfoPtr_nextChild;

		// Token: 0x040007F1 RID: 2033
		private static readonly IntPtr NativeFieldInfoPtr_nextSameName;

		// Token: 0x040007F2 RID: 2034
		private static readonly IntPtr NativeMethodInfoPtr_LookupNext_Public_Symbol_symbmask_t_0;

		// Token: 0x040007F3 RID: 2035
		private static readonly IntPtr NativeMethodInfoPtr_GetAccess_Public_EnumPrivateSealedvaAC8vACACACACACACUnique_0;

		// Token: 0x040007F4 RID: 2036
		private static readonly IntPtr NativeMethodInfoPtr_SetAccess_Public_Void_EnumPrivateSealedvaAC8vACACACACACACUnique_0;

		// Token: 0x040007F5 RID: 2037
		private static readonly IntPtr NativeMethodInfoPtr_getKind_Public_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0;

		// Token: 0x040007F6 RID: 2038
		private static readonly IntPtr NativeMethodInfoPtr_setKind_Public_Void_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0;

		// Token: 0x040007F7 RID: 2039
		private static readonly IntPtr NativeMethodInfoPtr_mask_Public_symbmask_t_0;

		// Token: 0x040007F8 RID: 2040
		private static readonly IntPtr NativeMethodInfoPtr_getType_Public_CType_0;

		// Token: 0x040007F9 RID: 2041
		private static readonly IntPtr NativeMethodInfoPtr_get_isStatic_Public_get_Boolean_0;

		// Token: 0x040007FA RID: 2042
		private static readonly IntPtr NativeMethodInfoPtr_GetAssembly_Private_Assembly_0;

		// Token: 0x040007FB RID: 2043
		private static readonly IntPtr NativeMethodInfoPtr_InternalsVisibleTo_Private_Boolean_Assembly_0;

		// Token: 0x040007FC RID: 2044
		private static readonly IntPtr NativeMethodInfoPtr_SameAssemOrFriend_Public_Boolean_Symbol_0;

		// Token: 0x040007FD RID: 2045
		private static readonly IntPtr NativeMethodInfoPtr_IsOverride_Public_Boolean_0;

		// Token: 0x040007FE RID: 2046
		private static readonly IntPtr NativeMethodInfoPtr_IsHideByName_Public_Boolean_0;

		// Token: 0x040007FF RID: 2047
		private static readonly IntPtr NativeMethodInfoPtr_isUserCallable_Public_Boolean_0;

		// Token: 0x04000800 RID: 2048
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
