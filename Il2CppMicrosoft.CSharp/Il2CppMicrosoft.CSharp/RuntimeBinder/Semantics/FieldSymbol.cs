using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200007F RID: 127
	public class FieldSymbol : VariableSymbol
	{
		// Token: 0x06000615 RID: 1557 RVA: 0x00026734 File Offset: 0x00024934
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetType(CType pType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldSymbol.NativeMethodInfoPtr_SetType_Public_Void_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00026790 File Offset: 0x00024990
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe CType GetIl2CppType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldSymbol.NativeMethodInfoPtr_GetIl2CppType_Public_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x000267E8 File Offset: 0x000249E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 972321, XrefRangeEnd = 972322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateSymbol getClass()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldSymbol.NativeMethodInfoPtr_getClass_Public_AggregateSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr3) : null;
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00026840 File Offset: 0x00024A40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 972329, RefRangeEnd = 972331, XrefRangeStart = 972322, XrefRangeEnd = 972329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventSymbol getEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldSymbol.NativeMethodInfoPtr_getEvent_Public_EventSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventSymbol>(intPtr3) : null;
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00026898 File Offset: 0x00024A98
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FieldSymbol()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FieldSymbol>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldSymbol.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x000268E4 File Offset: 0x00024AE4
		// Note: this type is marked as 'beforefieldinit'.
		static FieldSymbol()
		{
			Il2CppClassPointerStore<FieldSymbol>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "FieldSymbol");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FieldSymbol>.NativeClassPtr);
			FieldSymbol.NativeFieldInfoPtr_isStatic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FieldSymbol>.NativeClassPtr, "isStatic");
			FieldSymbol.NativeFieldInfoPtr_isReadOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FieldSymbol>.NativeClassPtr, "isReadOnly");
			FieldSymbol.NativeFieldInfoPtr_isEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FieldSymbol>.NativeClassPtr, "isEvent");
			FieldSymbol.NativeFieldInfoPtr_AssociatedFieldInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FieldSymbol>.NativeClassPtr, "AssociatedFieldInfo");
			FieldSymbol.NativeMethodInfoPtr_SetType_Public_Void_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldSymbol>.NativeClassPtr, 100664151);
			FieldSymbol.NativeMethodInfoPtr_GetIl2CppType_Public_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldSymbol>.NativeClassPtr, 100664152);
			FieldSymbol.NativeMethodInfoPtr_getClass_Public_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldSymbol>.NativeClassPtr, 100664153);
			FieldSymbol.NativeMethodInfoPtr_getEvent_Public_EventSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldSymbol>.NativeClassPtr, 100664154);
			FieldSymbol.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldSymbol>.NativeClassPtr, 100664155);
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x000269C8 File Offset: 0x00024BC8
		public FieldSymbol(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x000269D4 File Offset: 0x00024BD4
		// (set) Token: 0x0600061D RID: 1565 RVA: 0x000269FC File Offset: 0x00024BFC
		public new unsafe bool isStatic
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldSymbol.NativeFieldInfoPtr_isStatic);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldSymbol.NativeFieldInfoPtr_isStatic)) = value;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x00026A20 File Offset: 0x00024C20
		// (set) Token: 0x0600061F RID: 1567 RVA: 0x00026A48 File Offset: 0x00024C48
		public unsafe bool isReadOnly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldSymbol.NativeFieldInfoPtr_isReadOnly);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldSymbol.NativeFieldInfoPtr_isReadOnly)) = value;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x00026A6C File Offset: 0x00024C6C
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x00026A94 File Offset: 0x00024C94
		public unsafe bool isEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldSymbol.NativeFieldInfoPtr_isEvent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldSymbol.NativeFieldInfoPtr_isEvent)) = value;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x00026AB8 File Offset: 0x00024CB8
		// (set) Token: 0x06000623 RID: 1571 RVA: 0x00026AEC File Offset: 0x00024CEC
		public unsafe FieldInfo AssociatedFieldInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldSymbol.NativeFieldInfoPtr_AssociatedFieldInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FieldInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldSymbol.NativeFieldInfoPtr_AssociatedFieldInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400076A RID: 1898
		private static readonly IntPtr NativeFieldInfoPtr_isStatic;

		// Token: 0x0400076B RID: 1899
		private static readonly IntPtr NativeFieldInfoPtr_isReadOnly;

		// Token: 0x0400076C RID: 1900
		private static readonly IntPtr NativeFieldInfoPtr_isEvent;

		// Token: 0x0400076D RID: 1901
		private static readonly IntPtr NativeFieldInfoPtr_AssociatedFieldInfo;

		// Token: 0x0400076E RID: 1902
		private static readonly IntPtr NativeMethodInfoPtr_SetType_Public_Void_CType_0;

		// Token: 0x0400076F RID: 1903
		private static readonly IntPtr NativeMethodInfoPtr_GetIl2CppType_Public_CType_0;

		// Token: 0x04000770 RID: 1904
		private static readonly IntPtr NativeMethodInfoPtr_getClass_Public_AggregateSymbol_0;

		// Token: 0x04000771 RID: 1905
		private static readonly IntPtr NativeMethodInfoPtr_getEvent_Public_EventSymbol_0;

		// Token: 0x04000772 RID: 1906
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
