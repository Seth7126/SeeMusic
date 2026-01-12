using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000049 RID: 73
	[StructLayout(2)]
	public struct ManipulatorActivationFilter
	{
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000312 RID: 786 RVA: 0x0000FD18 File Offset: 0x0000DF18
		// (set) Token: 0x06000313 RID: 787 RVA: 0x0000FD5C File Offset: 0x0000DF5C
		public unsafe MouseButton button
		{
			[CallerCount(132)]
			[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManipulatorActivationFilter.NativeMethodInfoPtr_get_button_Public_get_MouseButton_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 34268, RefRangeEnd = 34286, XrefRangeStart = 34268, XrefRangeEnd = 34286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManipulatorActivationFilter.NativeMethodInfoPtr_set_button_Public_set_Void_MouseButton_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000314 RID: 788 RVA: 0x0000FDA4 File Offset: 0x0000DFA4
		// (set) Token: 0x06000320 RID: 800 RVA: 0x00003789 File Offset: 0x00001989
		public unsafe EventModifiers modifiers
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManipulatorActivationFilter.NativeMethodInfoPtr_get_modifiers_Public_get_EventModifiers_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000315 RID: 789 RVA: 0x0000FDE8 File Offset: 0x0000DFE8
		// (set) Token: 0x06000321 RID: 801 RVA: 0x00003789 File Offset: 0x00001989
		public unsafe int clickCount
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManipulatorActivationFilter.NativeMethodInfoPtr_get_clickCount_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000FE2C File Offset: 0x0000E02C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623570, XrefRangeEnd = 623573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManipulatorActivationFilter.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000FE84 File Offset: 0x0000E084
		[CallerCount(0)]
		public unsafe bool Equals(ManipulatorActivationFilter other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManipulatorActivationFilter.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ManipulatorActivationFilter_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000FED8 File Offset: 0x0000E0D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623573, XrefRangeEnd = 623576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManipulatorActivationFilter.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000FF1C File Offset: 0x0000E11C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623576, XrefRangeEnd = 623582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Matches(IMouseEvent e)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManipulatorActivationFilter.NativeMethodInfoPtr_Matches_Public_Boolean_IMouseEvent_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0000FF74 File Offset: 0x0000E174
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 623592, RefRangeEnd = 623593, XrefRangeStart = 623582, XrefRangeEnd = 623592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasModifiers(IMouseEvent e)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManipulatorActivationFilter.NativeMethodInfoPtr_HasModifiers_Private_Boolean_IMouseEvent_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0000FFCC File Offset: 0x0000E1CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623593, XrefRangeEnd = 623599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Matches(IPointerEvent e)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManipulatorActivationFilter.NativeMethodInfoPtr_Matches_Public_Boolean_IPointerEvent_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00010024 File Offset: 0x0000E224
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 623609, RefRangeEnd = 623610, XrefRangeStart = 623599, XrefRangeEnd = 623609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasModifiers(IPointerEvent e)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManipulatorActivationFilter.NativeMethodInfoPtr_HasModifiers_Private_Boolean_IPointerEvent_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0001007C File Offset: 0x0000E27C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 623610, RefRangeEnd = 623612, XrefRangeStart = 623610, XrefRangeEnd = 623610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchModifiers(bool alt, bool ctrl, bool shift, bool command)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alt;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ctrl;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shift;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref command;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManipulatorActivationFilter.NativeMethodInfoPtr_MatchModifiers_Private_Boolean_Boolean_Boolean_Boolean_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00010108 File Offset: 0x0000E308
		// Note: this type is marked as 'beforefieldinit'.
		static ManipulatorActivationFilter()
		{
			Il2CppClassPointerStore<ManipulatorActivationFilter>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ManipulatorActivationFilter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ManipulatorActivationFilter>.NativeClassPtr);
			ManipulatorActivationFilter.NativeFieldInfoPtr_field_Private_MouseButton_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ManipulatorActivationFilter>.NativeClassPtr, "<button>k__BackingField");
			ManipulatorActivationFilter.NativeFieldInfoPtr_field_Private_EventModifiers_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ManipulatorActivationFilter>.NativeClassPtr, "<modifiers>k__BackingField");
			ManipulatorActivationFilter.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ManipulatorActivationFilter>.NativeClassPtr, "<clickCount>k__BackingField");
			ManipulatorActivationFilter.NativeMethodInfoPtr_get_button_Public_get_MouseButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManipulatorActivationFilter>.NativeClassPtr, 100663628);
			ManipulatorActivationFilter.NativeMethodInfoPtr_set_button_Public_set_Void_MouseButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManipulatorActivationFilter>.NativeClassPtr, 100663629);
			ManipulatorActivationFilter.NativeMethodInfoPtr_get_modifiers_Public_get_EventModifiers_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManipulatorActivationFilter>.NativeClassPtr, 100663630);
			ManipulatorActivationFilter.NativeMethodInfoPtr_get_clickCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManipulatorActivationFilter>.NativeClassPtr, 100663631);
			ManipulatorActivationFilter.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManipulatorActivationFilter>.NativeClassPtr, 100663632);
			ManipulatorActivationFilter.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ManipulatorActivationFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManipulatorActivationFilter>.NativeClassPtr, 100663633);
			ManipulatorActivationFilter.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManipulatorActivationFilter>.NativeClassPtr, 100663634);
			ManipulatorActivationFilter.NativeMethodInfoPtr_Matches_Public_Boolean_IMouseEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManipulatorActivationFilter>.NativeClassPtr, 100663635);
			ManipulatorActivationFilter.NativeMethodInfoPtr_HasModifiers_Private_Boolean_IMouseEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManipulatorActivationFilter>.NativeClassPtr, 100663636);
			ManipulatorActivationFilter.NativeMethodInfoPtr_Matches_Public_Boolean_IPointerEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManipulatorActivationFilter>.NativeClassPtr, 100663637);
			ManipulatorActivationFilter.NativeMethodInfoPtr_HasModifiers_Private_Boolean_IPointerEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManipulatorActivationFilter>.NativeClassPtr, 100663638);
			ManipulatorActivationFilter.NativeMethodInfoPtr_MatchModifiers_Private_Boolean_Boolean_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManipulatorActivationFilter>.NativeClassPtr, 100663639);
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00010264 File Offset: 0x0000E464
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ManipulatorActivationFilter>.NativeClassPtr, ref this));
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00010278 File Offset: 0x0000E478
		public static bool operator ==(ManipulatorActivationFilter filter1, ManipulatorActivationFilter filter2)
		{
			return filter1.Equals(filter2);
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00010294 File Offset: 0x0000E494
		public static bool operator !=(ManipulatorActivationFilter filter1, ManipulatorActivationFilter filter2)
		{
			return !(filter1 == filter2);
		}

		// Token: 0x04000211 RID: 529
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MouseButton_0;

		// Token: 0x04000212 RID: 530
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_EventModifiers_0;

		// Token: 0x04000213 RID: 531
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000214 RID: 532
		private static readonly IntPtr NativeMethodInfoPtr_get_button_Public_get_MouseButton_0;

		// Token: 0x04000215 RID: 533
		private static readonly IntPtr NativeMethodInfoPtr_set_button_Public_set_Void_MouseButton_0;

		// Token: 0x04000216 RID: 534
		private static readonly IntPtr NativeMethodInfoPtr_get_modifiers_Public_get_EventModifiers_0;

		// Token: 0x04000217 RID: 535
		private static readonly IntPtr NativeMethodInfoPtr_get_clickCount_Public_get_Int32_0;

		// Token: 0x04000218 RID: 536
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000219 RID: 537
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ManipulatorActivationFilter_0;

		// Token: 0x0400021A RID: 538
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400021B RID: 539
		private static readonly IntPtr NativeMethodInfoPtr_Matches_Public_Boolean_IMouseEvent_0;

		// Token: 0x0400021C RID: 540
		private static readonly IntPtr NativeMethodInfoPtr_HasModifiers_Private_Boolean_IMouseEvent_0;

		// Token: 0x0400021D RID: 541
		private static readonly IntPtr NativeMethodInfoPtr_Matches_Public_Boolean_IPointerEvent_0;

		// Token: 0x0400021E RID: 542
		private static readonly IntPtr NativeMethodInfoPtr_HasModifiers_Private_Boolean_IPointerEvent_0;

		// Token: 0x0400021F RID: 543
		private static readonly IntPtr NativeMethodInfoPtr_MatchModifiers_Private_Boolean_Boolean_Boolean_Boolean_Boolean_0;

		// Token: 0x04000220 RID: 544
		[FieldOffset(0)]
		public MouseButton field_Private_MouseButton_0;

		// Token: 0x04000221 RID: 545
		[FieldOffset(4)]
		public EventModifiers field_Private_EventModifiers_0;

		// Token: 0x04000222 RID: 546
		[FieldOffset(8)]
		public int field_Private_Int32_0;
	}
}
