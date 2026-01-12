using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200004E RID: 78
	public class MouseManipulator : Manipulator
	{
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000337 RID: 823 RVA: 0x00010744 File Offset: 0x0000E944
		// (set) Token: 0x06000338 RID: 824 RVA: 0x0001079C File Offset: 0x0000E99C
		public unsafe List<ManipulatorActivationFilter> activators
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseManipulator.NativeMethodInfoPtr_get_activators_Public_get_List_1_ManipulatorActivationFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ManipulatorActivationFilter>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseManipulator.NativeMethodInfoPtr_set_activators_Private_set_Void_List_1_ManipulatorActivationFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000339 RID: 825 RVA: 0x000107F8 File Offset: 0x0000E9F8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 623696, RefRangeEnd = 623700, XrefRangeStart = 623687, XrefRangeEnd = 623696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MouseManipulator()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MouseManipulator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseManipulator.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00010844 File Offset: 0x0000EA44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 623724, RefRangeEnd = 623725, XrefRangeStart = 623700, XrefRangeEnd = 623724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanStartManipulation(IMouseEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseManipulator.NativeMethodInfoPtr_CanStartManipulation_Protected_Boolean_IMouseEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600033B RID: 827 RVA: 0x000108AC File Offset: 0x0000EAAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623725, XrefRangeEnd = 623728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanStopManipulation(IMouseEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseManipulator.NativeMethodInfoPtr_CanStopManipulation_Protected_Boolean_IMouseEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00010914 File Offset: 0x0000EB14
		// Note: this type is marked as 'beforefieldinit'.
		static MouseManipulator()
		{
			Il2CppClassPointerStore<MouseManipulator>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "MouseManipulator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MouseManipulator>.NativeClassPtr);
			MouseManipulator.NativeFieldInfoPtr_field_Private_List_1_ManipulatorActivationFilter_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MouseManipulator>.NativeClassPtr, "<activators>k__BackingField");
			MouseManipulator.NativeFieldInfoPtr_m_currentActivator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MouseManipulator>.NativeClassPtr, "m_currentActivator");
			MouseManipulator.NativeMethodInfoPtr_get_activators_Public_get_List_1_ManipulatorActivationFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseManipulator>.NativeClassPtr, 100663649);
			MouseManipulator.NativeMethodInfoPtr_set_activators_Private_set_Void_List_1_ManipulatorActivationFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseManipulator>.NativeClassPtr, 100663650);
			MouseManipulator.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseManipulator>.NativeClassPtr, 100663651);
			MouseManipulator.NativeMethodInfoPtr_CanStartManipulation_Protected_Boolean_IMouseEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseManipulator>.NativeClassPtr, 100663652);
			MouseManipulator.NativeMethodInfoPtr_CanStopManipulation_Protected_Boolean_IMouseEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseManipulator>.NativeClassPtr, 100663653);
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000FB70 File Offset: 0x0000DD70
		public MouseManipulator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600033E RID: 830 RVA: 0x000109D0 File Offset: 0x0000EBD0
		// (set) Token: 0x0600033F RID: 831 RVA: 0x00010A04 File Offset: 0x0000EC04
		public unsafe List<ManipulatorActivationFilter> field_Private_List_1_ManipulatorActivationFilter_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MouseManipulator.NativeFieldInfoPtr_field_Private_List_1_ManipulatorActivationFilter_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ManipulatorActivationFilter>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MouseManipulator.NativeFieldInfoPtr_field_Private_List_1_ManipulatorActivationFilter_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000340 RID: 832 RVA: 0x00010A2C File Offset: 0x0000EC2C
		// (set) Token: 0x06000341 RID: 833 RVA: 0x00010A54 File Offset: 0x0000EC54
		public unsafe ManipulatorActivationFilter m_currentActivator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MouseManipulator.NativeFieldInfoPtr_m_currentActivator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MouseManipulator.NativeFieldInfoPtr_m_currentActivator)) = value;
			}
		}

		// Token: 0x04000231 RID: 561
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_ManipulatorActivationFilter_0;

		// Token: 0x04000232 RID: 562
		private static readonly IntPtr NativeFieldInfoPtr_m_currentActivator;

		// Token: 0x04000233 RID: 563
		private static readonly IntPtr NativeMethodInfoPtr_get_activators_Public_get_List_1_ManipulatorActivationFilter_0;

		// Token: 0x04000234 RID: 564
		private static readonly IntPtr NativeMethodInfoPtr_set_activators_Private_set_Void_List_1_ManipulatorActivationFilter_0;

		// Token: 0x04000235 RID: 565
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04000236 RID: 566
		private static readonly IntPtr NativeMethodInfoPtr_CanStartManipulation_Protected_Boolean_IMouseEvent_0;

		// Token: 0x04000237 RID: 567
		private static readonly IntPtr NativeMethodInfoPtr_CanStopManipulation_Protected_Boolean_IMouseEvent_0;
	}
}
