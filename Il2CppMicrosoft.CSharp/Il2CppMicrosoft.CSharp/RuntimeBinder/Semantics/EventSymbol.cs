using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200007E RID: 126
	public sealed class EventSymbol : Symbol
	{
		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x000262EC File Offset: 0x000244EC
		// (set) Token: 0x06000603 RID: 1539 RVA: 0x0002633C File Offset: 0x0002453C
		public unsafe bool IsWindowsRuntimeEvent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSymbol.NativeMethodInfoPtr_get_IsWindowsRuntimeEvent_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSymbol.NativeMethodInfoPtr_set_IsWindowsRuntimeEvent_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00026390 File Offset: 0x00024590
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventSymbol()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventSymbol>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSymbol.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x000263DC File Offset: 0x000245DC
		// Note: this type is marked as 'beforefieldinit'.
		static EventSymbol()
		{
			Il2CppClassPointerStore<EventSymbol>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "EventSymbol");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventSymbol>.NativeClassPtr);
			EventSymbol.NativeFieldInfoPtr_AssociatedEventInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventSymbol>.NativeClassPtr, "AssociatedEventInfo");
			EventSymbol.NativeFieldInfoPtr_isStatic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventSymbol>.NativeClassPtr, "isStatic");
			EventSymbol.NativeFieldInfoPtr_isOverride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventSymbol>.NativeClassPtr, "isOverride");
			EventSymbol.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventSymbol>.NativeClassPtr, "type");
			EventSymbol.NativeFieldInfoPtr_methAdd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventSymbol>.NativeClassPtr, "methAdd");
			EventSymbol.NativeFieldInfoPtr_methRemove = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventSymbol>.NativeClassPtr, "methRemove");
			EventSymbol.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventSymbol>.NativeClassPtr, "<IsWindowsRuntimeEvent>k__BackingField");
			EventSymbol.NativeMethodInfoPtr_get_IsWindowsRuntimeEvent_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSymbol>.NativeClassPtr, 100664148);
			EventSymbol.NativeMethodInfoPtr_set_IsWindowsRuntimeEvent_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSymbol>.NativeClassPtr, 100664149);
			EventSymbol.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSymbol>.NativeClassPtr, 100664150);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x000264D4 File Offset: 0x000246D4
		public EventSymbol(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x000264E0 File Offset: 0x000246E0
		// (set) Token: 0x06000608 RID: 1544 RVA: 0x00026514 File Offset: 0x00024714
		public unsafe EventInfo AssociatedEventInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventSymbol.NativeFieldInfoPtr_AssociatedEventInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventSymbol.NativeFieldInfoPtr_AssociatedEventInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x0002653C File Offset: 0x0002473C
		// (set) Token: 0x0600060A RID: 1546 RVA: 0x00026564 File Offset: 0x00024764
		public new unsafe bool isStatic
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventSymbol.NativeFieldInfoPtr_isStatic);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventSymbol.NativeFieldInfoPtr_isStatic)) = value;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00026588 File Offset: 0x00024788
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x000265B0 File Offset: 0x000247B0
		public unsafe bool isOverride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventSymbol.NativeFieldInfoPtr_isOverride);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventSymbol.NativeFieldInfoPtr_isOverride)) = value;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x000265D4 File Offset: 0x000247D4
		// (set) Token: 0x0600060E RID: 1550 RVA: 0x00026608 File Offset: 0x00024808
		public unsafe CType type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventSymbol.NativeFieldInfoPtr_type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventSymbol.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x00026630 File Offset: 0x00024830
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x00026664 File Offset: 0x00024864
		public unsafe MethodSymbol methAdd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventSymbol.NativeFieldInfoPtr_methAdd);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventSymbol.NativeFieldInfoPtr_methAdd), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x0002668C File Offset: 0x0002488C
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x000266C0 File Offset: 0x000248C0
		public unsafe MethodSymbol methRemove
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventSymbol.NativeFieldInfoPtr_methRemove);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventSymbol.NativeFieldInfoPtr_methRemove), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x000266E8 File Offset: 0x000248E8
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x00026710 File Offset: 0x00024910
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventSymbol.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventSymbol.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04000760 RID: 1888
		private static readonly IntPtr NativeFieldInfoPtr_AssociatedEventInfo;

		// Token: 0x04000761 RID: 1889
		private static readonly IntPtr NativeFieldInfoPtr_isStatic;

		// Token: 0x04000762 RID: 1890
		private static readonly IntPtr NativeFieldInfoPtr_isOverride;

		// Token: 0x04000763 RID: 1891
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04000764 RID: 1892
		private static readonly IntPtr NativeFieldInfoPtr_methAdd;

		// Token: 0x04000765 RID: 1893
		private static readonly IntPtr NativeFieldInfoPtr_methRemove;

		// Token: 0x04000766 RID: 1894
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000767 RID: 1895
		private static readonly IntPtr NativeMethodInfoPtr_get_IsWindowsRuntimeEvent_Public_get_Boolean_0;

		// Token: 0x04000768 RID: 1896
		private static readonly IntPtr NativeMethodInfoPtr_set_IsWindowsRuntimeEvent_Public_set_Void_Boolean_0;

		// Token: 0x04000769 RID: 1897
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
