using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000083 RID: 131
	public sealed class MethodSymbol : MethodOrPropertySymbol
	{
		// Token: 0x06000662 RID: 1634 RVA: 0x00027C74 File Offset: 0x00025E74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 972428, RefRangeEnd = 972430, XrefRangeStart = 972420, XrefRangeEnd = 972428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InferenceMustFail()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodSymbol.NativeMethodInfoPtr_InferenceMustFail_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x00027CC4 File Offset: 0x00025EC4
		public unsafe MethodKindEnum MethKind
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodSymbol.NativeMethodInfoPtr_get_MethKind_Public_get_MethodKindEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00027D14 File Offset: 0x00025F14
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 972430, RefRangeEnd = 972440, XrefRangeStart = 972430, XrefRangeEnd = 972430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsConstructor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodSymbol.NativeMethodInfoPtr_IsConstructor_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x00027D64 File Offset: 0x00025F64
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 972444, RefRangeEnd = 972447, XrefRangeStart = 972440, XrefRangeEnd = 972444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsNullableConstructor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodSymbol.NativeMethodInfoPtr_IsNullableConstructor_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x00027DB4 File Offset: 0x00025FB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972447, RefRangeEnd = 972448, XrefRangeStart = 972447, XrefRangeEnd = 972447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool isPropertyAccessor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodSymbol.NativeMethodInfoPtr_isPropertyAccessor_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00027E04 File Offset: 0x00026004
		[CallerCount(0)]
		public unsafe bool isEventAccessor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodSymbol.NativeMethodInfoPtr_isEventAccessor_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00027E54 File Offset: 0x00026054
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972448, RefRangeEnd = 972449, XrefRangeStart = 972448, XrefRangeEnd = 972448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool isImplicit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodSymbol.NativeMethodInfoPtr_isImplicit_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x00027EA4 File Offset: 0x000260A4
		[CallerCount(0)]
		public unsafe void SetMethKind(MethodKindEnum mk)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mk;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodSymbol.NativeMethodInfoPtr_SetMethKind_Public_Void_MethodKindEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x00027EF8 File Offset: 0x000260F8
		[CallerCount(0)]
		public unsafe MethodSymbol ConvNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodSymbol.NativeMethodInfoPtr_ConvNext_Public_MethodSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr3) : null;
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x00027F50 File Offset: 0x00026150
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetConvNext(MethodSymbol conv)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(conv);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodSymbol.NativeMethodInfoPtr_SetConvNext_Public_Void_MethodSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00027FAC File Offset: 0x000261AC
		[CallerCount(0)]
		public unsafe PropertySymbol getProperty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodSymbol.NativeMethodInfoPtr_getProperty_Public_PropertySymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertySymbol>(intPtr3) : null;
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00028004 File Offset: 0x00026204
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetProperty(PropertySymbol prop)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prop);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodSymbol.NativeMethodInfoPtr_SetProperty_Public_Void_PropertySymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x00028060 File Offset: 0x00026260
		[CallerCount(0)]
		public unsafe EventSymbol getEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodSymbol.NativeMethodInfoPtr_getEvent_Public_EventSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventSymbol>(intPtr3) : null;
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x000280B8 File Offset: 0x000262B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEvent(EventSymbol evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodSymbol.NativeMethodInfoPtr_SetEvent_Public_Void_EventSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x00028114 File Offset: 0x00026314
		[CallerCount(0)]
		public new unsafe bool isUserCallable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodSymbol.NativeMethodInfoPtr_isUserCallable_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00028164 File Offset: 0x00026364
		[CallerCount(0)]
		public unsafe bool isAnyAccessor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodSymbol.NativeMethodInfoPtr_isAnyAccessor_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x000281B4 File Offset: 0x000263B4
		[CallerCount(0)]
		public unsafe bool isSetAccessor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodSymbol.NativeMethodInfoPtr_isSetAccessor_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00028204 File Offset: 0x00026404
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethodSymbol()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodSymbol.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00028250 File Offset: 0x00026450
		// Note: this type is marked as 'beforefieldinit'.
		static MethodSymbol()
		{
			Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "MethodSymbol");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr);
			MethodSymbol.NativeFieldInfoPtr__methKind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, "_methKind");
			MethodSymbol.NativeFieldInfoPtr__inferenceMustFail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, "_inferenceMustFail");
			MethodSymbol.NativeFieldInfoPtr__checkedInfMustFail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, "_checkedInfMustFail");
			MethodSymbol.NativeFieldInfoPtr__convNext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, "_convNext");
			MethodSymbol.NativeFieldInfoPtr__prop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, "_prop");
			MethodSymbol.NativeFieldInfoPtr__evt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, "_evt");
			MethodSymbol.NativeFieldInfoPtr_isVirtual = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, "isVirtual");
			MethodSymbol.NativeFieldInfoPtr_AssociatedMemberInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, "AssociatedMemberInfo");
			MethodSymbol.NativeFieldInfoPtr_typeVars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, "typeVars");
			MethodSymbol.NativeMethodInfoPtr_InferenceMustFail_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, 100664178);
			MethodSymbol.NativeMethodInfoPtr_get_MethKind_Public_get_MethodKindEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, 100664179);
			MethodSymbol.NativeMethodInfoPtr_IsConstructor_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, 100664180);
			MethodSymbol.NativeMethodInfoPtr_IsNullableConstructor_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, 100664181);
			MethodSymbol.NativeMethodInfoPtr_isPropertyAccessor_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, 100664182);
			MethodSymbol.NativeMethodInfoPtr_isEventAccessor_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, 100664183);
			MethodSymbol.NativeMethodInfoPtr_isImplicit_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, 100664184);
			MethodSymbol.NativeMethodInfoPtr_SetMethKind_Public_Void_MethodKindEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, 100664185);
			MethodSymbol.NativeMethodInfoPtr_ConvNext_Public_MethodSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, 100664186);
			MethodSymbol.NativeMethodInfoPtr_SetConvNext_Public_Void_MethodSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, 100664187);
			MethodSymbol.NativeMethodInfoPtr_getProperty_Public_PropertySymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, 100664188);
			MethodSymbol.NativeMethodInfoPtr_SetProperty_Public_Void_PropertySymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, 100664189);
			MethodSymbol.NativeMethodInfoPtr_getEvent_Public_EventSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, 100664190);
			MethodSymbol.NativeMethodInfoPtr_SetEvent_Public_Void_EventSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, 100664191);
			MethodSymbol.NativeMethodInfoPtr_isUserCallable_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, 100664192);
			MethodSymbol.NativeMethodInfoPtr_isAnyAccessor_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, 100664193);
			MethodSymbol.NativeMethodInfoPtr_isSetAccessor_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, 100664194);
			MethodSymbol.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodSymbol>.NativeClassPtr, 100664195);
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0002849C File Offset: 0x0002669C
		public MethodSymbol(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x000284A8 File Offset: 0x000266A8
		// (set) Token: 0x06000677 RID: 1655 RVA: 0x000284D0 File Offset: 0x000266D0
		public unsafe MethodKindEnum _methKind
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodSymbol.NativeFieldInfoPtr__methKind);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodSymbol.NativeFieldInfoPtr__methKind)) = value;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x000284F4 File Offset: 0x000266F4
		// (set) Token: 0x06000679 RID: 1657 RVA: 0x0002851C File Offset: 0x0002671C
		public unsafe bool _inferenceMustFail
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodSymbol.NativeFieldInfoPtr__inferenceMustFail);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodSymbol.NativeFieldInfoPtr__inferenceMustFail)) = value;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x00028540 File Offset: 0x00026740
		// (set) Token: 0x0600067B RID: 1659 RVA: 0x00028568 File Offset: 0x00026768
		public unsafe bool _checkedInfMustFail
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodSymbol.NativeFieldInfoPtr__checkedInfMustFail);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodSymbol.NativeFieldInfoPtr__checkedInfMustFail)) = value;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x0002858C File Offset: 0x0002678C
		// (set) Token: 0x0600067D RID: 1661 RVA: 0x000285C0 File Offset: 0x000267C0
		public unsafe MethodSymbol _convNext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodSymbol.NativeFieldInfoPtr__convNext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodSymbol.NativeFieldInfoPtr__convNext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x000285E8 File Offset: 0x000267E8
		// (set) Token: 0x0600067F RID: 1663 RVA: 0x0002861C File Offset: 0x0002681C
		public unsafe PropertySymbol _prop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodSymbol.NativeFieldInfoPtr__prop);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertySymbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodSymbol.NativeFieldInfoPtr__prop), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x00028644 File Offset: 0x00026844
		// (set) Token: 0x06000681 RID: 1665 RVA: 0x00028678 File Offset: 0x00026878
		public unsafe EventSymbol _evt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodSymbol.NativeFieldInfoPtr__evt);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventSymbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodSymbol.NativeFieldInfoPtr__evt), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x000286A0 File Offset: 0x000268A0
		// (set) Token: 0x06000683 RID: 1667 RVA: 0x000286C8 File Offset: 0x000268C8
		public unsafe bool isVirtual
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodSymbol.NativeFieldInfoPtr_isVirtual);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodSymbol.NativeFieldInfoPtr_isVirtual)) = value;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x000286EC File Offset: 0x000268EC
		// (set) Token: 0x06000685 RID: 1669 RVA: 0x00028720 File Offset: 0x00026920
		public unsafe MemberInfo AssociatedMemberInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodSymbol.NativeFieldInfoPtr_AssociatedMemberInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodSymbol.NativeFieldInfoPtr_AssociatedMemberInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x00028748 File Offset: 0x00026948
		// (set) Token: 0x06000687 RID: 1671 RVA: 0x0002877C File Offset: 0x0002697C
		public unsafe TypeArray typeVars
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodSymbol.NativeFieldInfoPtr_typeVars);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodSymbol.NativeFieldInfoPtr_typeVars), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400079A RID: 1946
		private static readonly IntPtr NativeFieldInfoPtr__methKind;

		// Token: 0x0400079B RID: 1947
		private static readonly IntPtr NativeFieldInfoPtr__inferenceMustFail;

		// Token: 0x0400079C RID: 1948
		private static readonly IntPtr NativeFieldInfoPtr__checkedInfMustFail;

		// Token: 0x0400079D RID: 1949
		private static readonly IntPtr NativeFieldInfoPtr__convNext;

		// Token: 0x0400079E RID: 1950
		private static readonly IntPtr NativeFieldInfoPtr__prop;

		// Token: 0x0400079F RID: 1951
		private static readonly IntPtr NativeFieldInfoPtr__evt;

		// Token: 0x040007A0 RID: 1952
		private static readonly IntPtr NativeFieldInfoPtr_isVirtual;

		// Token: 0x040007A1 RID: 1953
		private static readonly IntPtr NativeFieldInfoPtr_AssociatedMemberInfo;

		// Token: 0x040007A2 RID: 1954
		private static readonly IntPtr NativeFieldInfoPtr_typeVars;

		// Token: 0x040007A3 RID: 1955
		private static readonly IntPtr NativeMethodInfoPtr_InferenceMustFail_Public_Boolean_0;

		// Token: 0x040007A4 RID: 1956
		private static readonly IntPtr NativeMethodInfoPtr_get_MethKind_Public_get_MethodKindEnum_0;

		// Token: 0x040007A5 RID: 1957
		private static readonly IntPtr NativeMethodInfoPtr_IsConstructor_Public_Boolean_0;

		// Token: 0x040007A6 RID: 1958
		private static readonly IntPtr NativeMethodInfoPtr_IsNullableConstructor_Public_Boolean_0;

		// Token: 0x040007A7 RID: 1959
		private static readonly IntPtr NativeMethodInfoPtr_isPropertyAccessor_Public_Boolean_0;

		// Token: 0x040007A8 RID: 1960
		private static readonly IntPtr NativeMethodInfoPtr_isEventAccessor_Public_Boolean_0;

		// Token: 0x040007A9 RID: 1961
		private static readonly IntPtr NativeMethodInfoPtr_isImplicit_Public_Boolean_0;

		// Token: 0x040007AA RID: 1962
		private static readonly IntPtr NativeMethodInfoPtr_SetMethKind_Public_Void_MethodKindEnum_0;

		// Token: 0x040007AB RID: 1963
		private static readonly IntPtr NativeMethodInfoPtr_ConvNext_Public_MethodSymbol_0;

		// Token: 0x040007AC RID: 1964
		private static readonly IntPtr NativeMethodInfoPtr_SetConvNext_Public_Void_MethodSymbol_0;

		// Token: 0x040007AD RID: 1965
		private static readonly IntPtr NativeMethodInfoPtr_getProperty_Public_PropertySymbol_0;

		// Token: 0x040007AE RID: 1966
		private static readonly IntPtr NativeMethodInfoPtr_SetProperty_Public_Void_PropertySymbol_0;

		// Token: 0x040007AF RID: 1967
		private static readonly IntPtr NativeMethodInfoPtr_getEvent_Public_EventSymbol_0;

		// Token: 0x040007B0 RID: 1968
		private static readonly IntPtr NativeMethodInfoPtr_SetEvent_Public_Void_EventSymbol_0;

		// Token: 0x040007B1 RID: 1969
		private static readonly IntPtr NativeMethodInfoPtr_isUserCallable_Public_Boolean_0;

		// Token: 0x040007B2 RID: 1970
		private static readonly IntPtr NativeMethodInfoPtr_isAnyAccessor_Private_Boolean_0;

		// Token: 0x040007B3 RID: 1971
		private static readonly IntPtr NativeMethodInfoPtr_isSetAccessor_Public_Boolean_0;

		// Token: 0x040007B4 RID: 1972
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
