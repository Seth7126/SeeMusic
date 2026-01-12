using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020002AF RID: 687
	public class StyleVariableContext : Object
	{
		// Token: 0x060024FF RID: 9471 RVA: 0x000AEFD4 File Offset: 0x000AD1D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662200, RefRangeEnd = 662201, XrefRangeStart = 662186, XrefRangeEnd = 662200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(StyleVariable sv)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(sv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableContext.NativeMethodInfoPtr_Add_Public_Void_StyleVariable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002500 RID: 9472 RVA: 0x000AF034 File Offset: 0x000AD234
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662212, RefRangeEnd = 662213, XrefRangeStart = 662201, XrefRangeEnd = 662212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddInitialRange(StyleVariableContext other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableContext.NativeMethodInfoPtr_AddInitialRange_Public_Void_StyleVariableContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002501 RID: 9473 RVA: 0x000AF090 File Offset: 0x000AD290
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662217, RefRangeEnd = 662218, XrefRangeStart = 662213, XrefRangeEnd = 662217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableContext.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002502 RID: 9474 RVA: 0x000AF0D4 File Offset: 0x000AD2D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662234, RefRangeEnd = 662235, XrefRangeStart = 662218, XrefRangeEnd = 662234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleVariableContext()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleVariableContext>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableContext.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002503 RID: 9475 RVA: 0x000AF120 File Offset: 0x000AD320
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662251, RefRangeEnd = 662252, XrefRangeStart = 662235, XrefRangeEnd = 662251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleVariableContext(StyleVariableContext other)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleVariableContext>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableContext.NativeMethodInfoPtr__ctor_Public_Void_StyleVariableContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002504 RID: 9476 RVA: 0x000AF184 File Offset: 0x000AD384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662252, XrefRangeEnd = 662257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryFindVariable(string name, out StyleVariable v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StyleVariableContext.NativeMethodInfoPtr_TryFindVariable_Public_Boolean_String_byref_StyleVariable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			v = ((intPtr4 == 0) ? null : new StyleVariable(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06002505 RID: 9477 RVA: 0x000AF21C File Offset: 0x000AD41C
		[CallerCount(37)]
		[CachedScanResults(RefRangeStart = 659993, RefRangeEnd = 660030, XrefRangeStart = 659993, XrefRangeEnd = 660030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetVariableHash()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableContext.NativeMethodInfoPtr_GetVariableHash_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002506 RID: 9478 RVA: 0x000AF26C File Offset: 0x000AD46C
		// Note: this type is marked as 'beforefieldinit'.
		static StyleVariableContext()
		{
			Il2CppClassPointerStore<StyleVariableContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleVariableContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleVariableContext>.NativeClassPtr);
			StyleVariableContext.NativeFieldInfoPtr_none = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleVariableContext>.NativeClassPtr, "none");
			StyleVariableContext.NativeFieldInfoPtr_m_VariableHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleVariableContext>.NativeClassPtr, "m_VariableHash");
			StyleVariableContext.NativeFieldInfoPtr_m_Variables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleVariableContext>.NativeClassPtr, "m_Variables");
			StyleVariableContext.NativeFieldInfoPtr_m_SortedHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleVariableContext>.NativeClassPtr, "m_SortedHash");
			StyleVariableContext.NativeMethodInfoPtr_Add_Public_Void_StyleVariable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableContext>.NativeClassPtr, 100667656);
			StyleVariableContext.NativeMethodInfoPtr_AddInitialRange_Public_Void_StyleVariableContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableContext>.NativeClassPtr, 100667657);
			StyleVariableContext.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableContext>.NativeClassPtr, 100667658);
			StyleVariableContext.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableContext>.NativeClassPtr, 100667659);
			StyleVariableContext.NativeMethodInfoPtr__ctor_Public_Void_StyleVariableContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableContext>.NativeClassPtr, 100667660);
			StyleVariableContext.NativeMethodInfoPtr_TryFindVariable_Public_Boolean_String_byref_StyleVariable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableContext>.NativeClassPtr, 100667661);
			StyleVariableContext.NativeMethodInfoPtr_GetVariableHash_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableContext>.NativeClassPtr, 100667662);
		}

		// Token: 0x06002507 RID: 9479 RVA: 0x000022B4 File Offset: 0x000004B4
		public StyleVariableContext(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06002508 RID: 9480 RVA: 0x000AF378 File Offset: 0x000AD578
		// (set) Token: 0x06002509 RID: 9481 RVA: 0x000AF3A3 File Offset: 0x000AD5A3
		public unsafe static StyleVariableContext none
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StyleVariableContext.NativeFieldInfoPtr_none, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleVariableContext>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StyleVariableContext.NativeFieldInfoPtr_none, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x0600250A RID: 9482 RVA: 0x000AF3B8 File Offset: 0x000AD5B8
		// (set) Token: 0x0600250B RID: 9483 RVA: 0x000AF3E0 File Offset: 0x000AD5E0
		public unsafe int m_VariableHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableContext.NativeFieldInfoPtr_m_VariableHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableContext.NativeFieldInfoPtr_m_VariableHash)) = value;
			}
		}

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x0600250C RID: 9484 RVA: 0x000AF404 File Offset: 0x000AD604
		// (set) Token: 0x0600250D RID: 9485 RVA: 0x000AF438 File Offset: 0x000AD638
		public unsafe List<StyleVariable> m_Variables
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableContext.NativeFieldInfoPtr_m_Variables);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StyleVariable>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableContext.NativeFieldInfoPtr_m_Variables), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x0600250E RID: 9486 RVA: 0x000AF460 File Offset: 0x000AD660
		// (set) Token: 0x0600250F RID: 9487 RVA: 0x000AF494 File Offset: 0x000AD694
		public unsafe List<int> m_SortedHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableContext.NativeFieldInfoPtr_m_SortedHash);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableContext.NativeFieldInfoPtr_m_SortedHash), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001A1A RID: 6682
		private static readonly IntPtr NativeFieldInfoPtr_none;

		// Token: 0x04001A1B RID: 6683
		private static readonly IntPtr NativeFieldInfoPtr_m_VariableHash;

		// Token: 0x04001A1C RID: 6684
		private static readonly IntPtr NativeFieldInfoPtr_m_Variables;

		// Token: 0x04001A1D RID: 6685
		private static readonly IntPtr NativeFieldInfoPtr_m_SortedHash;

		// Token: 0x04001A1E RID: 6686
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_StyleVariable_0;

		// Token: 0x04001A1F RID: 6687
		private static readonly IntPtr NativeMethodInfoPtr_AddInitialRange_Public_Void_StyleVariableContext_0;

		// Token: 0x04001A20 RID: 6688
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04001A21 RID: 6689
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001A22 RID: 6690
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StyleVariableContext_0;

		// Token: 0x04001A23 RID: 6691
		private static readonly IntPtr NativeMethodInfoPtr_TryFindVariable_Public_Boolean_String_byref_StyleVariable_0;

		// Token: 0x04001A24 RID: 6692
		private static readonly IntPtr NativeMethodInfoPtr_GetVariableHash_Public_Int32_0;
	}
}
