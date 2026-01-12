using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace UnityEngine.Rendering
{
	// Token: 0x020000CE RID: 206
	public class DebugUI : Object
	{
		// Token: 0x060009F7 RID: 2551 RVA: 0x0002FFD8 File Offset: 0x0002E1D8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugUI()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x00030023 File Offset: 0x0002E223
		// Note: this type is marked as 'beforefieldinit'.
		static DebugUI()
		{
			Il2CppClassPointerStore<DebugUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "DebugUI");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI>.NativeClassPtr);
			DebugUI.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, 100664302);
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public DebugUI(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000747 RID: 1863
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000CF RID: 207
		public class Container : DebugUI.Widget
		{
			// Token: 0x170002C2 RID: 706
			// (get) Token: 0x060009FA RID: 2554 RVA: 0x0003005C File Offset: 0x0002E25C
			// (set) Token: 0x060009FB RID: 2555 RVA: 0x000300B4 File Offset: 0x0002E2B4
			public unsafe virtual ObservableList<DebugUI.Widget> children
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Container.NativeMethodInfoPtr_get_children_Public_Virtual_Final_New_get_ObservableList_1_Widget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObservableList<DebugUI.Widget>>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Container.NativeMethodInfoPtr_set_children_Private_set_Void_ObservableList_1_Widget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170002C3 RID: 707
			// (get) Token: 0x060009FC RID: 2556 RVA: 0x00030110 File Offset: 0x0002E310
			// (set) Token: 0x060009FD RID: 2557 RVA: 0x00030174 File Offset: 0x0002E374
			public unsafe override DebugUI.Panel panel
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.Container.NativeMethodInfoPtr_get_panel_Public_Virtual_get_Panel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Panel>(intPtr3) : null;
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930142, XrefRangeEnd = 930160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.Container.NativeMethodInfoPtr_set_panel_Internal_Virtual_set_Void_Panel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x060009FE RID: 2558 RVA: 0x000301D8 File Offset: 0x0002E3D8
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 930185, RefRangeEnd = 930197, XrefRangeStart = 930160, XrefRangeEnd = 930185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Container()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.Container>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Container.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060009FF RID: 2559 RVA: 0x00030224 File Offset: 0x0002E424
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930197, XrefRangeEnd = 930214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Container(string displayName, ObservableList<DebugUI.Widget> children)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.Container>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(displayName);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(children);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Container.NativeMethodInfoPtr__ctor_Public_Void_String_ObservableList_1_Widget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A00 RID: 2560 RVA: 0x000302A0 File Offset: 0x0002E4A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930214, XrefRangeEnd = 930241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void GenerateQueryPath()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.Container.NativeMethodInfoPtr_GenerateQueryPath_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A01 RID: 2561 RVA: 0x000302F0 File Offset: 0x0002E4F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930241, XrefRangeEnd = 930242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void OnItemAdded(ObservableList<DebugUI.Widget> sender, ListChangedEventArgs<DebugUI.Widget> e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.Container.NativeMethodInfoPtr_OnItemAdded_Protected_Virtual_New_Void_ObservableList_1_Widget_ListChangedEventArgs_1_Widget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A02 RID: 2562 RVA: 0x0003036C File Offset: 0x0002E56C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930242, XrefRangeEnd = 930243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void OnItemRemoved(ObservableList<DebugUI.Widget> sender, ListChangedEventArgs<DebugUI.Widget> e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.Container.NativeMethodInfoPtr_OnItemRemoved_Protected_Virtual_New_Void_ObservableList_1_Widget_ListChangedEventArgs_1_Widget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A03 RID: 2563 RVA: 0x000303E8 File Offset: 0x0002E5E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930243, XrefRangeEnd = 930260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.Container.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000A04 RID: 2564 RVA: 0x00030444 File Offset: 0x0002E644
			// Note: this type is marked as 'beforefieldinit'.
			static Container()
			{
				Il2CppClassPointerStore<DebugUI.Container>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "Container");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.Container>.NativeClassPtr);
				DebugUI.Container.NativeFieldInfoPtr_field_Private_ObservableList_1_Widget_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Container>.NativeClassPtr, "<children>k__BackingField");
				DebugUI.Container.NativeMethodInfoPtr_get_children_Public_Virtual_Final_New_get_ObservableList_1_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Container>.NativeClassPtr, 100664303);
				DebugUI.Container.NativeMethodInfoPtr_set_children_Private_set_Void_ObservableList_1_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Container>.NativeClassPtr, 100664304);
				DebugUI.Container.NativeMethodInfoPtr_get_panel_Public_Virtual_get_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Container>.NativeClassPtr, 100664305);
				DebugUI.Container.NativeMethodInfoPtr_set_panel_Internal_Virtual_set_Void_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Container>.NativeClassPtr, 100664306);
				DebugUI.Container.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Container>.NativeClassPtr, 100664307);
				DebugUI.Container.NativeMethodInfoPtr__ctor_Public_Void_String_ObservableList_1_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Container>.NativeClassPtr, 100664308);
				DebugUI.Container.NativeMethodInfoPtr_GenerateQueryPath_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Container>.NativeClassPtr, 100664309);
				DebugUI.Container.NativeMethodInfoPtr_OnItemAdded_Protected_Virtual_New_Void_ObservableList_1_Widget_ListChangedEventArgs_1_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Container>.NativeClassPtr, 100664310);
				DebugUI.Container.NativeMethodInfoPtr_OnItemRemoved_Protected_Virtual_New_Void_ObservableList_1_Widget_ListChangedEventArgs_1_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Container>.NativeClassPtr, 100664311);
				DebugUI.Container.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Container>.NativeClassPtr, 100664312);
			}

			// Token: 0x06000A05 RID: 2565 RVA: 0x0003054B File Offset: 0x0002E74B
			public Container(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002C1 RID: 705
			// (get) Token: 0x06000A06 RID: 2566 RVA: 0x00030554 File Offset: 0x0002E754
			// (set) Token: 0x06000A07 RID: 2567 RVA: 0x00030588 File Offset: 0x0002E788
			public unsafe ObservableList<DebugUI.Widget> field_Private_ObservableList_1_Widget_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Container.NativeFieldInfoPtr_field_Private_ObservableList_1_Widget_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableList<DebugUI.Widget>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Container.NativeFieldInfoPtr_field_Private_ObservableList_1_Widget_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000748 RID: 1864
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_ObservableList_1_Widget_0;

			// Token: 0x04000749 RID: 1865
			private static readonly IntPtr NativeMethodInfoPtr_get_children_Public_Virtual_Final_New_get_ObservableList_1_Widget_0;

			// Token: 0x0400074A RID: 1866
			private static readonly IntPtr NativeMethodInfoPtr_set_children_Private_set_Void_ObservableList_1_Widget_0;

			// Token: 0x0400074B RID: 1867
			private static readonly IntPtr NativeMethodInfoPtr_get_panel_Public_Virtual_get_Panel_0;

			// Token: 0x0400074C RID: 1868
			private static readonly IntPtr NativeMethodInfoPtr_set_panel_Internal_Virtual_set_Void_Panel_0;

			// Token: 0x0400074D RID: 1869
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400074E RID: 1870
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_ObservableList_1_Widget_0;

			// Token: 0x0400074F RID: 1871
			private static readonly IntPtr NativeMethodInfoPtr_GenerateQueryPath_Internal_Virtual_Void_0;

			// Token: 0x04000750 RID: 1872
			private static readonly IntPtr NativeMethodInfoPtr_OnItemAdded_Protected_Virtual_New_Void_ObservableList_1_Widget_ListChangedEventArgs_1_Widget_0;

			// Token: 0x04000751 RID: 1873
			private static readonly IntPtr NativeMethodInfoPtr_OnItemRemoved_Protected_Virtual_New_Void_ObservableList_1_Widget_ListChangedEventArgs_1_Widget_0;

			// Token: 0x04000752 RID: 1874
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
		}

		// Token: 0x020000D0 RID: 208
		public class Foldout : DebugUI.Container
		{
			// Token: 0x170002C9 RID: 713
			// (get) Token: 0x06000A08 RID: 2568 RVA: 0x000305B0 File Offset: 0x0002E7B0
			public unsafe bool isReadOnly
			{
				[CallerCount(256)]
				[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Foldout.NativeMethodInfoPtr_get_isReadOnly_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170002CA RID: 714
			// (get) Token: 0x06000A09 RID: 2569 RVA: 0x00030600 File Offset: 0x0002E800
			// (set) Token: 0x06000A0A RID: 2570 RVA: 0x00030658 File Offset: 0x0002E858
			public unsafe Il2CppStringArray columnLabels
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Foldout.NativeMethodInfoPtr_get_columnLabels_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Foldout.NativeMethodInfoPtr_set_columnLabels_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170002CB RID: 715
			// (get) Token: 0x06000A0B RID: 2571 RVA: 0x000306B4 File Offset: 0x0002E8B4
			// (set) Token: 0x06000A0C RID: 2572 RVA: 0x0003070C File Offset: 0x0002E90C
			public unsafe Il2CppStringArray columnTooltips
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Foldout.NativeMethodInfoPtr_get_columnTooltips_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Foldout.NativeMethodInfoPtr_set_columnTooltips_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000A0D RID: 2573 RVA: 0x00030768 File Offset: 0x0002E968
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 930261, RefRangeEnd = 930270, XrefRangeStart = 930260, XrefRangeEnd = 930261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Foldout()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Foldout.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A0E RID: 2574 RVA: 0x000307B4 File Offset: 0x0002E9B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930270, XrefRangeEnd = 930289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Foldout(string displayName, ObservableList<DebugUI.Widget> children, Il2CppStringArray columnLabels = null, Il2CppStringArray columnTooltips = null)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(displayName);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(children);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(columnLabels);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(columnTooltips);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Foldout.NativeMethodInfoPtr__ctor_Public_Void_String_ObservableList_1_Widget_Il2CppStringArray_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A0F RID: 2575 RVA: 0x00030860 File Offset: 0x0002EA60
			[CallerCount(0)]
			public unsafe bool GetValue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Foldout.NativeMethodInfoPtr_GetValue_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000A10 RID: 2576 RVA: 0x000308B0 File Offset: 0x0002EAB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930289, XrefRangeEnd = 930292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual Object UnityEngine_Rendering_DebugUI_IValueField_GetValue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Foldout.NativeMethodInfoPtr_UnityEngine_Rendering_DebugUI_IValueField_GetValue_Private_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000A11 RID: 2577 RVA: 0x00030908 File Offset: 0x0002EB08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930292, XrefRangeEnd = 930295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void SetValue(Object value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Foldout.NativeMethodInfoPtr_SetValue_Public_Virtual_Final_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000A12 RID: 2578 RVA: 0x00030964 File Offset: 0x0002EB64
			[CallerCount(0)]
			public unsafe virtual Object ValidateValue(Object value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Foldout.NativeMethodInfoPtr_ValidateValue_Public_Virtual_Final_New_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000A13 RID: 2579 RVA: 0x000309D4 File Offset: 0x0002EBD4
			[CallerCount(0)]
			public unsafe void SetValue(bool value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Foldout.NativeMethodInfoPtr_SetValue_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000A14 RID: 2580 RVA: 0x00030A28 File Offset: 0x0002EC28
			// Note: this type is marked as 'beforefieldinit'.
			static Foldout()
			{
				Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "Foldout");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr);
				DebugUI.Foldout.NativeFieldInfoPtr_opened = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr, "opened");
				DebugUI.Foldout.NativeFieldInfoPtr_isHeader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr, "isHeader");
				DebugUI.Foldout.NativeFieldInfoPtr_contextMenuItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr, "contextMenuItems");
				DebugUI.Foldout.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr, "<columnLabels>k__BackingField");
				DebugUI.Foldout.NativeFieldInfoPtr_field_Private_Il2CppStringArray_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr, "<columnTooltips>k__BackingField");
				DebugUI.Foldout.NativeMethodInfoPtr_get_isReadOnly_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr, 100664313);
				DebugUI.Foldout.NativeMethodInfoPtr_get_columnLabels_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr, 100664314);
				DebugUI.Foldout.NativeMethodInfoPtr_set_columnLabels_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr, 100664315);
				DebugUI.Foldout.NativeMethodInfoPtr_get_columnTooltips_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr, 100664316);
				DebugUI.Foldout.NativeMethodInfoPtr_set_columnTooltips_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr, 100664317);
				DebugUI.Foldout.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr, 100664318);
				DebugUI.Foldout.NativeMethodInfoPtr__ctor_Public_Void_String_ObservableList_1_Widget_Il2CppStringArray_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr, 100664319);
				DebugUI.Foldout.NativeMethodInfoPtr_GetValue_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr, 100664320);
				DebugUI.Foldout.NativeMethodInfoPtr_UnityEngine_Rendering_DebugUI_IValueField_GetValue_Private_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr, 100664321);
				DebugUI.Foldout.NativeMethodInfoPtr_SetValue_Public_Virtual_Final_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr, 100664322);
				DebugUI.Foldout.NativeMethodInfoPtr_ValidateValue_Public_Virtual_Final_New_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr, 100664323);
				DebugUI.Foldout.NativeMethodInfoPtr_SetValue_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr, 100664324);
			}

			// Token: 0x06000A15 RID: 2581 RVA: 0x00030BA7 File Offset: 0x0002EDA7
			public Foldout(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002C4 RID: 708
			// (get) Token: 0x06000A16 RID: 2582 RVA: 0x00030BB0 File Offset: 0x0002EDB0
			// (set) Token: 0x06000A17 RID: 2583 RVA: 0x00030BD8 File Offset: 0x0002EDD8
			public unsafe bool opened
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Foldout.NativeFieldInfoPtr_opened);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Foldout.NativeFieldInfoPtr_opened)) = value;
				}
			}

			// Token: 0x170002C5 RID: 709
			// (get) Token: 0x06000A18 RID: 2584 RVA: 0x00030BFC File Offset: 0x0002EDFC
			// (set) Token: 0x06000A19 RID: 2585 RVA: 0x00030C24 File Offset: 0x0002EE24
			public unsafe bool isHeader
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Foldout.NativeFieldInfoPtr_isHeader);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Foldout.NativeFieldInfoPtr_isHeader)) = value;
				}
			}

			// Token: 0x170002C6 RID: 710
			// (get) Token: 0x06000A1A RID: 2586 RVA: 0x00030C48 File Offset: 0x0002EE48
			// (set) Token: 0x06000A1B RID: 2587 RVA: 0x00030C7C File Offset: 0x0002EE7C
			public unsafe List<DebugUI.Foldout.ContextMenuItem> contextMenuItems
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Foldout.NativeFieldInfoPtr_contextMenuItems);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DebugUI.Foldout.ContextMenuItem>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Foldout.NativeFieldInfoPtr_contextMenuItems), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002C7 RID: 711
			// (get) Token: 0x06000A1C RID: 2588 RVA: 0x00030CA4 File Offset: 0x0002EEA4
			// (set) Token: 0x06000A1D RID: 2589 RVA: 0x00030CD8 File Offset: 0x0002EED8
			public unsafe Il2CppStringArray field_Private_Il2CppStringArray_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Foldout.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Foldout.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002C8 RID: 712
			// (get) Token: 0x06000A1E RID: 2590 RVA: 0x00030D00 File Offset: 0x0002EF00
			// (set) Token: 0x06000A1F RID: 2591 RVA: 0x00030D34 File Offset: 0x0002EF34
			public unsafe Il2CppStringArray field_Private_Il2CppStringArray_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Foldout.NativeFieldInfoPtr_field_Private_Il2CppStringArray_1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Foldout.NativeFieldInfoPtr_field_Private_Il2CppStringArray_1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000753 RID: 1875
			private static readonly IntPtr NativeFieldInfoPtr_opened;

			// Token: 0x04000754 RID: 1876
			private static readonly IntPtr NativeFieldInfoPtr_isHeader;

			// Token: 0x04000755 RID: 1877
			private static readonly IntPtr NativeFieldInfoPtr_contextMenuItems;

			// Token: 0x04000756 RID: 1878
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStringArray_0;

			// Token: 0x04000757 RID: 1879
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStringArray_1;

			// Token: 0x04000758 RID: 1880
			private static readonly IntPtr NativeMethodInfoPtr_get_isReadOnly_Public_get_Boolean_0;

			// Token: 0x04000759 RID: 1881
			private static readonly IntPtr NativeMethodInfoPtr_get_columnLabels_Public_get_Il2CppStringArray_0;

			// Token: 0x0400075A RID: 1882
			private static readonly IntPtr NativeMethodInfoPtr_set_columnLabels_Public_set_Void_Il2CppStringArray_0;

			// Token: 0x0400075B RID: 1883
			private static readonly IntPtr NativeMethodInfoPtr_get_columnTooltips_Public_get_Il2CppStringArray_0;

			// Token: 0x0400075C RID: 1884
			private static readonly IntPtr NativeMethodInfoPtr_set_columnTooltips_Public_set_Void_Il2CppStringArray_0;

			// Token: 0x0400075D RID: 1885
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400075E RID: 1886
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_ObservableList_1_Widget_Il2CppStringArray_Il2CppStringArray_0;

			// Token: 0x0400075F RID: 1887
			private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Boolean_0;

			// Token: 0x04000760 RID: 1888
			private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_Rendering_DebugUI_IValueField_GetValue_Private_Virtual_Final_New_Object_0;

			// Token: 0x04000761 RID: 1889
			private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Virtual_Final_New_Void_Object_0;

			// Token: 0x04000762 RID: 1890
			private static readonly IntPtr NativeMethodInfoPtr_ValidateValue_Public_Virtual_Final_New_Object_Object_0;

			// Token: 0x04000763 RID: 1891
			private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Void_Boolean_0;

			// Token: 0x020000D1 RID: 209
			public sealed class ContextMenuItem : ValueType
			{
				// Token: 0x06000A20 RID: 2592 RVA: 0x00030D5C File Offset: 0x0002EF5C
				// Note: this type is marked as 'beforefieldinit'.
				static ContextMenuItem()
				{
					Il2CppClassPointerStore<DebugUI.Foldout.ContextMenuItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI.Foldout>.NativeClassPtr, "ContextMenuItem");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.Foldout.ContextMenuItem>.NativeClassPtr);
					DebugUI.Foldout.ContextMenuItem.NativeFieldInfoPtr_displayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Foldout.ContextMenuItem>.NativeClassPtr, "displayName");
					DebugUI.Foldout.ContextMenuItem.NativeFieldInfoPtr_action = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Foldout.ContextMenuItem>.NativeClassPtr, "action");
				}

				// Token: 0x06000A21 RID: 2593 RVA: 0x0000415B File Offset: 0x0000235B
				public ContextMenuItem(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x06000A22 RID: 2594 RVA: 0x00030DAF File Offset: 0x0002EFAF
				public ContextMenuItem()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.Foldout.ContextMenuItem>.NativeClassPtr))
				{
				}

				// Token: 0x170002CC RID: 716
				// (get) Token: 0x06000A23 RID: 2595 RVA: 0x00030DC4 File Offset: 0x0002EFC4
				// (set) Token: 0x06000A24 RID: 2596 RVA: 0x00030DED File Offset: 0x0002EFED
				public unsafe string displayName
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Foldout.ContextMenuItem.NativeFieldInfoPtr_displayName);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Foldout.ContextMenuItem.NativeFieldInfoPtr_displayName), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x170002CD RID: 717
				// (get) Token: 0x06000A25 RID: 2597 RVA: 0x00030E14 File Offset: 0x0002F014
				// (set) Token: 0x06000A26 RID: 2598 RVA: 0x00030E48 File Offset: 0x0002F048
				public unsafe Action action
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Foldout.ContextMenuItem.NativeFieldInfoPtr_action);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Foldout.ContextMenuItem.NativeFieldInfoPtr_action), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000764 RID: 1892
				private static readonly IntPtr NativeFieldInfoPtr_displayName;

				// Token: 0x04000765 RID: 1893
				private static readonly IntPtr NativeFieldInfoPtr_action;
			}
		}

		// Token: 0x020000D2 RID: 210
		public class HBox : DebugUI.Container
		{
			// Token: 0x06000A27 RID: 2599 RVA: 0x00030E70 File Offset: 0x0002F070
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930295, XrefRangeEnd = 930299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe HBox()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.HBox>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.HBox.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A28 RID: 2600 RVA: 0x00030EBB File Offset: 0x0002F0BB
			// Note: this type is marked as 'beforefieldinit'.
			static HBox()
			{
				Il2CppClassPointerStore<DebugUI.HBox>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "HBox");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.HBox>.NativeClassPtr);
				DebugUI.HBox.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.HBox>.NativeClassPtr, 100664325);
			}

			// Token: 0x06000A29 RID: 2601 RVA: 0x00030BA7 File Offset: 0x0002EDA7
			public HBox(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000766 RID: 1894
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000D3 RID: 211
		public class VBox : DebugUI.Container
		{
			// Token: 0x06000A2A RID: 2602 RVA: 0x00030EF0 File Offset: 0x0002F0F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930299, XrefRangeEnd = 930303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VBox()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.VBox>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.VBox.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A2B RID: 2603 RVA: 0x00030F3B File Offset: 0x0002F13B
			// Note: this type is marked as 'beforefieldinit'.
			static VBox()
			{
				Il2CppClassPointerStore<DebugUI.VBox>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "VBox");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.VBox>.NativeClassPtr);
				DebugUI.VBox.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.VBox>.NativeClassPtr, 100664326);
			}

			// Token: 0x06000A2C RID: 2604 RVA: 0x00030BA7 File Offset: 0x0002EDA7
			public VBox(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000767 RID: 1895
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000D4 RID: 212
		public class Table : DebugUI.Container
		{
			// Token: 0x06000A2D RID: 2605 RVA: 0x00030F70 File Offset: 0x0002F170
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930307, XrefRangeEnd = 930311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Table()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.Table>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Table.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A2E RID: 2606 RVA: 0x00030FBC File Offset: 0x0002F1BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930311, XrefRangeEnd = 930312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetColumnVisibility(int index, bool visible)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref visible;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Table.NativeMethodInfoPtr_SetColumnVisibility_Public_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A2F RID: 2607 RVA: 0x00031024 File Offset: 0x0002F224
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 930313, RefRangeEnd = 930316, XrefRangeStart = 930312, XrefRangeEnd = 930313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool GetColumnVisibility(int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Table.NativeMethodInfoPtr_GetColumnVisibility_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170002D0 RID: 720
			// (get) Token: 0x06000A30 RID: 2608 RVA: 0x00031088 File Offset: 0x0002F288
			public unsafe Il2CppStructArray<bool> VisibleColumns
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 930341, RefRangeEnd = 930343, XrefRangeStart = 930316, XrefRangeEnd = 930341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Table.NativeMethodInfoPtr_get_VisibleColumns_Public_get_Il2CppStructArray_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr3) : null;
				}
			}

			// Token: 0x06000A31 RID: 2609 RVA: 0x000310E0 File Offset: 0x0002F2E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930343, XrefRangeEnd = 930346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void OnItemAdded(ObservableList<DebugUI.Widget> sender, ListChangedEventArgs<DebugUI.Widget> e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.Table.NativeMethodInfoPtr_OnItemAdded_Protected_Virtual_Void_ObservableList_1_Widget_ListChangedEventArgs_1_Widget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A32 RID: 2610 RVA: 0x0003115C File Offset: 0x0002F35C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930346, XrefRangeEnd = 930349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void OnItemRemoved(ObservableList<DebugUI.Widget> sender, ListChangedEventArgs<DebugUI.Widget> e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.Table.NativeMethodInfoPtr_OnItemRemoved_Protected_Virtual_Void_ObservableList_1_Widget_ListChangedEventArgs_1_Widget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A33 RID: 2611 RVA: 0x000311D8 File Offset: 0x0002F3D8
			// Note: this type is marked as 'beforefieldinit'.
			static Table()
			{
				Il2CppClassPointerStore<DebugUI.Table>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "Table");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.Table>.NativeClassPtr);
				DebugUI.Table.NativeFieldInfoPtr_isReadOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Table>.NativeClassPtr, "isReadOnly");
				DebugUI.Table.NativeFieldInfoPtr_m_Header = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Table>.NativeClassPtr, "m_Header");
				DebugUI.Table.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Table>.NativeClassPtr, 100664327);
				DebugUI.Table.NativeMethodInfoPtr_SetColumnVisibility_Public_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Table>.NativeClassPtr, 100664328);
				DebugUI.Table.NativeMethodInfoPtr_GetColumnVisibility_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Table>.NativeClassPtr, 100664329);
				DebugUI.Table.NativeMethodInfoPtr_get_VisibleColumns_Public_get_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Table>.NativeClassPtr, 100664330);
				DebugUI.Table.NativeMethodInfoPtr_OnItemAdded_Protected_Virtual_Void_ObservableList_1_Widget_ListChangedEventArgs_1_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Table>.NativeClassPtr, 100664331);
				DebugUI.Table.NativeMethodInfoPtr_OnItemRemoved_Protected_Virtual_Void_ObservableList_1_Widget_ListChangedEventArgs_1_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Table>.NativeClassPtr, 100664332);
			}

			// Token: 0x06000A34 RID: 2612 RVA: 0x00030BA7 File Offset: 0x0002EDA7
			public Table(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002CE RID: 718
			// (get) Token: 0x06000A35 RID: 2613 RVA: 0x000312A4 File Offset: 0x0002F4A4
			// (set) Token: 0x06000A36 RID: 2614 RVA: 0x000312CC File Offset: 0x0002F4CC
			public unsafe bool isReadOnly
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Table.NativeFieldInfoPtr_isReadOnly);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Table.NativeFieldInfoPtr_isReadOnly)) = value;
				}
			}

			// Token: 0x170002CF RID: 719
			// (get) Token: 0x06000A37 RID: 2615 RVA: 0x000312F0 File Offset: 0x0002F4F0
			// (set) Token: 0x06000A38 RID: 2616 RVA: 0x00031324 File Offset: 0x0002F524
			public unsafe Il2CppStructArray<bool> m_Header
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Table.NativeFieldInfoPtr_m_Header);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Table.NativeFieldInfoPtr_m_Header), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000768 RID: 1896
			private static readonly IntPtr NativeFieldInfoPtr_isReadOnly;

			// Token: 0x04000769 RID: 1897
			private static readonly IntPtr NativeFieldInfoPtr_m_Header;

			// Token: 0x0400076A RID: 1898
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400076B RID: 1899
			private static readonly IntPtr NativeMethodInfoPtr_SetColumnVisibility_Public_Void_Int32_Boolean_0;

			// Token: 0x0400076C RID: 1900
			private static readonly IntPtr NativeMethodInfoPtr_GetColumnVisibility_Public_Boolean_Int32_0;

			// Token: 0x0400076D RID: 1901
			private static readonly IntPtr NativeMethodInfoPtr_get_VisibleColumns_Public_get_Il2CppStructArray_1_Boolean_0;

			// Token: 0x0400076E RID: 1902
			private static readonly IntPtr NativeMethodInfoPtr_OnItemAdded_Protected_Virtual_Void_ObservableList_1_Widget_ListChangedEventArgs_1_Widget_0;

			// Token: 0x0400076F RID: 1903
			private static readonly IntPtr NativeMethodInfoPtr_OnItemRemoved_Protected_Virtual_Void_ObservableList_1_Widget_ListChangedEventArgs_1_Widget_0;

			// Token: 0x020000D5 RID: 213
			public class Row : DebugUI.Foldout
			{
				// Token: 0x06000A39 RID: 2617 RVA: 0x0003134C File Offset: 0x0002F54C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930303, XrefRangeEnd = 930307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Row()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.Table.Row>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Table.Row.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A3A RID: 2618 RVA: 0x00031397 File Offset: 0x0002F597
				// Note: this type is marked as 'beforefieldinit'.
				static Row()
				{
					Il2CppClassPointerStore<DebugUI.Table.Row>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI.Table>.NativeClassPtr, "Row");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.Table.Row>.NativeClassPtr);
					DebugUI.Table.Row.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Table.Row>.NativeClassPtr, 100664333);
				}

				// Token: 0x06000A3B RID: 2619 RVA: 0x000313CB File Offset: 0x0002F5CB
				public Row(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000770 RID: 1904
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
			}
		}

		// Token: 0x020000D6 RID: 214
		[Flags]
		public enum Flags
		{
			// Token: 0x04000772 RID: 1906
			None = 0,
			// Token: 0x04000773 RID: 1907
			EditorOnly = 2,
			// Token: 0x04000774 RID: 1908
			RuntimeOnly = 4,
			// Token: 0x04000775 RID: 1909
			EditorForceUpdate = 8
		}

		// Token: 0x020000D7 RID: 215
		public class Widget : Object
		{
			// Token: 0x170002D8 RID: 728
			// (get) Token: 0x06000A3C RID: 2620 RVA: 0x000313D4 File Offset: 0x0002F5D4
			// (set) Token: 0x06000A3D RID: 2621 RVA: 0x00031438 File Offset: 0x0002F638
			public unsafe virtual DebugUI.Panel panel
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.Widget.NativeMethodInfoPtr_get_panel_Public_Virtual_New_get_Panel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Panel>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.Widget.NativeMethodInfoPtr_set_panel_Internal_Virtual_New_set_Void_Panel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170002D9 RID: 729
			// (get) Token: 0x06000A3E RID: 2622 RVA: 0x0003149C File Offset: 0x0002F69C
			// (set) Token: 0x06000A3F RID: 2623 RVA: 0x00031500 File Offset: 0x0002F700
			public unsafe virtual DebugUI.IContainer parent
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.Widget.NativeMethodInfoPtr_get_parent_Public_Virtual_New_get_IContainer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.IContainer>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.Widget.NativeMethodInfoPtr_set_parent_Internal_Virtual_New_set_Void_IContainer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170002DA RID: 730
			// (get) Token: 0x06000A40 RID: 2624 RVA: 0x00031564 File Offset: 0x0002F764
			// (set) Token: 0x06000A41 RID: 2625 RVA: 0x000315B4 File Offset: 0x0002F7B4
			public unsafe DebugUI.Flags flags
			{
				[CallerCount(16)]
				[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Widget.NativeMethodInfoPtr_get_flags_Public_get_Flags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Widget.NativeMethodInfoPtr_set_flags_Public_set_Void_Flags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170002DB RID: 731
			// (get) Token: 0x06000A42 RID: 2626 RVA: 0x00031608 File Offset: 0x0002F808
			// (set) Token: 0x06000A43 RID: 2627 RVA: 0x00031654 File Offset: 0x0002F854
			public unsafe virtual string displayName
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Widget.NativeMethodInfoPtr_get_displayName_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Widget.NativeMethodInfoPtr_set_displayName_Public_Virtual_Final_New_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170002DC RID: 732
			// (get) Token: 0x06000A44 RID: 2628 RVA: 0x000316B0 File Offset: 0x0002F8B0
			// (set) Token: 0x06000A45 RID: 2629 RVA: 0x000316FC File Offset: 0x0002F8FC
			public unsafe string tooltip
			{
				[CallerCount(18)]
				[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Widget.NativeMethodInfoPtr_get_tooltip_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Widget.NativeMethodInfoPtr_set_tooltip_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170002DD RID: 733
			// (get) Token: 0x06000A46 RID: 2630 RVA: 0x00031758 File Offset: 0x0002F958
			// (set) Token: 0x06000A47 RID: 2631 RVA: 0x000317A4 File Offset: 0x0002F9A4
			public unsafe virtual string queryPath
			{
				[CallerCount(12)]
				[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Widget.NativeMethodInfoPtr_get_queryPath_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Widget.NativeMethodInfoPtr_set_queryPath_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170002DE RID: 734
			// (get) Token: 0x06000A48 RID: 2632 RVA: 0x00031800 File Offset: 0x0002FA00
			public unsafe bool isEditorOnly
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 930349, RefRangeEnd = 930351, XrefRangeStart = 930349, XrefRangeEnd = 930349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Widget.NativeMethodInfoPtr_get_isEditorOnly_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170002DF RID: 735
			// (get) Token: 0x06000A49 RID: 2633 RVA: 0x00031850 File Offset: 0x0002FA50
			public unsafe bool isRuntimeOnly
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Widget.NativeMethodInfoPtr_get_isRuntimeOnly_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170002E0 RID: 736
			// (get) Token: 0x06000A4A RID: 2634 RVA: 0x000318A0 File Offset: 0x0002FAA0
			public unsafe bool isInactiveInEditor
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Widget.NativeMethodInfoPtr_get_isInactiveInEditor_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170002E1 RID: 737
			// (get) Token: 0x06000A4B RID: 2635 RVA: 0x000318F0 File Offset: 0x0002FAF0
			public unsafe bool isHidden
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 930351, RefRangeEnd = 930352, XrefRangeStart = 930351, XrefRangeEnd = 930351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Widget.NativeMethodInfoPtr_get_isHidden_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000A4C RID: 2636 RVA: 0x00031940 File Offset: 0x0002FB40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930352, XrefRangeEnd = 930361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void GenerateQueryPath()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.Widget.NativeMethodInfoPtr_GenerateQueryPath_Internal_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A4D RID: 2637 RVA: 0x00031990 File Offset: 0x0002FB90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930361, XrefRangeEnd = 930362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.Widget.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170002E2 RID: 738
			// (set) Token: 0x06000A4E RID: 2638 RVA: 0x000319EC File Offset: 0x0002FBEC
			public unsafe DebugUI.Widget.NameAndTooltip nameAndTooltip
			{
				[CallerCount(36)]
				[CachedScanResults(RefRangeStart = 930364, RefRangeEnd = 930400, XrefRangeStart = 930362, XrefRangeEnd = 930364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Widget.NativeMethodInfoPtr_set_nameAndTooltip_Public_set_Void_NameAndTooltip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000A4F RID: 2639 RVA: 0x00031A4C File Offset: 0x0002FC4C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Widget()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Widget.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A50 RID: 2640 RVA: 0x00031A98 File Offset: 0x0002FC98
			// Note: this type is marked as 'beforefieldinit'.
			static Widget()
			{
				Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "Widget");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr);
				DebugUI.Widget.NativeFieldInfoPtr_m_Panel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, "m_Panel");
				DebugUI.Widget.NativeFieldInfoPtr_m_Parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, "m_Parent");
				DebugUI.Widget.NativeFieldInfoPtr_field_Private_Flags_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, "<flags>k__BackingField");
				DebugUI.Widget.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, "<displayName>k__BackingField");
				DebugUI.Widget.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, "<tooltip>k__BackingField");
				DebugUI.Widget.NativeFieldInfoPtr_field_Private_String_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, "<queryPath>k__BackingField");
				DebugUI.Widget.NativeFieldInfoPtr_isHiddenCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, "isHiddenCallback");
				DebugUI.Widget.NativeMethodInfoPtr_get_panel_Public_Virtual_New_get_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664334);
				DebugUI.Widget.NativeMethodInfoPtr_set_panel_Internal_Virtual_New_set_Void_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664335);
				DebugUI.Widget.NativeMethodInfoPtr_get_parent_Public_Virtual_New_get_IContainer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664336);
				DebugUI.Widget.NativeMethodInfoPtr_set_parent_Internal_Virtual_New_set_Void_IContainer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664337);
				DebugUI.Widget.NativeMethodInfoPtr_get_flags_Public_get_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664338);
				DebugUI.Widget.NativeMethodInfoPtr_set_flags_Public_set_Void_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664339);
				DebugUI.Widget.NativeMethodInfoPtr_get_displayName_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664340);
				DebugUI.Widget.NativeMethodInfoPtr_set_displayName_Public_Virtual_Final_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664341);
				DebugUI.Widget.NativeMethodInfoPtr_get_tooltip_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664342);
				DebugUI.Widget.NativeMethodInfoPtr_set_tooltip_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664343);
				DebugUI.Widget.NativeMethodInfoPtr_get_queryPath_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664344);
				DebugUI.Widget.NativeMethodInfoPtr_set_queryPath_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664345);
				DebugUI.Widget.NativeMethodInfoPtr_get_isEditorOnly_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664346);
				DebugUI.Widget.NativeMethodInfoPtr_get_isRuntimeOnly_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664347);
				DebugUI.Widget.NativeMethodInfoPtr_get_isInactiveInEditor_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664348);
				DebugUI.Widget.NativeMethodInfoPtr_get_isHidden_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664349);
				DebugUI.Widget.NativeMethodInfoPtr_GenerateQueryPath_Internal_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664350);
				DebugUI.Widget.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664351);
				DebugUI.Widget.NativeMethodInfoPtr_set_nameAndTooltip_Public_set_Void_NameAndTooltip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664352);
				DebugUI.Widget.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, 100664353);
			}

			// Token: 0x06000A51 RID: 2641 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public Widget(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002D1 RID: 721
			// (get) Token: 0x06000A52 RID: 2642 RVA: 0x00031CE0 File Offset: 0x0002FEE0
			// (set) Token: 0x06000A53 RID: 2643 RVA: 0x00031D14 File Offset: 0x0002FF14
			public unsafe DebugUI.Panel m_Panel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Widget.NativeFieldInfoPtr_m_Panel);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUI.Panel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Widget.NativeFieldInfoPtr_m_Panel), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002D2 RID: 722
			// (get) Token: 0x06000A54 RID: 2644 RVA: 0x00031D3C File Offset: 0x0002FF3C
			// (set) Token: 0x06000A55 RID: 2645 RVA: 0x00031D70 File Offset: 0x0002FF70
			public unsafe DebugUI.IContainer m_Parent
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Widget.NativeFieldInfoPtr_m_Parent);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUI.IContainer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Widget.NativeFieldInfoPtr_m_Parent), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002D3 RID: 723
			// (get) Token: 0x06000A56 RID: 2646 RVA: 0x00031D98 File Offset: 0x0002FF98
			// (set) Token: 0x06000A57 RID: 2647 RVA: 0x00031DC0 File Offset: 0x0002FFC0
			public unsafe DebugUI.Flags field_Private_Flags_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Widget.NativeFieldInfoPtr_field_Private_Flags_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Widget.NativeFieldInfoPtr_field_Private_Flags_0)) = value;
				}
			}

			// Token: 0x170002D4 RID: 724
			// (get) Token: 0x06000A58 RID: 2648 RVA: 0x00031DE4 File Offset: 0x0002FFE4
			// (set) Token: 0x06000A59 RID: 2649 RVA: 0x00031E0D File Offset: 0x0003000D
			public unsafe string field_Private_String_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Widget.NativeFieldInfoPtr_field_Private_String_0);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Widget.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170002D5 RID: 725
			// (get) Token: 0x06000A5A RID: 2650 RVA: 0x00031E34 File Offset: 0x00030034
			// (set) Token: 0x06000A5B RID: 2651 RVA: 0x00031E5D File Offset: 0x0003005D
			public unsafe string field_Private_String_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Widget.NativeFieldInfoPtr_field_Private_String_1);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Widget.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170002D6 RID: 726
			// (get) Token: 0x06000A5C RID: 2652 RVA: 0x00031E84 File Offset: 0x00030084
			// (set) Token: 0x06000A5D RID: 2653 RVA: 0x00031EAD File Offset: 0x000300AD
			public unsafe string field_Private_String_2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Widget.NativeFieldInfoPtr_field_Private_String_2);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Widget.NativeFieldInfoPtr_field_Private_String_2), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170002D7 RID: 727
			// (get) Token: 0x06000A5E RID: 2654 RVA: 0x00031ED4 File Offset: 0x000300D4
			// (set) Token: 0x06000A5F RID: 2655 RVA: 0x00031F08 File Offset: 0x00030108
			public unsafe Func<bool> isHiddenCallback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Widget.NativeFieldInfoPtr_isHiddenCallback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Widget.NativeFieldInfoPtr_isHiddenCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000776 RID: 1910
			private static readonly IntPtr NativeFieldInfoPtr_m_Panel;

			// Token: 0x04000777 RID: 1911
			private static readonly IntPtr NativeFieldInfoPtr_m_Parent;

			// Token: 0x04000778 RID: 1912
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Flags_0;

			// Token: 0x04000779 RID: 1913
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

			// Token: 0x0400077A RID: 1914
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

			// Token: 0x0400077B RID: 1915
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_2;

			// Token: 0x0400077C RID: 1916
			private static readonly IntPtr NativeFieldInfoPtr_isHiddenCallback;

			// Token: 0x0400077D RID: 1917
			private static readonly IntPtr NativeMethodInfoPtr_get_panel_Public_Virtual_New_get_Panel_0;

			// Token: 0x0400077E RID: 1918
			private static readonly IntPtr NativeMethodInfoPtr_set_panel_Internal_Virtual_New_set_Void_Panel_0;

			// Token: 0x0400077F RID: 1919
			private static readonly IntPtr NativeMethodInfoPtr_get_parent_Public_Virtual_New_get_IContainer_0;

			// Token: 0x04000780 RID: 1920
			private static readonly IntPtr NativeMethodInfoPtr_set_parent_Internal_Virtual_New_set_Void_IContainer_0;

			// Token: 0x04000781 RID: 1921
			private static readonly IntPtr NativeMethodInfoPtr_get_flags_Public_get_Flags_0;

			// Token: 0x04000782 RID: 1922
			private static readonly IntPtr NativeMethodInfoPtr_set_flags_Public_set_Void_Flags_0;

			// Token: 0x04000783 RID: 1923
			private static readonly IntPtr NativeMethodInfoPtr_get_displayName_Public_Virtual_Final_New_get_String_0;

			// Token: 0x04000784 RID: 1924
			private static readonly IntPtr NativeMethodInfoPtr_set_displayName_Public_Virtual_Final_New_set_Void_String_0;

			// Token: 0x04000785 RID: 1925
			private static readonly IntPtr NativeMethodInfoPtr_get_tooltip_Public_get_String_0;

			// Token: 0x04000786 RID: 1926
			private static readonly IntPtr NativeMethodInfoPtr_set_tooltip_Public_set_Void_String_0;

			// Token: 0x04000787 RID: 1927
			private static readonly IntPtr NativeMethodInfoPtr_get_queryPath_Public_Virtual_Final_New_get_String_0;

			// Token: 0x04000788 RID: 1928
			private static readonly IntPtr NativeMethodInfoPtr_set_queryPath_Private_set_Void_String_0;

			// Token: 0x04000789 RID: 1929
			private static readonly IntPtr NativeMethodInfoPtr_get_isEditorOnly_Public_get_Boolean_0;

			// Token: 0x0400078A RID: 1930
			private static readonly IntPtr NativeMethodInfoPtr_get_isRuntimeOnly_Public_get_Boolean_0;

			// Token: 0x0400078B RID: 1931
			private static readonly IntPtr NativeMethodInfoPtr_get_isInactiveInEditor_Public_get_Boolean_0;

			// Token: 0x0400078C RID: 1932
			private static readonly IntPtr NativeMethodInfoPtr_get_isHidden_Public_get_Boolean_0;

			// Token: 0x0400078D RID: 1933
			private static readonly IntPtr NativeMethodInfoPtr_GenerateQueryPath_Internal_Virtual_New_Void_0;

			// Token: 0x0400078E RID: 1934
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

			// Token: 0x0400078F RID: 1935
			private static readonly IntPtr NativeMethodInfoPtr_set_nameAndTooltip_Public_set_Void_NameAndTooltip_0;

			// Token: 0x04000790 RID: 1936
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

			// Token: 0x020000D8 RID: 216
			public sealed class NameAndTooltip : ValueType
			{
				// Token: 0x06000A60 RID: 2656 RVA: 0x00031F30 File Offset: 0x00030130
				// Note: this type is marked as 'beforefieldinit'.
				static NameAndTooltip()
				{
					Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI.Widget>.NativeClassPtr, "NameAndTooltip");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr);
					DebugUI.Widget.NameAndTooltip.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, "name");
					DebugUI.Widget.NameAndTooltip.NativeFieldInfoPtr_tooltip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, "tooltip");
				}

				// Token: 0x06000A61 RID: 2657 RVA: 0x0000415B File Offset: 0x0000235B
				public NameAndTooltip(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x06000A62 RID: 2658 RVA: 0x00031F83 File Offset: 0x00030183
				public NameAndTooltip()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr))
				{
				}

				// Token: 0x170002E3 RID: 739
				// (get) Token: 0x06000A63 RID: 2659 RVA: 0x00031F98 File Offset: 0x00030198
				// (set) Token: 0x06000A64 RID: 2660 RVA: 0x00031FC1 File Offset: 0x000301C1
				public unsafe string name
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Widget.NameAndTooltip.NativeFieldInfoPtr_name);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Widget.NameAndTooltip.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x170002E4 RID: 740
				// (get) Token: 0x06000A65 RID: 2661 RVA: 0x00031FE8 File Offset: 0x000301E8
				// (set) Token: 0x06000A66 RID: 2662 RVA: 0x00032011 File Offset: 0x00030211
				public unsafe string tooltip
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Widget.NameAndTooltip.NativeFieldInfoPtr_tooltip);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Widget.NameAndTooltip.NativeFieldInfoPtr_tooltip), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x04000791 RID: 1937
				private static readonly IntPtr NativeFieldInfoPtr_name;

				// Token: 0x04000792 RID: 1938
				private static readonly IntPtr NativeFieldInfoPtr_tooltip;
			}
		}

		// Token: 0x020000D9 RID: 217
		public class IContainer : Il2CppObjectBase
		{
			// Token: 0x170002E5 RID: 741
			// (get) Token: 0x06000A67 RID: 2663 RVA: 0x00032038 File Offset: 0x00030238
			public unsafe virtual ObservableList<DebugUI.Widget> children
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.IContainer.NativeMethodInfoPtr_get_children_Public_Abstract_Virtual_New_get_ObservableList_1_Widget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObservableList<DebugUI.Widget>>(intPtr3) : null;
				}
			}

			// Token: 0x170002E6 RID: 742
			// (get) Token: 0x06000A68 RID: 2664 RVA: 0x0003209C File Offset: 0x0003029C
			// (set) Token: 0x06000A69 RID: 2665 RVA: 0x000320F4 File Offset: 0x000302F4
			public unsafe virtual string displayName
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.IContainer.NativeMethodInfoPtr_get_displayName_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				[CallerCount(0)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.IContainer.NativeMethodInfoPtr_set_displayName_Public_Abstract_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170002E7 RID: 743
			// (get) Token: 0x06000A6A RID: 2666 RVA: 0x00032158 File Offset: 0x00030358
			public unsafe virtual string queryPath
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.IContainer.NativeMethodInfoPtr_get_queryPath_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000A6B RID: 2667 RVA: 0x000321B0 File Offset: 0x000303B0
			// Note: this type is marked as 'beforefieldinit'.
			static IContainer()
			{
				Il2CppClassPointerStore<DebugUI.IContainer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "IContainer");
				DebugUI.IContainer.NativeMethodInfoPtr_get_children_Public_Abstract_Virtual_New_get_ObservableList_1_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.IContainer>.NativeClassPtr, 100664354);
				DebugUI.IContainer.NativeMethodInfoPtr_get_displayName_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.IContainer>.NativeClassPtr, 100664355);
				DebugUI.IContainer.NativeMethodInfoPtr_set_displayName_Public_Abstract_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.IContainer>.NativeClassPtr, 100664356);
				DebugUI.IContainer.NativeMethodInfoPtr_get_queryPath_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.IContainer>.NativeClassPtr, 100664357);
			}

			// Token: 0x06000A6C RID: 2668 RVA: 0x000252AE File Offset: 0x000234AE
			public IContainer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000793 RID: 1939
			private static readonly IntPtr NativeMethodInfoPtr_get_children_Public_Abstract_Virtual_New_get_ObservableList_1_Widget_0;

			// Token: 0x04000794 RID: 1940
			private static readonly IntPtr NativeMethodInfoPtr_get_displayName_Public_Abstract_Virtual_New_get_String_0;

			// Token: 0x04000795 RID: 1941
			private static readonly IntPtr NativeMethodInfoPtr_set_displayName_Public_Abstract_Virtual_New_set_Void_String_0;

			// Token: 0x04000796 RID: 1942
			private static readonly IntPtr NativeMethodInfoPtr_get_queryPath_Public_Abstract_Virtual_New_get_String_0;
		}

		// Token: 0x020000DA RID: 218
		public class IValueField : Il2CppObjectBase
		{
			// Token: 0x06000A6D RID: 2669 RVA: 0x00032224 File Offset: 0x00030424
			[CallerCount(0)]
			public unsafe virtual Object GetValue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.IValueField.NativeMethodInfoPtr_GetValue_Public_Abstract_Virtual_New_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000A6E RID: 2670 RVA: 0x00032288 File Offset: 0x00030488
			[CallerCount(0)]
			public unsafe virtual void SetValue(Object value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.IValueField.NativeMethodInfoPtr_SetValue_Public_Abstract_Virtual_New_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000A6F RID: 2671 RVA: 0x000322EC File Offset: 0x000304EC
			[CallerCount(0)]
			public unsafe virtual Object ValidateValue(Object value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.IValueField.NativeMethodInfoPtr_ValidateValue_Public_Abstract_Virtual_New_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000A70 RID: 2672 RVA: 0x00032364 File Offset: 0x00030564
			// Note: this type is marked as 'beforefieldinit'.
			static IValueField()
			{
				Il2CppClassPointerStore<DebugUI.IValueField>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "IValueField");
				DebugUI.IValueField.NativeMethodInfoPtr_GetValue_Public_Abstract_Virtual_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.IValueField>.NativeClassPtr, 100664358);
				DebugUI.IValueField.NativeMethodInfoPtr_SetValue_Public_Abstract_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.IValueField>.NativeClassPtr, 100664359);
				DebugUI.IValueField.NativeMethodInfoPtr_ValidateValue_Public_Abstract_Virtual_New_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.IValueField>.NativeClassPtr, 100664360);
			}

			// Token: 0x06000A71 RID: 2673 RVA: 0x000252AE File Offset: 0x000234AE
			public IValueField(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000797 RID: 1943
			private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Abstract_Virtual_New_Object_0;

			// Token: 0x04000798 RID: 1944
			private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Abstract_Virtual_New_Void_Object_0;

			// Token: 0x04000799 RID: 1945
			private static readonly IntPtr NativeMethodInfoPtr_ValidateValue_Public_Abstract_Virtual_New_Object_Object_0;
		}

		// Token: 0x020000DB RID: 219
		public class Button : DebugUI.Widget
		{
			// Token: 0x170002E9 RID: 745
			// (get) Token: 0x06000A72 RID: 2674 RVA: 0x000323C4 File Offset: 0x000305C4
			// (set) Token: 0x06000A73 RID: 2675 RVA: 0x0003241C File Offset: 0x0003061C
			public unsafe Action action
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Button.NativeMethodInfoPtr_get_action_Public_get_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Button.NativeMethodInfoPtr_set_action_Public_set_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000A74 RID: 2676 RVA: 0x00032478 File Offset: 0x00030678
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Button()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.Button>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Button.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A75 RID: 2677 RVA: 0x000324C4 File Offset: 0x000306C4
			// Note: this type is marked as 'beforefieldinit'.
			static Button()
			{
				Il2CppClassPointerStore<DebugUI.Button>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "Button");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.Button>.NativeClassPtr);
				DebugUI.Button.NativeFieldInfoPtr_field_Private_Action_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Button>.NativeClassPtr, "<action>k__BackingField");
				DebugUI.Button.NativeMethodInfoPtr_get_action_Public_get_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Button>.NativeClassPtr, 100664361);
				DebugUI.Button.NativeMethodInfoPtr_set_action_Public_set_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Button>.NativeClassPtr, 100664362);
				DebugUI.Button.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Button>.NativeClassPtr, 100664363);
			}

			// Token: 0x06000A76 RID: 2678 RVA: 0x0003054B File Offset: 0x0002E74B
			public Button(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002E8 RID: 744
			// (get) Token: 0x06000A77 RID: 2679 RVA: 0x00032540 File Offset: 0x00030740
			// (set) Token: 0x06000A78 RID: 2680 RVA: 0x00032574 File Offset: 0x00030774
			public unsafe Action field_Private_Action_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Button.NativeFieldInfoPtr_field_Private_Action_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Button.NativeFieldInfoPtr_field_Private_Action_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400079A RID: 1946
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_0;

			// Token: 0x0400079B RID: 1947
			private static readonly IntPtr NativeMethodInfoPtr_get_action_Public_get_Action_0;

			// Token: 0x0400079C RID: 1948
			private static readonly IntPtr NativeMethodInfoPtr_set_action_Public_set_Void_Action_0;

			// Token: 0x0400079D RID: 1949
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000DC RID: 220
		public class Value : DebugUI.Widget
		{
			// Token: 0x170002EC RID: 748
			// (get) Token: 0x06000A79 RID: 2681 RVA: 0x0003259C File Offset: 0x0003079C
			// (set) Token: 0x06000A7A RID: 2682 RVA: 0x000325F4 File Offset: 0x000307F4
			public unsafe Func<Object> getter
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Value.NativeMethodInfoPtr_get_getter_Public_get_Func_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<Object>>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Value.NativeMethodInfoPtr_set_getter_Public_set_Void_Func_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000A7B RID: 2683 RVA: 0x00032650 File Offset: 0x00030850
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930400, XrefRangeEnd = 930404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Value()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.Value>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Value.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A7C RID: 2684 RVA: 0x0003269C File Offset: 0x0003089C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 930405, RefRangeEnd = 930406, XrefRangeStart = 930404, XrefRangeEnd = 930405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object GetValue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Value.NativeMethodInfoPtr_GetValue_Public_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000A7D RID: 2685 RVA: 0x000326F4 File Offset: 0x000308F4
			// Note: this type is marked as 'beforefieldinit'.
			static Value()
			{
				Il2CppClassPointerStore<DebugUI.Value>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "Value");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.Value>.NativeClassPtr);
				DebugUI.Value.NativeFieldInfoPtr_field_Private_Func_1_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Value>.NativeClassPtr, "<getter>k__BackingField");
				DebugUI.Value.NativeFieldInfoPtr_refreshRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Value>.NativeClassPtr, "refreshRate");
				DebugUI.Value.NativeMethodInfoPtr_get_getter_Public_get_Func_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Value>.NativeClassPtr, 100664364);
				DebugUI.Value.NativeMethodInfoPtr_set_getter_Public_set_Void_Func_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Value>.NativeClassPtr, 100664365);
				DebugUI.Value.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Value>.NativeClassPtr, 100664366);
				DebugUI.Value.NativeMethodInfoPtr_GetValue_Public_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Value>.NativeClassPtr, 100664367);
			}

			// Token: 0x06000A7E RID: 2686 RVA: 0x0003054B File Offset: 0x0002E74B
			public Value(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002EA RID: 746
			// (get) Token: 0x06000A7F RID: 2687 RVA: 0x00032798 File Offset: 0x00030998
			// (set) Token: 0x06000A80 RID: 2688 RVA: 0x000327CC File Offset: 0x000309CC
			public unsafe Func<Object> field_Private_Func_1_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Value.NativeFieldInfoPtr_field_Private_Func_1_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Value.NativeFieldInfoPtr_field_Private_Func_1_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002EB RID: 747
			// (get) Token: 0x06000A81 RID: 2689 RVA: 0x000327F4 File Offset: 0x000309F4
			// (set) Token: 0x06000A82 RID: 2690 RVA: 0x0003281C File Offset: 0x00030A1C
			public unsafe float refreshRate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Value.NativeFieldInfoPtr_refreshRate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Value.NativeFieldInfoPtr_refreshRate)) = value;
				}
			}

			// Token: 0x0400079E RID: 1950
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_1_Object_0;

			// Token: 0x0400079F RID: 1951
			private static readonly IntPtr NativeFieldInfoPtr_refreshRate;

			// Token: 0x040007A0 RID: 1952
			private static readonly IntPtr NativeMethodInfoPtr_get_getter_Public_get_Func_1_Object_0;

			// Token: 0x040007A1 RID: 1953
			private static readonly IntPtr NativeMethodInfoPtr_set_getter_Public_set_Void_Func_1_Object_0;

			// Token: 0x040007A2 RID: 1954
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040007A3 RID: 1955
			private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Object_0;
		}

		// Token: 0x020000DD RID: 221
		public class Field<T> : DebugUI.Widget
		{
			// Token: 0x170002F0 RID: 752
			// (get) Token: 0x06000A83 RID: 2691 RVA: 0x00032840 File Offset: 0x00030A40
			// (set) Token: 0x06000A84 RID: 2692 RVA: 0x00032898 File Offset: 0x00030A98
			public unsafe Func<T> getter
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Field<T>.NativeMethodInfoPtr_get_getter_Public_get_Func_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T>>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Field<T>.NativeMethodInfoPtr_set_getter_Public_set_Void_Func_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170002F1 RID: 753
			// (get) Token: 0x06000A85 RID: 2693 RVA: 0x000328F4 File Offset: 0x00030AF4
			// (set) Token: 0x06000A86 RID: 2694 RVA: 0x0003294C File Offset: 0x00030B4C
			public unsafe Action<T> setter
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Field<T>.NativeMethodInfoPtr_get_setter_Public_get_Action_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<T>>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Field<T>.NativeMethodInfoPtr_set_setter_Public_set_Void_Action_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000A87 RID: 2695 RVA: 0x000329A8 File Offset: 0x00030BA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930406, XrefRangeEnd = 930410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual Object UnityEngine_Rendering_DebugUI_IValueField_ValidateValue(Object value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Field<T>.NativeMethodInfoPtr_UnityEngine_Rendering_DebugUI_IValueField_ValidateValue_Private_Virtual_Final_New_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000A88 RID: 2696 RVA: 0x00032A18 File Offset: 0x00030C18
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 124676, RefRangeEnd = 124686, XrefRangeStart = 124676, XrefRangeEnd = 124686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual T ValidateValue(T value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = value;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref value;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.Field<T>.NativeMethodInfoPtr_ValidateValue_Public_Virtual_New_T_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
				}
			}

			// Token: 0x06000A89 RID: 2697 RVA: 0x00032AC8 File Offset: 0x00030CC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930410, XrefRangeEnd = 930412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual Object UnityEngine_Rendering_DebugUI_IValueField_GetValue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Field<T>.NativeMethodInfoPtr_UnityEngine_Rendering_DebugUI_IValueField_GetValue_Private_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000A8A RID: 2698 RVA: 0x00032B20 File Offset: 0x00030D20
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 930414, RefRangeEnd = 930425, XrefRangeStart = 930412, XrefRangeEnd = 930414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe T GetValue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Field<T>.NativeMethodInfoPtr_GetValue_Public_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}

			// Token: 0x06000A8B RID: 2699 RVA: 0x00032B70 File Offset: 0x00030D70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930425, XrefRangeEnd = 930435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void SetValue(Object value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Field<T>.NativeMethodInfoPtr_SetValue_Public_Virtual_Final_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000A8C RID: 2700 RVA: 0x00032BCC File Offset: 0x00030DCC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 930441, RefRangeEnd = 930443, XrefRangeStart = 930435, XrefRangeEnd = 930441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetValue(T value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = value;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref value;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DebugUI.Field<T>.NativeMethodInfoPtr_SetValue_Public_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}

			// Token: 0x06000A8D RID: 2701 RVA: 0x00032C64 File Offset: 0x00030E64
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Field()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.Field<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Field<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A8E RID: 2702 RVA: 0x00032CB0 File Offset: 0x00030EB0
			// Note: this type is marked as 'beforefieldinit'.
			static Field()
			{
				Il2CppClassPointerStore<DebugUI.Field<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "Field`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.Field<T>>.NativeClassPtr);
				DebugUI.Field<T>.NativeFieldInfoPtr_field_Private_Func_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Field<T>>.NativeClassPtr, "<getter>k__BackingField");
				DebugUI.Field<T>.NativeFieldInfoPtr_field_Private_Action_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Field<T>>.NativeClassPtr, "<setter>k__BackingField");
				DebugUI.Field<T>.NativeFieldInfoPtr_onValueChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Field<T>>.NativeClassPtr, "onValueChanged");
				DebugUI.Field<T>.NativeMethodInfoPtr_get_getter_Public_get_Func_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Field<T>>.NativeClassPtr, 100664368);
				DebugUI.Field<T>.NativeMethodInfoPtr_set_getter_Public_set_Void_Func_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Field<T>>.NativeClassPtr, 100664369);
				DebugUI.Field<T>.NativeMethodInfoPtr_get_setter_Public_get_Action_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Field<T>>.NativeClassPtr, 100664370);
				DebugUI.Field<T>.NativeMethodInfoPtr_set_setter_Public_set_Void_Action_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Field<T>>.NativeClassPtr, 100664371);
				DebugUI.Field<T>.NativeMethodInfoPtr_UnityEngine_Rendering_DebugUI_IValueField_ValidateValue_Private_Virtual_Final_New_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Field<T>>.NativeClassPtr, 100664372);
				DebugUI.Field<T>.NativeMethodInfoPtr_ValidateValue_Public_Virtual_New_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Field<T>>.NativeClassPtr, 100664373);
				DebugUI.Field<T>.NativeMethodInfoPtr_UnityEngine_Rendering_DebugUI_IValueField_GetValue_Private_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Field<T>>.NativeClassPtr, 100664374);
				DebugUI.Field<T>.NativeMethodInfoPtr_GetValue_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Field<T>>.NativeClassPtr, 100664375);
				DebugUI.Field<T>.NativeMethodInfoPtr_SetValue_Public_Virtual_Final_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Field<T>>.NativeClassPtr, 100664376);
				DebugUI.Field<T>.NativeMethodInfoPtr_SetValue_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Field<T>>.NativeClassPtr, 100664377);
				DebugUI.Field<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Field<T>>.NativeClassPtr, 100664378);
			}

			// Token: 0x06000A8F RID: 2703 RVA: 0x0003054B File Offset: 0x0002E74B
			public Field(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002ED RID: 749
			// (get) Token: 0x06000A90 RID: 2704 RVA: 0x00032E30 File Offset: 0x00031030
			// (set) Token: 0x06000A91 RID: 2705 RVA: 0x00032E64 File Offset: 0x00031064
			public unsafe Func<T> field_Private_Func_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Field<T>.NativeFieldInfoPtr_field_Private_Func_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Field<T>.NativeFieldInfoPtr_field_Private_Func_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002EE RID: 750
			// (get) Token: 0x06000A92 RID: 2706 RVA: 0x00032E8C File Offset: 0x0003108C
			// (set) Token: 0x06000A93 RID: 2707 RVA: 0x00032EC0 File Offset: 0x000310C0
			public unsafe Action<T> field_Private_Action_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Field<T>.NativeFieldInfoPtr_field_Private_Action_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Field<T>.NativeFieldInfoPtr_field_Private_Action_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002EF RID: 751
			// (get) Token: 0x06000A94 RID: 2708 RVA: 0x00032EE8 File Offset: 0x000310E8
			// (set) Token: 0x06000A95 RID: 2709 RVA: 0x00032F1C File Offset: 0x0003111C
			public unsafe Action<DebugUI.Field<T>, T> onValueChanged
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Field<T>.NativeFieldInfoPtr_onValueChanged);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DebugUI.Field<T>, T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Field<T>.NativeFieldInfoPtr_onValueChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007A4 RID: 1956
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_1_T_0;

			// Token: 0x040007A5 RID: 1957
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_1_T_0;

			// Token: 0x040007A6 RID: 1958
			private static readonly IntPtr NativeFieldInfoPtr_onValueChanged;

			// Token: 0x040007A7 RID: 1959
			private static readonly IntPtr NativeMethodInfoPtr_get_getter_Public_get_Func_1_T_0;

			// Token: 0x040007A8 RID: 1960
			private static readonly IntPtr NativeMethodInfoPtr_set_getter_Public_set_Void_Func_1_T_0;

			// Token: 0x040007A9 RID: 1961
			private static readonly IntPtr NativeMethodInfoPtr_get_setter_Public_get_Action_1_T_0;

			// Token: 0x040007AA RID: 1962
			private static readonly IntPtr NativeMethodInfoPtr_set_setter_Public_set_Void_Action_1_T_0;

			// Token: 0x040007AB RID: 1963
			private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_Rendering_DebugUI_IValueField_ValidateValue_Private_Virtual_Final_New_Object_Object_0;

			// Token: 0x040007AC RID: 1964
			private static readonly IntPtr NativeMethodInfoPtr_ValidateValue_Public_Virtual_New_T_T_0;

			// Token: 0x040007AD RID: 1965
			private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_Rendering_DebugUI_IValueField_GetValue_Private_Virtual_Final_New_Object_0;

			// Token: 0x040007AE RID: 1966
			private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_T_0;

			// Token: 0x040007AF RID: 1967
			private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Virtual_Final_New_Void_Object_0;

			// Token: 0x040007B0 RID: 1968
			private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Void_T_0;

			// Token: 0x040007B1 RID: 1969
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
		}

		// Token: 0x020000DE RID: 222
		public class BoolField : DebugUI.Field<bool>
		{
			// Token: 0x06000A96 RID: 2710 RVA: 0x00032F44 File Offset: 0x00031144
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 930446, RefRangeEnd = 930456, XrefRangeStart = 930443, XrefRangeEnd = 930446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BoolField()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.BoolField>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.BoolField.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A97 RID: 2711 RVA: 0x00032F8F File Offset: 0x0003118F
			// Note: this type is marked as 'beforefieldinit'.
			static BoolField()
			{
				Il2CppClassPointerStore<DebugUI.BoolField>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "BoolField");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.BoolField>.NativeClassPtr);
				DebugUI.BoolField.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.BoolField>.NativeClassPtr, 100664379);
			}

			// Token: 0x06000A98 RID: 2712 RVA: 0x00032FC3 File Offset: 0x000311C3
			public BoolField(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040007B2 RID: 1970
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000DF RID: 223
		public class HistoryBoolField : DebugUI.BoolField
		{
			// Token: 0x170002F3 RID: 755
			// (get) Token: 0x06000A99 RID: 2713 RVA: 0x00032FCC File Offset: 0x000311CC
			// (set) Token: 0x06000A9A RID: 2714 RVA: 0x00033024 File Offset: 0x00031224
			public unsafe Il2CppReferenceArray<Func<bool>> historyGetter
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.HistoryBoolField.NativeMethodInfoPtr_get_historyGetter_Public_get_Il2CppReferenceArray_1_Func_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Func<bool>>>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.HistoryBoolField.NativeMethodInfoPtr_set_historyGetter_Public_set_Void_Il2CppReferenceArray_1_Func_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170002F4 RID: 756
			// (get) Token: 0x06000A9B RID: 2715 RVA: 0x00033080 File Offset: 0x00031280
			public unsafe int historyDepth
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 930456, RefRangeEnd = 930458, XrefRangeStart = 930456, XrefRangeEnd = 930456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.HistoryBoolField.NativeMethodInfoPtr_get_historyDepth_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000A9C RID: 2716 RVA: 0x000330D0 File Offset: 0x000312D0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 930460, RefRangeEnd = 930461, XrefRangeStart = 930458, XrefRangeEnd = 930460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool GetHistoryValue(int historyIndex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref historyIndex;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.HistoryBoolField.NativeMethodInfoPtr_GetHistoryValue_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000A9D RID: 2717 RVA: 0x00033134 File Offset: 0x00031334
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 930446, RefRangeEnd = 930456, XrefRangeStart = 930446, XrefRangeEnd = 930456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe HistoryBoolField()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.HistoryBoolField>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.HistoryBoolField.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A9E RID: 2718 RVA: 0x00033180 File Offset: 0x00031380
			// Note: this type is marked as 'beforefieldinit'.
			static HistoryBoolField()
			{
				Il2CppClassPointerStore<DebugUI.HistoryBoolField>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "HistoryBoolField");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.HistoryBoolField>.NativeClassPtr);
				DebugUI.HistoryBoolField.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Func_1_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.HistoryBoolField>.NativeClassPtr, "<historyGetter>k__BackingField");
				DebugUI.HistoryBoolField.NativeMethodInfoPtr_get_historyGetter_Public_get_Il2CppReferenceArray_1_Func_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.HistoryBoolField>.NativeClassPtr, 100664380);
				DebugUI.HistoryBoolField.NativeMethodInfoPtr_set_historyGetter_Public_set_Void_Il2CppReferenceArray_1_Func_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.HistoryBoolField>.NativeClassPtr, 100664381);
				DebugUI.HistoryBoolField.NativeMethodInfoPtr_get_historyDepth_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.HistoryBoolField>.NativeClassPtr, 100664382);
				DebugUI.HistoryBoolField.NativeMethodInfoPtr_GetHistoryValue_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.HistoryBoolField>.NativeClassPtr, 100664383);
				DebugUI.HistoryBoolField.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.HistoryBoolField>.NativeClassPtr, 100664384);
			}

			// Token: 0x06000A9F RID: 2719 RVA: 0x00033223 File Offset: 0x00031423
			public HistoryBoolField(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002F2 RID: 754
			// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x0003322C File Offset: 0x0003142C
			// (set) Token: 0x06000AA1 RID: 2721 RVA: 0x00033260 File Offset: 0x00031460
			public unsafe Il2CppReferenceArray<Func<bool>> field_Private_Il2CppReferenceArray_1_Func_1_Boolean_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.HistoryBoolField.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Func_1_Boolean_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Func<bool>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.HistoryBoolField.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Func_1_Boolean_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007B3 RID: 1971
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Func_1_Boolean_0;

			// Token: 0x040007B4 RID: 1972
			private static readonly IntPtr NativeMethodInfoPtr_get_historyGetter_Public_get_Il2CppReferenceArray_1_Func_1_Boolean_0;

			// Token: 0x040007B5 RID: 1973
			private static readonly IntPtr NativeMethodInfoPtr_set_historyGetter_Public_set_Void_Il2CppReferenceArray_1_Func_1_Boolean_0;

			// Token: 0x040007B6 RID: 1974
			private static readonly IntPtr NativeMethodInfoPtr_get_historyDepth_Public_get_Int32_0;

			// Token: 0x040007B7 RID: 1975
			private static readonly IntPtr NativeMethodInfoPtr_GetHistoryValue_Public_Boolean_Int32_0;

			// Token: 0x040007B8 RID: 1976
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000E0 RID: 224
		public class IntField : DebugUI.Field<int>
		{
			// Token: 0x06000AA2 RID: 2722 RVA: 0x00033288 File Offset: 0x00031488
			[CallerCount(0)]
			public unsafe override int ValidateValue(int value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.IntField.NativeMethodInfoPtr_ValidateValue_Public_Virtual_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000AA3 RID: 2723 RVA: 0x000332F8 File Offset: 0x000314F8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 930464, RefRangeEnd = 930466, XrefRangeStart = 930461, XrefRangeEnd = 930464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IntField()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.IntField>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.IntField.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AA4 RID: 2724 RVA: 0x00033344 File Offset: 0x00031544
			// Note: this type is marked as 'beforefieldinit'.
			static IntField()
			{
				Il2CppClassPointerStore<DebugUI.IntField>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "IntField");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.IntField>.NativeClassPtr);
				DebugUI.IntField.NativeFieldInfoPtr_min = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.IntField>.NativeClassPtr, "min");
				DebugUI.IntField.NativeFieldInfoPtr_max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.IntField>.NativeClassPtr, "max");
				DebugUI.IntField.NativeFieldInfoPtr_incStep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.IntField>.NativeClassPtr, "incStep");
				DebugUI.IntField.NativeFieldInfoPtr_intStepMult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.IntField>.NativeClassPtr, "intStepMult");
				DebugUI.IntField.NativeMethodInfoPtr_ValidateValue_Public_Virtual_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.IntField>.NativeClassPtr, 100664385);
				DebugUI.IntField.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.IntField>.NativeClassPtr, 100664386);
			}

			// Token: 0x06000AA5 RID: 2725 RVA: 0x000333E7 File Offset: 0x000315E7
			public IntField(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002F5 RID: 757
			// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x000333F0 File Offset: 0x000315F0
			// (set) Token: 0x06000AA7 RID: 2727 RVA: 0x00033424 File Offset: 0x00031624
			public unsafe Func<int> min
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.IntField.NativeFieldInfoPtr_min);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.IntField.NativeFieldInfoPtr_min), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002F6 RID: 758
			// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x0003344C File Offset: 0x0003164C
			// (set) Token: 0x06000AA9 RID: 2729 RVA: 0x00033480 File Offset: 0x00031680
			public unsafe Func<int> max
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.IntField.NativeFieldInfoPtr_max);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.IntField.NativeFieldInfoPtr_max), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002F7 RID: 759
			// (get) Token: 0x06000AAA RID: 2730 RVA: 0x000334A8 File Offset: 0x000316A8
			// (set) Token: 0x06000AAB RID: 2731 RVA: 0x000334D0 File Offset: 0x000316D0
			public unsafe int incStep
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.IntField.NativeFieldInfoPtr_incStep);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.IntField.NativeFieldInfoPtr_incStep)) = value;
				}
			}

			// Token: 0x170002F8 RID: 760
			// (get) Token: 0x06000AAC RID: 2732 RVA: 0x000334F4 File Offset: 0x000316F4
			// (set) Token: 0x06000AAD RID: 2733 RVA: 0x0003351C File Offset: 0x0003171C
			public unsafe int intStepMult
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.IntField.NativeFieldInfoPtr_intStepMult);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.IntField.NativeFieldInfoPtr_intStepMult)) = value;
				}
			}

			// Token: 0x040007B9 RID: 1977
			private static readonly IntPtr NativeFieldInfoPtr_min;

			// Token: 0x040007BA RID: 1978
			private static readonly IntPtr NativeFieldInfoPtr_max;

			// Token: 0x040007BB RID: 1979
			private static readonly IntPtr NativeFieldInfoPtr_incStep;

			// Token: 0x040007BC RID: 1980
			private static readonly IntPtr NativeFieldInfoPtr_intStepMult;

			// Token: 0x040007BD RID: 1981
			private static readonly IntPtr NativeMethodInfoPtr_ValidateValue_Public_Virtual_Int32_Int32_0;

			// Token: 0x040007BE RID: 1982
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000E1 RID: 225
		public class UIntField : DebugUI.Field<uint>
		{
			// Token: 0x06000AAE RID: 2734 RVA: 0x00033540 File Offset: 0x00031740
			[CallerCount(0)]
			public unsafe override uint ValidateValue(uint value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.UIntField.NativeMethodInfoPtr_ValidateValue_Public_Virtual_UInt32_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000AAF RID: 2735 RVA: 0x000335B0 File Offset: 0x000317B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930466, XrefRangeEnd = 930469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UIntField()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.UIntField>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.UIntField.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AB0 RID: 2736 RVA: 0x000335FC File Offset: 0x000317FC
			// Note: this type is marked as 'beforefieldinit'.
			static UIntField()
			{
				Il2CppClassPointerStore<DebugUI.UIntField>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "UIntField");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.UIntField>.NativeClassPtr);
				DebugUI.UIntField.NativeFieldInfoPtr_min = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.UIntField>.NativeClassPtr, "min");
				DebugUI.UIntField.NativeFieldInfoPtr_max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.UIntField>.NativeClassPtr, "max");
				DebugUI.UIntField.NativeFieldInfoPtr_incStep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.UIntField>.NativeClassPtr, "incStep");
				DebugUI.UIntField.NativeFieldInfoPtr_intStepMult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.UIntField>.NativeClassPtr, "intStepMult");
				DebugUI.UIntField.NativeMethodInfoPtr_ValidateValue_Public_Virtual_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.UIntField>.NativeClassPtr, 100664387);
				DebugUI.UIntField.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.UIntField>.NativeClassPtr, 100664388);
			}

			// Token: 0x06000AB1 RID: 2737 RVA: 0x0003369F File Offset: 0x0003189F
			public UIntField(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002F9 RID: 761
			// (get) Token: 0x06000AB2 RID: 2738 RVA: 0x000336A8 File Offset: 0x000318A8
			// (set) Token: 0x06000AB3 RID: 2739 RVA: 0x000336DC File Offset: 0x000318DC
			public unsafe Func<uint> min
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.UIntField.NativeFieldInfoPtr_min);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<uint>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.UIntField.NativeFieldInfoPtr_min), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002FA RID: 762
			// (get) Token: 0x06000AB4 RID: 2740 RVA: 0x00033704 File Offset: 0x00031904
			// (set) Token: 0x06000AB5 RID: 2741 RVA: 0x00033738 File Offset: 0x00031938
			public unsafe Func<uint> max
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.UIntField.NativeFieldInfoPtr_max);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<uint>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.UIntField.NativeFieldInfoPtr_max), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002FB RID: 763
			// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x00033760 File Offset: 0x00031960
			// (set) Token: 0x06000AB7 RID: 2743 RVA: 0x00033788 File Offset: 0x00031988
			public unsafe uint incStep
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.UIntField.NativeFieldInfoPtr_incStep);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.UIntField.NativeFieldInfoPtr_incStep)) = value;
				}
			}

			// Token: 0x170002FC RID: 764
			// (get) Token: 0x06000AB8 RID: 2744 RVA: 0x000337AC File Offset: 0x000319AC
			// (set) Token: 0x06000AB9 RID: 2745 RVA: 0x000337D4 File Offset: 0x000319D4
			public unsafe uint intStepMult
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.UIntField.NativeFieldInfoPtr_intStepMult);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.UIntField.NativeFieldInfoPtr_intStepMult)) = value;
				}
			}

			// Token: 0x040007BF RID: 1983
			private static readonly IntPtr NativeFieldInfoPtr_min;

			// Token: 0x040007C0 RID: 1984
			private static readonly IntPtr NativeFieldInfoPtr_max;

			// Token: 0x040007C1 RID: 1985
			private static readonly IntPtr NativeFieldInfoPtr_incStep;

			// Token: 0x040007C2 RID: 1986
			private static readonly IntPtr NativeFieldInfoPtr_intStepMult;

			// Token: 0x040007C3 RID: 1987
			private static readonly IntPtr NativeMethodInfoPtr_ValidateValue_Public_Virtual_UInt32_UInt32_0;

			// Token: 0x040007C4 RID: 1988
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000E2 RID: 226
		public class FloatField : DebugUI.Field<float>
		{
			// Token: 0x06000ABA RID: 2746 RVA: 0x000337F8 File Offset: 0x000319F8
			[CallerCount(0)]
			public unsafe override float ValidateValue(float value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.FloatField.NativeMethodInfoPtr_ValidateValue_Public_Virtual_Single_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000ABB RID: 2747 RVA: 0x00033868 File Offset: 0x00031A68
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 930472, RefRangeEnd = 930490, XrefRangeStart = 930469, XrefRangeEnd = 930472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatField()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.FloatField>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.FloatField.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000ABC RID: 2748 RVA: 0x000338B4 File Offset: 0x00031AB4
			// Note: this type is marked as 'beforefieldinit'.
			static FloatField()
			{
				Il2CppClassPointerStore<DebugUI.FloatField>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "FloatField");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.FloatField>.NativeClassPtr);
				DebugUI.FloatField.NativeFieldInfoPtr_min = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.FloatField>.NativeClassPtr, "min");
				DebugUI.FloatField.NativeFieldInfoPtr_max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.FloatField>.NativeClassPtr, "max");
				DebugUI.FloatField.NativeFieldInfoPtr_incStep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.FloatField>.NativeClassPtr, "incStep");
				DebugUI.FloatField.NativeFieldInfoPtr_incStepMult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.FloatField>.NativeClassPtr, "incStepMult");
				DebugUI.FloatField.NativeFieldInfoPtr_decimals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.FloatField>.NativeClassPtr, "decimals");
				DebugUI.FloatField.NativeMethodInfoPtr_ValidateValue_Public_Virtual_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.FloatField>.NativeClassPtr, 100664389);
				DebugUI.FloatField.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.FloatField>.NativeClassPtr, 100664390);
			}

			// Token: 0x06000ABD RID: 2749 RVA: 0x0003396B File Offset: 0x00031B6B
			public FloatField(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002FD RID: 765
			// (get) Token: 0x06000ABE RID: 2750 RVA: 0x00033974 File Offset: 0x00031B74
			// (set) Token: 0x06000ABF RID: 2751 RVA: 0x000339A8 File Offset: 0x00031BA8
			public unsafe Func<float> min
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.FloatField.NativeFieldInfoPtr_min);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.FloatField.NativeFieldInfoPtr_min), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002FE RID: 766
			// (get) Token: 0x06000AC0 RID: 2752 RVA: 0x000339D0 File Offset: 0x00031BD0
			// (set) Token: 0x06000AC1 RID: 2753 RVA: 0x00033A04 File Offset: 0x00031C04
			public unsafe Func<float> max
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.FloatField.NativeFieldInfoPtr_max);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.FloatField.NativeFieldInfoPtr_max), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002FF RID: 767
			// (get) Token: 0x06000AC2 RID: 2754 RVA: 0x00033A2C File Offset: 0x00031C2C
			// (set) Token: 0x06000AC3 RID: 2755 RVA: 0x00033A54 File Offset: 0x00031C54
			public unsafe float incStep
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.FloatField.NativeFieldInfoPtr_incStep);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.FloatField.NativeFieldInfoPtr_incStep)) = value;
				}
			}

			// Token: 0x17000300 RID: 768
			// (get) Token: 0x06000AC4 RID: 2756 RVA: 0x00033A78 File Offset: 0x00031C78
			// (set) Token: 0x06000AC5 RID: 2757 RVA: 0x00033AA0 File Offset: 0x00031CA0
			public unsafe float incStepMult
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.FloatField.NativeFieldInfoPtr_incStepMult);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.FloatField.NativeFieldInfoPtr_incStepMult)) = value;
				}
			}

			// Token: 0x17000301 RID: 769
			// (get) Token: 0x06000AC6 RID: 2758 RVA: 0x00033AC4 File Offset: 0x00031CC4
			// (set) Token: 0x06000AC7 RID: 2759 RVA: 0x00033AEC File Offset: 0x00031CEC
			public unsafe int decimals
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.FloatField.NativeFieldInfoPtr_decimals);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.FloatField.NativeFieldInfoPtr_decimals)) = value;
				}
			}

			// Token: 0x040007C5 RID: 1989
			private static readonly IntPtr NativeFieldInfoPtr_min;

			// Token: 0x040007C6 RID: 1990
			private static readonly IntPtr NativeFieldInfoPtr_max;

			// Token: 0x040007C7 RID: 1991
			private static readonly IntPtr NativeFieldInfoPtr_incStep;

			// Token: 0x040007C8 RID: 1992
			private static readonly IntPtr NativeFieldInfoPtr_incStepMult;

			// Token: 0x040007C9 RID: 1993
			private static readonly IntPtr NativeFieldInfoPtr_decimals;

			// Token: 0x040007CA RID: 1994
			private static readonly IntPtr NativeMethodInfoPtr_ValidateValue_Public_Virtual_Single_Single_0;

			// Token: 0x040007CB RID: 1995
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000E3 RID: 227
		public static class EnumUtility : Object
		{
			// Token: 0x06000AC8 RID: 2760 RVA: 0x00033B10 File Offset: 0x00031D10
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 930536, RefRangeEnd = 930538, XrefRangeStart = 930514, XrefRangeEnd = 930536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Il2CppReferenceArray<GUIContent> MakeEnumNames(Type enumType)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(enumType);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.EnumUtility.NativeMethodInfoPtr_MakeEnumNames_Internal_Static_Il2CppReferenceArray_1_GUIContent_Type_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GUIContent>>(intPtr3) : null;
				}
			}

			// Token: 0x06000AC9 RID: 2761 RVA: 0x00033B70 File Offset: 0x00031D70
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 930552, RefRangeEnd = 930554, XrefRangeStart = 930538, XrefRangeEnd = 930552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Il2CppStructArray<int> MakeEnumValues(Type enumType)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(enumType);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.EnumUtility.NativeMethodInfoPtr_MakeEnumValues_Internal_Static_Il2CppStructArray_1_Int32_Type_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
				}
			}

			// Token: 0x06000ACA RID: 2762 RVA: 0x00033BD0 File Offset: 0x00031DD0
			// Note: this type is marked as 'beforefieldinit'.
			static EnumUtility()
			{
				Il2CppClassPointerStore<DebugUI.EnumUtility>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "EnumUtility");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.EnumUtility>.NativeClassPtr);
				DebugUI.EnumUtility.NativeMethodInfoPtr_MakeEnumNames_Internal_Static_Il2CppReferenceArray_1_GUIContent_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.EnumUtility>.NativeClassPtr, 100664391);
				DebugUI.EnumUtility.NativeMethodInfoPtr_MakeEnumValues_Internal_Static_Il2CppStructArray_1_Int32_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.EnumUtility>.NativeClassPtr, 100664392);
			}

			// Token: 0x06000ACB RID: 2763 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public EnumUtility(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040007CC RID: 1996
			private static readonly IntPtr NativeMethodInfoPtr_MakeEnumNames_Internal_Static_Il2CppReferenceArray_1_GUIContent_Type_0;

			// Token: 0x040007CD RID: 1997
			private static readonly IntPtr NativeMethodInfoPtr_MakeEnumValues_Internal_Static_Il2CppStructArray_1_Int32_Type_0;

			// Token: 0x020000E4 RID: 228
			[ObfuscatedName("UnityEngine.Rendering.DebugUI/EnumUtility/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique : Object
			{
				// Token: 0x06000ACC RID: 2764 RVA: 0x00033C24 File Offset: 0x00031E24
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.EnumUtility.ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.EnumUtility.ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000ACD RID: 2765 RVA: 0x00033C70 File Offset: 0x00031E70
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930490, XrefRangeEnd = 930514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe GUIContent _MakeEnumNames_b__0_0(FieldInfo fieldInfo)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(fieldInfo);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.EnumUtility.ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique.NativeMethodInfoPtr__MakeEnumNames_b__0_0_Internal_GUIContent_FieldInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIContent>(intPtr3) : null;
					}
				}

				// Token: 0x06000ACE RID: 2766 RVA: 0x00033CE0 File Offset: 0x00031EE0
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique()
				{
					Il2CppClassPointerStore<DebugUI.EnumUtility.ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI.EnumUtility>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.EnumUtility.ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique>.NativeClassPtr);
					DebugUI.EnumUtility.ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.EnumUtility.ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique>.NativeClassPtr, "<>9");
					DebugUI.EnumUtility.ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique.NativeFieldInfoPtr___9__0_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.EnumUtility.ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique>.NativeClassPtr, "<>9__0_0");
					DebugUI.EnumUtility.ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.EnumUtility.ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique>.NativeClassPtr, 100664394);
					DebugUI.EnumUtility.ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique.NativeMethodInfoPtr__MakeEnumNames_b__0_0_Internal_GUIContent_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.EnumUtility.ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique>.NativeClassPtr, 100664395);
				}

				// Token: 0x06000ACF RID: 2767 RVA: 0x00003BB0 File Offset: 0x00001DB0
				public ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000302 RID: 770
				// (get) Token: 0x06000AD0 RID: 2768 RVA: 0x00033D5C File Offset: 0x00031F5C
				// (set) Token: 0x06000AD1 RID: 2769 RVA: 0x00033D87 File Offset: 0x00031F87
				public unsafe static DebugUI.EnumUtility.ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugUI.EnumUtility.ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUI.EnumUtility.ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugUI.EnumUtility.ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000303 RID: 771
				// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x00033D9C File Offset: 0x00031F9C
				// (set) Token: 0x06000AD3 RID: 2771 RVA: 0x00033DC7 File Offset: 0x00031FC7
				public unsafe static Func<FieldInfo, GUIContent> __9__0_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugUI.EnumUtility.ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique.NativeFieldInfoPtr___9__0_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<FieldInfo, GUIContent>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugUI.EnumUtility.ObjectCompilerGeneratedNPrivateSealedObFu2FiGUUnique.NativeFieldInfoPtr___9__0_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040007CE RID: 1998
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x040007CF RID: 1999
				private static readonly IntPtr NativeFieldInfoPtr___9__0_0;

				// Token: 0x040007D0 RID: 2000
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040007D1 RID: 2001
				private static readonly IntPtr NativeMethodInfoPtr__MakeEnumNames_b__0_0_Internal_GUIContent_FieldInfo_0;
			}
		}

		// Token: 0x020000E5 RID: 229
		public class EnumField : DebugUI.Field<int>
		{
			// Token: 0x1700030A RID: 778
			// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x00033DDC File Offset: 0x00031FDC
			// (set) Token: 0x06000AD5 RID: 2773 RVA: 0x00033E34 File Offset: 0x00032034
			public unsafe Func<int> getIndex
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.EnumField.NativeMethodInfoPtr_get_getIndex_Public_get_Func_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<int>>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.EnumField.NativeMethodInfoPtr_set_getIndex_Public_set_Void_Func_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700030B RID: 779
			// (get) Token: 0x06000AD6 RID: 2774 RVA: 0x00033E90 File Offset: 0x00032090
			// (set) Token: 0x06000AD7 RID: 2775 RVA: 0x00033EE8 File Offset: 0x000320E8
			public unsafe Action<int> setIndex
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.EnumField.NativeMethodInfoPtr_get_setIndex_Public_get_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.EnumField.NativeMethodInfoPtr_set_setIndex_Public_set_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700030C RID: 780
			// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x00033F44 File Offset: 0x00032144
			// (set) Token: 0x06000AD9 RID: 2777 RVA: 0x00033F94 File Offset: 0x00032194
			public unsafe int currentIndex
			{
				[CallerCount(4)]
				[CachedScanResults(RefRangeStart = 930558, RefRangeEnd = 930562, XrefRangeStart = 930557, XrefRangeEnd = 930558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.EnumField.NativeMethodInfoPtr_get_currentIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 930563, RefRangeEnd = 930565, XrefRangeStart = 930562, XrefRangeEnd = 930563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.EnumField.NativeMethodInfoPtr_set_currentIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700030D RID: 781
			// (set) Token: 0x06000ADA RID: 2778 RVA: 0x00033FE8 File Offset: 0x000321E8
			public unsafe Type autoEnum
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 930581, RefRangeEnd = 930592, XrefRangeStart = 930565, XrefRangeEnd = 930581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.EnumField.NativeMethodInfoPtr_set_autoEnum_Public_set_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000ADB RID: 2779 RVA: 0x00034044 File Offset: 0x00032244
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 930628, RefRangeEnd = 930632, XrefRangeStart = 930592, XrefRangeEnd = 930628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void InitQuickSeparators()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.EnumField.NativeMethodInfoPtr_InitQuickSeparators_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000ADC RID: 2780 RVA: 0x00034088 File Offset: 0x00032288
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930632, XrefRangeEnd = 930641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void InitIndexes()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.EnumField.NativeMethodInfoPtr_InitIndexes_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000ADD RID: 2781 RVA: 0x000340CC File Offset: 0x000322CC
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 930644, RefRangeEnd = 930655, XrefRangeStart = 930641, XrefRangeEnd = 930644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EnumField()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.EnumField.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000ADE RID: 2782 RVA: 0x00034118 File Offset: 0x00032318
			// Note: this type is marked as 'beforefieldinit'.
			static EnumField()
			{
				Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "EnumField");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr);
				DebugUI.EnumField.NativeFieldInfoPtr_enumNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr, "enumNames");
				DebugUI.EnumField.NativeFieldInfoPtr_enumValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr, "enumValues");
				DebugUI.EnumField.NativeFieldInfoPtr_quickSeparators = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr, "quickSeparators");
				DebugUI.EnumField.NativeFieldInfoPtr_indexes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr, "indexes");
				DebugUI.EnumField.NativeFieldInfoPtr_field_Private_Func_1_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr, "<getIndex>k__BackingField");
				DebugUI.EnumField.NativeFieldInfoPtr_field_Private_Action_1_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr, "<setIndex>k__BackingField");
				DebugUI.EnumField.NativeMethodInfoPtr_get_getIndex_Public_get_Func_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr, 100664396);
				DebugUI.EnumField.NativeMethodInfoPtr_set_getIndex_Public_set_Void_Func_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr, 100664397);
				DebugUI.EnumField.NativeMethodInfoPtr_get_setIndex_Public_get_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr, 100664398);
				DebugUI.EnumField.NativeMethodInfoPtr_set_setIndex_Public_set_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr, 100664399);
				DebugUI.EnumField.NativeMethodInfoPtr_get_currentIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr, 100664400);
				DebugUI.EnumField.NativeMethodInfoPtr_set_currentIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr, 100664401);
				DebugUI.EnumField.NativeMethodInfoPtr_set_autoEnum_Public_set_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr, 100664402);
				DebugUI.EnumField.NativeMethodInfoPtr_InitQuickSeparators_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr, 100664403);
				DebugUI.EnumField.NativeMethodInfoPtr_InitIndexes_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr, 100664404);
				DebugUI.EnumField.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr, 100664405);
			}

			// Token: 0x06000ADF RID: 2783 RVA: 0x000333E7 File Offset: 0x000315E7
			public EnumField(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000304 RID: 772
			// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x00034284 File Offset: 0x00032484
			// (set) Token: 0x06000AE1 RID: 2785 RVA: 0x000342B8 File Offset: 0x000324B8
			public unsafe Il2CppReferenceArray<GUIContent> enumNames
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.EnumField.NativeFieldInfoPtr_enumNames);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GUIContent>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.EnumField.NativeFieldInfoPtr_enumNames), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000305 RID: 773
			// (get) Token: 0x06000AE2 RID: 2786 RVA: 0x000342E0 File Offset: 0x000324E0
			// (set) Token: 0x06000AE3 RID: 2787 RVA: 0x00034314 File Offset: 0x00032514
			public unsafe Il2CppStructArray<int> enumValues
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.EnumField.NativeFieldInfoPtr_enumValues);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.EnumField.NativeFieldInfoPtr_enumValues), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000306 RID: 774
			// (get) Token: 0x06000AE4 RID: 2788 RVA: 0x0003433C File Offset: 0x0003253C
			// (set) Token: 0x06000AE5 RID: 2789 RVA: 0x00034370 File Offset: 0x00032570
			public unsafe Il2CppStructArray<int> quickSeparators
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.EnumField.NativeFieldInfoPtr_quickSeparators);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.EnumField.NativeFieldInfoPtr_quickSeparators), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000307 RID: 775
			// (get) Token: 0x06000AE6 RID: 2790 RVA: 0x00034398 File Offset: 0x00032598
			// (set) Token: 0x06000AE7 RID: 2791 RVA: 0x000343CC File Offset: 0x000325CC
			public unsafe Il2CppStructArray<int> indexes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.EnumField.NativeFieldInfoPtr_indexes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.EnumField.NativeFieldInfoPtr_indexes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000308 RID: 776
			// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x000343F4 File Offset: 0x000325F4
			// (set) Token: 0x06000AE9 RID: 2793 RVA: 0x00034428 File Offset: 0x00032628
			public unsafe Func<int> field_Private_Func_1_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.EnumField.NativeFieldInfoPtr_field_Private_Func_1_Int32_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.EnumField.NativeFieldInfoPtr_field_Private_Func_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000309 RID: 777
			// (get) Token: 0x06000AEA RID: 2794 RVA: 0x00034450 File Offset: 0x00032650
			// (set) Token: 0x06000AEB RID: 2795 RVA: 0x00034484 File Offset: 0x00032684
			public unsafe Action<int> field_Private_Action_1_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.EnumField.NativeFieldInfoPtr_field_Private_Action_1_Int32_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.EnumField.NativeFieldInfoPtr_field_Private_Action_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007D2 RID: 2002
			private static readonly IntPtr NativeFieldInfoPtr_enumNames;

			// Token: 0x040007D3 RID: 2003
			private static readonly IntPtr NativeFieldInfoPtr_enumValues;

			// Token: 0x040007D4 RID: 2004
			private static readonly IntPtr NativeFieldInfoPtr_quickSeparators;

			// Token: 0x040007D5 RID: 2005
			private static readonly IntPtr NativeFieldInfoPtr_indexes;

			// Token: 0x040007D6 RID: 2006
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_1_Int32_0;

			// Token: 0x040007D7 RID: 2007
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_1_Int32_0;

			// Token: 0x040007D8 RID: 2008
			private static readonly IntPtr NativeMethodInfoPtr_get_getIndex_Public_get_Func_1_Int32_0;

			// Token: 0x040007D9 RID: 2009
			private static readonly IntPtr NativeMethodInfoPtr_set_getIndex_Public_set_Void_Func_1_Int32_0;

			// Token: 0x040007DA RID: 2010
			private static readonly IntPtr NativeMethodInfoPtr_get_setIndex_Public_get_Action_1_Int32_0;

			// Token: 0x040007DB RID: 2011
			private static readonly IntPtr NativeMethodInfoPtr_set_setIndex_Public_set_Void_Action_1_Int32_0;

			// Token: 0x040007DC RID: 2012
			private static readonly IntPtr NativeMethodInfoPtr_get_currentIndex_Public_get_Int32_0;

			// Token: 0x040007DD RID: 2013
			private static readonly IntPtr NativeMethodInfoPtr_set_currentIndex_Public_set_Void_Int32_0;

			// Token: 0x040007DE RID: 2014
			private static readonly IntPtr NativeMethodInfoPtr_set_autoEnum_Public_set_Void_Type_0;

			// Token: 0x040007DF RID: 2015
			private static readonly IntPtr NativeMethodInfoPtr_InitQuickSeparators_Internal_Void_0;

			// Token: 0x040007E0 RID: 2016
			private static readonly IntPtr NativeMethodInfoPtr_InitIndexes_Internal_Void_0;

			// Token: 0x040007E1 RID: 2017
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x020000E6 RID: 230
			[ObfuscatedName("UnityEngine.Rendering.DebugUI/EnumField/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique : Object
			{
				// Token: 0x06000AEC RID: 2796 RVA: 0x000344AC File Offset: 0x000326AC
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.EnumField.ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.EnumField.ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000AED RID: 2797 RVA: 0x000344F8 File Offset: 0x000326F8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930554, XrefRangeEnd = 930557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe string _InitQuickSeparators_b__17_0(GUIContent x)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.EnumField.ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique.NativeMethodInfoPtr__InitQuickSeparators_b__17_0_Internal_String_GUIContent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
				}

				// Token: 0x06000AEE RID: 2798 RVA: 0x0003455C File Offset: 0x0003275C
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique()
				{
					Il2CppClassPointerStore<DebugUI.EnumField.ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI.EnumField>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.EnumField.ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique>.NativeClassPtr);
					DebugUI.EnumField.ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.EnumField.ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique>.NativeClassPtr, "<>9");
					DebugUI.EnumField.ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique.NativeFieldInfoPtr___9__17_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.EnumField.ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique>.NativeClassPtr, "<>9__17_0");
					DebugUI.EnumField.ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.EnumField.ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique>.NativeClassPtr, 100664407);
					DebugUI.EnumField.ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique.NativeMethodInfoPtr__InitQuickSeparators_b__17_0_Internal_String_GUIContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.EnumField.ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique>.NativeClassPtr, 100664408);
				}

				// Token: 0x06000AEF RID: 2799 RVA: 0x00003BB0 File Offset: 0x00001DB0
				public ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700030E RID: 782
				// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x000345D8 File Offset: 0x000327D8
				// (set) Token: 0x06000AF1 RID: 2801 RVA: 0x00034603 File Offset: 0x00032803
				public unsafe static DebugUI.EnumField.ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugUI.EnumField.ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUI.EnumField.ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugUI.EnumField.ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700030F RID: 783
				// (get) Token: 0x06000AF2 RID: 2802 RVA: 0x00034618 File Offset: 0x00032818
				// (set) Token: 0x06000AF3 RID: 2803 RVA: 0x00034643 File Offset: 0x00032843
				public unsafe static Func<GUIContent, string> __9__17_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugUI.EnumField.ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique.NativeFieldInfoPtr___9__17_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<GUIContent, string>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugUI.EnumField.ObjectCompilerGeneratedNPrivateSealedObFu2GUStUnique.NativeFieldInfoPtr___9__17_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040007E2 RID: 2018
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x040007E3 RID: 2019
				private static readonly IntPtr NativeFieldInfoPtr___9__17_0;

				// Token: 0x040007E4 RID: 2020
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040007E5 RID: 2021
				private static readonly IntPtr NativeMethodInfoPtr__InitQuickSeparators_b__17_0_Internal_String_GUIContent_0;
			}
		}

		// Token: 0x020000E7 RID: 231
		public class HistoryEnumField : DebugUI.EnumField
		{
			// Token: 0x17000311 RID: 785
			// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x00034658 File Offset: 0x00032858
			// (set) Token: 0x06000AF5 RID: 2805 RVA: 0x000346B0 File Offset: 0x000328B0
			public unsafe Il2CppReferenceArray<Func<int>> historyIndexGetter
			{
				[CallerCount(6)]
				[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.HistoryEnumField.NativeMethodInfoPtr_get_historyIndexGetter_Public_get_Il2CppReferenceArray_1_Func_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Func<int>>>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.HistoryEnumField.NativeMethodInfoPtr_set_historyIndexGetter_Public_set_Void_Il2CppReferenceArray_1_Func_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000312 RID: 786
			// (get) Token: 0x06000AF6 RID: 2806 RVA: 0x0003470C File Offset: 0x0003290C
			public unsafe int historyDepth
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 930655, RefRangeEnd = 930657, XrefRangeStart = 930655, XrefRangeEnd = 930655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.HistoryEnumField.NativeMethodInfoPtr_get_historyDepth_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000AF7 RID: 2807 RVA: 0x0003475C File Offset: 0x0003295C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 930659, RefRangeEnd = 930660, XrefRangeStart = 930657, XrefRangeEnd = 930659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int GetHistoryValue(int historyIndex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref historyIndex;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.HistoryEnumField.NativeMethodInfoPtr_GetHistoryValue_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000AF8 RID: 2808 RVA: 0x000347C0 File Offset: 0x000329C0
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 930644, RefRangeEnd = 930655, XrefRangeStart = 930644, XrefRangeEnd = 930655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe HistoryEnumField()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.HistoryEnumField>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.HistoryEnumField.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AF9 RID: 2809 RVA: 0x0003480C File Offset: 0x00032A0C
			// Note: this type is marked as 'beforefieldinit'.
			static HistoryEnumField()
			{
				Il2CppClassPointerStore<DebugUI.HistoryEnumField>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "HistoryEnumField");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.HistoryEnumField>.NativeClassPtr);
				DebugUI.HistoryEnumField.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Func_1_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.HistoryEnumField>.NativeClassPtr, "<historyIndexGetter>k__BackingField");
				DebugUI.HistoryEnumField.NativeMethodInfoPtr_get_historyIndexGetter_Public_get_Il2CppReferenceArray_1_Func_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.HistoryEnumField>.NativeClassPtr, 100664409);
				DebugUI.HistoryEnumField.NativeMethodInfoPtr_set_historyIndexGetter_Public_set_Void_Il2CppReferenceArray_1_Func_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.HistoryEnumField>.NativeClassPtr, 100664410);
				DebugUI.HistoryEnumField.NativeMethodInfoPtr_get_historyDepth_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.HistoryEnumField>.NativeClassPtr, 100664411);
				DebugUI.HistoryEnumField.NativeMethodInfoPtr_GetHistoryValue_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.HistoryEnumField>.NativeClassPtr, 100664412);
				DebugUI.HistoryEnumField.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.HistoryEnumField>.NativeClassPtr, 100664413);
			}

			// Token: 0x06000AFA RID: 2810 RVA: 0x000348AF File Offset: 0x00032AAF
			public HistoryEnumField(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000310 RID: 784
			// (get) Token: 0x06000AFB RID: 2811 RVA: 0x000348B8 File Offset: 0x00032AB8
			// (set) Token: 0x06000AFC RID: 2812 RVA: 0x000348EC File Offset: 0x00032AEC
			public unsafe Il2CppReferenceArray<Func<int>> field_Private_Il2CppReferenceArray_1_Func_1_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.HistoryEnumField.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Func_1_Int32_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Func<int>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.HistoryEnumField.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Func_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007E6 RID: 2022
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Func_1_Int32_0;

			// Token: 0x040007E7 RID: 2023
			private static readonly IntPtr NativeMethodInfoPtr_get_historyIndexGetter_Public_get_Il2CppReferenceArray_1_Func_1_Int32_0;

			// Token: 0x040007E8 RID: 2024
			private static readonly IntPtr NativeMethodInfoPtr_set_historyIndexGetter_Public_set_Void_Il2CppReferenceArray_1_Func_1_Int32_0;

			// Token: 0x040007E9 RID: 2025
			private static readonly IntPtr NativeMethodInfoPtr_get_historyDepth_Public_get_Int32_0;

			// Token: 0x040007EA RID: 2026
			private static readonly IntPtr NativeMethodInfoPtr_GetHistoryValue_Public_Int32_Int32_0;

			// Token: 0x040007EB RID: 2027
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000E8 RID: 232
		public class BitField : DebugUI.Field<Enum>
		{
			// Token: 0x17000316 RID: 790
			// (get) Token: 0x06000AFD RID: 2813 RVA: 0x00034914 File Offset: 0x00032B14
			// (set) Token: 0x06000AFE RID: 2814 RVA: 0x0003496C File Offset: 0x00032B6C
			public unsafe Il2CppReferenceArray<GUIContent> enumNames
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.BitField.NativeMethodInfoPtr_get_enumNames_Public_get_Il2CppReferenceArray_1_GUIContent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GUIContent>>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.BitField.NativeMethodInfoPtr_set_enumNames_Private_set_Void_Il2CppReferenceArray_1_GUIContent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000317 RID: 791
			// (get) Token: 0x06000AFF RID: 2815 RVA: 0x000349C8 File Offset: 0x00032BC8
			// (set) Token: 0x06000B00 RID: 2816 RVA: 0x00034A20 File Offset: 0x00032C20
			public unsafe Il2CppStructArray<int> enumValues
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.BitField.NativeMethodInfoPtr_get_enumValues_Public_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.BitField.NativeMethodInfoPtr_set_enumValues_Private_set_Void_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000318 RID: 792
			// (get) Token: 0x06000B01 RID: 2817 RVA: 0x00034A7C File Offset: 0x00032C7C
			// (set) Token: 0x06000B02 RID: 2818 RVA: 0x00034AD4 File Offset: 0x00032CD4
			public unsafe Type enumType
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.BitField.NativeMethodInfoPtr_get_enumType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
				}
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 930665, RefRangeEnd = 930666, XrefRangeStart = 930660, XrefRangeEnd = 930665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.BitField.NativeMethodInfoPtr_set_enumType_Public_set_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000B03 RID: 2819 RVA: 0x00034B30 File Offset: 0x00032D30
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 930669, RefRangeEnd = 930670, XrefRangeStart = 930666, XrefRangeEnd = 930669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BitField()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.BitField>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.BitField.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B04 RID: 2820 RVA: 0x00034B7C File Offset: 0x00032D7C
			// Note: this type is marked as 'beforefieldinit'.
			static BitField()
			{
				Il2CppClassPointerStore<DebugUI.BitField>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "BitField");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.BitField>.NativeClassPtr);
				DebugUI.BitField.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_GUIContent_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.BitField>.NativeClassPtr, "<enumNames>k__BackingField");
				DebugUI.BitField.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.BitField>.NativeClassPtr, "<enumValues>k__BackingField");
				DebugUI.BitField.NativeFieldInfoPtr_m_EnumType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.BitField>.NativeClassPtr, "m_EnumType");
				DebugUI.BitField.NativeMethodInfoPtr_get_enumNames_Public_get_Il2CppReferenceArray_1_GUIContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.BitField>.NativeClassPtr, 100664414);
				DebugUI.BitField.NativeMethodInfoPtr_set_enumNames_Private_set_Void_Il2CppReferenceArray_1_GUIContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.BitField>.NativeClassPtr, 100664415);
				DebugUI.BitField.NativeMethodInfoPtr_get_enumValues_Public_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.BitField>.NativeClassPtr, 100664416);
				DebugUI.BitField.NativeMethodInfoPtr_set_enumValues_Private_set_Void_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.BitField>.NativeClassPtr, 100664417);
				DebugUI.BitField.NativeMethodInfoPtr_get_enumType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.BitField>.NativeClassPtr, 100664418);
				DebugUI.BitField.NativeMethodInfoPtr_set_enumType_Public_set_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.BitField>.NativeClassPtr, 100664419);
				DebugUI.BitField.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.BitField>.NativeClassPtr, 100664420);
			}

			// Token: 0x06000B05 RID: 2821 RVA: 0x00034C6F File Offset: 0x00032E6F
			public BitField(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000313 RID: 787
			// (get) Token: 0x06000B06 RID: 2822 RVA: 0x00034C78 File Offset: 0x00032E78
			// (set) Token: 0x06000B07 RID: 2823 RVA: 0x00034CAC File Offset: 0x00032EAC
			public unsafe Il2CppReferenceArray<GUIContent> field_Private_Il2CppReferenceArray_1_GUIContent_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.BitField.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_GUIContent_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GUIContent>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.BitField.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_GUIContent_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000314 RID: 788
			// (get) Token: 0x06000B08 RID: 2824 RVA: 0x00034CD4 File Offset: 0x00032ED4
			// (set) Token: 0x06000B09 RID: 2825 RVA: 0x00034D08 File Offset: 0x00032F08
			public unsafe Il2CppStructArray<int> field_Private_Il2CppStructArray_1_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.BitField.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.BitField.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000315 RID: 789
			// (get) Token: 0x06000B0A RID: 2826 RVA: 0x00034D30 File Offset: 0x00032F30
			// (set) Token: 0x06000B0B RID: 2827 RVA: 0x00034D64 File Offset: 0x00032F64
			public unsafe Type m_EnumType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.BitField.NativeFieldInfoPtr_m_EnumType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.BitField.NativeFieldInfoPtr_m_EnumType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007EC RID: 2028
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_GUIContent_0;

			// Token: 0x040007ED RID: 2029
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0;

			// Token: 0x040007EE RID: 2030
			private static readonly IntPtr NativeFieldInfoPtr_m_EnumType;

			// Token: 0x040007EF RID: 2031
			private static readonly IntPtr NativeMethodInfoPtr_get_enumNames_Public_get_Il2CppReferenceArray_1_GUIContent_0;

			// Token: 0x040007F0 RID: 2032
			private static readonly IntPtr NativeMethodInfoPtr_set_enumNames_Private_set_Void_Il2CppReferenceArray_1_GUIContent_0;

			// Token: 0x040007F1 RID: 2033
			private static readonly IntPtr NativeMethodInfoPtr_get_enumValues_Public_get_Il2CppStructArray_1_Int32_0;

			// Token: 0x040007F2 RID: 2034
			private static readonly IntPtr NativeMethodInfoPtr_set_enumValues_Private_set_Void_Il2CppStructArray_1_Int32_0;

			// Token: 0x040007F3 RID: 2035
			private static readonly IntPtr NativeMethodInfoPtr_get_enumType_Public_get_Type_0;

			// Token: 0x040007F4 RID: 2036
			private static readonly IntPtr NativeMethodInfoPtr_set_enumType_Public_set_Void_Type_0;

			// Token: 0x040007F5 RID: 2037
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000E9 RID: 233
		public class ColorField : DebugUI.Field<Color>
		{
			// Token: 0x06000B0C RID: 2828 RVA: 0x00034D8C File Offset: 0x00032F8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930670, XrefRangeEnd = 930673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Color ValidateValue(Color value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.ColorField.NativeMethodInfoPtr_ValidateValue_Public_Virtual_Color_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000B0D RID: 2829 RVA: 0x00034DFC File Offset: 0x00032FFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930673, XrefRangeEnd = 930676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ColorField()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.ColorField>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.ColorField.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B0E RID: 2830 RVA: 0x00034E48 File Offset: 0x00033048
			// Note: this type is marked as 'beforefieldinit'.
			static ColorField()
			{
				Il2CppClassPointerStore<DebugUI.ColorField>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "ColorField");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.ColorField>.NativeClassPtr);
				DebugUI.ColorField.NativeFieldInfoPtr_hdr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.ColorField>.NativeClassPtr, "hdr");
				DebugUI.ColorField.NativeFieldInfoPtr_showAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.ColorField>.NativeClassPtr, "showAlpha");
				DebugUI.ColorField.NativeFieldInfoPtr_showPicker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.ColorField>.NativeClassPtr, "showPicker");
				DebugUI.ColorField.NativeFieldInfoPtr_incStep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.ColorField>.NativeClassPtr, "incStep");
				DebugUI.ColorField.NativeFieldInfoPtr_incStepMult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.ColorField>.NativeClassPtr, "incStepMult");
				DebugUI.ColorField.NativeFieldInfoPtr_decimals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.ColorField>.NativeClassPtr, "decimals");
				DebugUI.ColorField.NativeMethodInfoPtr_ValidateValue_Public_Virtual_Color_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.ColorField>.NativeClassPtr, 100664421);
				DebugUI.ColorField.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.ColorField>.NativeClassPtr, 100664422);
			}

			// Token: 0x06000B0F RID: 2831 RVA: 0x00034F13 File Offset: 0x00033113
			public ColorField(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000319 RID: 793
			// (get) Token: 0x06000B10 RID: 2832 RVA: 0x00034F1C File Offset: 0x0003311C
			// (set) Token: 0x06000B11 RID: 2833 RVA: 0x00034F44 File Offset: 0x00033144
			public unsafe bool hdr
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.ColorField.NativeFieldInfoPtr_hdr);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.ColorField.NativeFieldInfoPtr_hdr)) = value;
				}
			}

			// Token: 0x1700031A RID: 794
			// (get) Token: 0x06000B12 RID: 2834 RVA: 0x00034F68 File Offset: 0x00033168
			// (set) Token: 0x06000B13 RID: 2835 RVA: 0x00034F90 File Offset: 0x00033190
			public unsafe bool showAlpha
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.ColorField.NativeFieldInfoPtr_showAlpha);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.ColorField.NativeFieldInfoPtr_showAlpha)) = value;
				}
			}

			// Token: 0x1700031B RID: 795
			// (get) Token: 0x06000B14 RID: 2836 RVA: 0x00034FB4 File Offset: 0x000331B4
			// (set) Token: 0x06000B15 RID: 2837 RVA: 0x00034FDC File Offset: 0x000331DC
			public unsafe bool showPicker
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.ColorField.NativeFieldInfoPtr_showPicker);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.ColorField.NativeFieldInfoPtr_showPicker)) = value;
				}
			}

			// Token: 0x1700031C RID: 796
			// (get) Token: 0x06000B16 RID: 2838 RVA: 0x00035000 File Offset: 0x00033200
			// (set) Token: 0x06000B17 RID: 2839 RVA: 0x00035028 File Offset: 0x00033228
			public unsafe float incStep
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.ColorField.NativeFieldInfoPtr_incStep);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.ColorField.NativeFieldInfoPtr_incStep)) = value;
				}
			}

			// Token: 0x1700031D RID: 797
			// (get) Token: 0x06000B18 RID: 2840 RVA: 0x0003504C File Offset: 0x0003324C
			// (set) Token: 0x06000B19 RID: 2841 RVA: 0x00035074 File Offset: 0x00033274
			public unsafe float incStepMult
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.ColorField.NativeFieldInfoPtr_incStepMult);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.ColorField.NativeFieldInfoPtr_incStepMult)) = value;
				}
			}

			// Token: 0x1700031E RID: 798
			// (get) Token: 0x06000B1A RID: 2842 RVA: 0x00035098 File Offset: 0x00033298
			// (set) Token: 0x06000B1B RID: 2843 RVA: 0x000350C0 File Offset: 0x000332C0
			public unsafe int decimals
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.ColorField.NativeFieldInfoPtr_decimals);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.ColorField.NativeFieldInfoPtr_decimals)) = value;
				}
			}

			// Token: 0x040007F6 RID: 2038
			private static readonly IntPtr NativeFieldInfoPtr_hdr;

			// Token: 0x040007F7 RID: 2039
			private static readonly IntPtr NativeFieldInfoPtr_showAlpha;

			// Token: 0x040007F8 RID: 2040
			private static readonly IntPtr NativeFieldInfoPtr_showPicker;

			// Token: 0x040007F9 RID: 2041
			private static readonly IntPtr NativeFieldInfoPtr_incStep;

			// Token: 0x040007FA RID: 2042
			private static readonly IntPtr NativeFieldInfoPtr_incStepMult;

			// Token: 0x040007FB RID: 2043
			private static readonly IntPtr NativeFieldInfoPtr_decimals;

			// Token: 0x040007FC RID: 2044
			private static readonly IntPtr NativeMethodInfoPtr_ValidateValue_Public_Virtual_Color_Color_0;

			// Token: 0x040007FD RID: 2045
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000EA RID: 234
		public class Vector2Field : DebugUI.Field<Vector2>
		{
			// Token: 0x06000B1C RID: 2844 RVA: 0x000350E4 File Offset: 0x000332E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930676, XrefRangeEnd = 930679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector2Field()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.Vector2Field>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Vector2Field.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B1D RID: 2845 RVA: 0x00035130 File Offset: 0x00033330
			// Note: this type is marked as 'beforefieldinit'.
			static Vector2Field()
			{
				Il2CppClassPointerStore<DebugUI.Vector2Field>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "Vector2Field");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.Vector2Field>.NativeClassPtr);
				DebugUI.Vector2Field.NativeFieldInfoPtr_incStep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Vector2Field>.NativeClassPtr, "incStep");
				DebugUI.Vector2Field.NativeFieldInfoPtr_incStepMult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Vector2Field>.NativeClassPtr, "incStepMult");
				DebugUI.Vector2Field.NativeFieldInfoPtr_decimals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Vector2Field>.NativeClassPtr, "decimals");
				DebugUI.Vector2Field.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Vector2Field>.NativeClassPtr, 100664423);
			}

			// Token: 0x06000B1E RID: 2846 RVA: 0x000351AB File Offset: 0x000333AB
			public Vector2Field(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700031F RID: 799
			// (get) Token: 0x06000B1F RID: 2847 RVA: 0x000351B4 File Offset: 0x000333B4
			// (set) Token: 0x06000B20 RID: 2848 RVA: 0x000351DC File Offset: 0x000333DC
			public unsafe float incStep
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Vector2Field.NativeFieldInfoPtr_incStep);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Vector2Field.NativeFieldInfoPtr_incStep)) = value;
				}
			}

			// Token: 0x17000320 RID: 800
			// (get) Token: 0x06000B21 RID: 2849 RVA: 0x00035200 File Offset: 0x00033400
			// (set) Token: 0x06000B22 RID: 2850 RVA: 0x00035228 File Offset: 0x00033428
			public unsafe float incStepMult
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Vector2Field.NativeFieldInfoPtr_incStepMult);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Vector2Field.NativeFieldInfoPtr_incStepMult)) = value;
				}
			}

			// Token: 0x17000321 RID: 801
			// (get) Token: 0x06000B23 RID: 2851 RVA: 0x0003524C File Offset: 0x0003344C
			// (set) Token: 0x06000B24 RID: 2852 RVA: 0x00035274 File Offset: 0x00033474
			public unsafe int decimals
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Vector2Field.NativeFieldInfoPtr_decimals);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Vector2Field.NativeFieldInfoPtr_decimals)) = value;
				}
			}

			// Token: 0x040007FE RID: 2046
			private static readonly IntPtr NativeFieldInfoPtr_incStep;

			// Token: 0x040007FF RID: 2047
			private static readonly IntPtr NativeFieldInfoPtr_incStepMult;

			// Token: 0x04000800 RID: 2048
			private static readonly IntPtr NativeFieldInfoPtr_decimals;

			// Token: 0x04000801 RID: 2049
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000EB RID: 235
		public class Vector3Field : DebugUI.Field<Vector3>
		{
			// Token: 0x06000B25 RID: 2853 RVA: 0x00035298 File Offset: 0x00033498
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930679, XrefRangeEnd = 930682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3Field()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.Vector3Field>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Vector3Field.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B26 RID: 2854 RVA: 0x000352E4 File Offset: 0x000334E4
			// Note: this type is marked as 'beforefieldinit'.
			static Vector3Field()
			{
				Il2CppClassPointerStore<DebugUI.Vector3Field>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "Vector3Field");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.Vector3Field>.NativeClassPtr);
				DebugUI.Vector3Field.NativeFieldInfoPtr_incStep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Vector3Field>.NativeClassPtr, "incStep");
				DebugUI.Vector3Field.NativeFieldInfoPtr_incStepMult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Vector3Field>.NativeClassPtr, "incStepMult");
				DebugUI.Vector3Field.NativeFieldInfoPtr_decimals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Vector3Field>.NativeClassPtr, "decimals");
				DebugUI.Vector3Field.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Vector3Field>.NativeClassPtr, 100664424);
			}

			// Token: 0x06000B27 RID: 2855 RVA: 0x0003535F File Offset: 0x0003355F
			public Vector3Field(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000322 RID: 802
			// (get) Token: 0x06000B28 RID: 2856 RVA: 0x00035368 File Offset: 0x00033568
			// (set) Token: 0x06000B29 RID: 2857 RVA: 0x00035390 File Offset: 0x00033590
			public unsafe float incStep
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Vector3Field.NativeFieldInfoPtr_incStep);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Vector3Field.NativeFieldInfoPtr_incStep)) = value;
				}
			}

			// Token: 0x17000323 RID: 803
			// (get) Token: 0x06000B2A RID: 2858 RVA: 0x000353B4 File Offset: 0x000335B4
			// (set) Token: 0x06000B2B RID: 2859 RVA: 0x000353DC File Offset: 0x000335DC
			public unsafe float incStepMult
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Vector3Field.NativeFieldInfoPtr_incStepMult);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Vector3Field.NativeFieldInfoPtr_incStepMult)) = value;
				}
			}

			// Token: 0x17000324 RID: 804
			// (get) Token: 0x06000B2C RID: 2860 RVA: 0x00035400 File Offset: 0x00033600
			// (set) Token: 0x06000B2D RID: 2861 RVA: 0x00035428 File Offset: 0x00033628
			public unsafe int decimals
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Vector3Field.NativeFieldInfoPtr_decimals);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Vector3Field.NativeFieldInfoPtr_decimals)) = value;
				}
			}

			// Token: 0x04000802 RID: 2050
			private static readonly IntPtr NativeFieldInfoPtr_incStep;

			// Token: 0x04000803 RID: 2051
			private static readonly IntPtr NativeFieldInfoPtr_incStepMult;

			// Token: 0x04000804 RID: 2052
			private static readonly IntPtr NativeFieldInfoPtr_decimals;

			// Token: 0x04000805 RID: 2053
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000EC RID: 236
		public class Vector4Field : DebugUI.Field<Vector4>
		{
			// Token: 0x06000B2E RID: 2862 RVA: 0x0003544C File Offset: 0x0003364C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930682, XrefRangeEnd = 930685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector4Field()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.Vector4Field>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Vector4Field.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B2F RID: 2863 RVA: 0x00035498 File Offset: 0x00033698
			// Note: this type is marked as 'beforefieldinit'.
			static Vector4Field()
			{
				Il2CppClassPointerStore<DebugUI.Vector4Field>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "Vector4Field");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.Vector4Field>.NativeClassPtr);
				DebugUI.Vector4Field.NativeFieldInfoPtr_incStep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Vector4Field>.NativeClassPtr, "incStep");
				DebugUI.Vector4Field.NativeFieldInfoPtr_incStepMult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Vector4Field>.NativeClassPtr, "incStepMult");
				DebugUI.Vector4Field.NativeFieldInfoPtr_decimals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Vector4Field>.NativeClassPtr, "decimals");
				DebugUI.Vector4Field.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Vector4Field>.NativeClassPtr, 100664425);
			}

			// Token: 0x06000B30 RID: 2864 RVA: 0x00035513 File Offset: 0x00033713
			public Vector4Field(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000325 RID: 805
			// (get) Token: 0x06000B31 RID: 2865 RVA: 0x0003551C File Offset: 0x0003371C
			// (set) Token: 0x06000B32 RID: 2866 RVA: 0x00035544 File Offset: 0x00033744
			public unsafe float incStep
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Vector4Field.NativeFieldInfoPtr_incStep);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Vector4Field.NativeFieldInfoPtr_incStep)) = value;
				}
			}

			// Token: 0x17000326 RID: 806
			// (get) Token: 0x06000B33 RID: 2867 RVA: 0x00035568 File Offset: 0x00033768
			// (set) Token: 0x06000B34 RID: 2868 RVA: 0x00035590 File Offset: 0x00033790
			public unsafe float incStepMult
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Vector4Field.NativeFieldInfoPtr_incStepMult);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Vector4Field.NativeFieldInfoPtr_incStepMult)) = value;
				}
			}

			// Token: 0x17000327 RID: 807
			// (get) Token: 0x06000B35 RID: 2869 RVA: 0x000355B4 File Offset: 0x000337B4
			// (set) Token: 0x06000B36 RID: 2870 RVA: 0x000355DC File Offset: 0x000337DC
			public unsafe int decimals
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Vector4Field.NativeFieldInfoPtr_decimals);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Vector4Field.NativeFieldInfoPtr_decimals)) = value;
				}
			}

			// Token: 0x04000806 RID: 2054
			private static readonly IntPtr NativeFieldInfoPtr_incStep;

			// Token: 0x04000807 RID: 2055
			private static readonly IntPtr NativeFieldInfoPtr_incStepMult;

			// Token: 0x04000808 RID: 2056
			private static readonly IntPtr NativeFieldInfoPtr_decimals;

			// Token: 0x04000809 RID: 2057
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000ED RID: 237
		public class MessageBox : DebugUI.Widget
		{
			// Token: 0x06000B37 RID: 2871 RVA: 0x00035600 File Offset: 0x00033800
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MessageBox()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.MessageBox>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.MessageBox.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B38 RID: 2872 RVA: 0x0003564C File Offset: 0x0003384C
			// Note: this type is marked as 'beforefieldinit'.
			static MessageBox()
			{
				Il2CppClassPointerStore<DebugUI.MessageBox>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "MessageBox");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.MessageBox>.NativeClassPtr);
				DebugUI.MessageBox.NativeFieldInfoPtr_style = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.MessageBox>.NativeClassPtr, "style");
				DebugUI.MessageBox.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.MessageBox>.NativeClassPtr, 100664426);
			}

			// Token: 0x06000B39 RID: 2873 RVA: 0x0003054B File Offset: 0x0002E74B
			public MessageBox(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000328 RID: 808
			// (get) Token: 0x06000B3A RID: 2874 RVA: 0x000356A0 File Offset: 0x000338A0
			// (set) Token: 0x06000B3B RID: 2875 RVA: 0x000356C8 File Offset: 0x000338C8
			public unsafe DebugUI.MessageBox.Style style
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.MessageBox.NativeFieldInfoPtr_style);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.MessageBox.NativeFieldInfoPtr_style)) = value;
				}
			}

			// Token: 0x0400080A RID: 2058
			private static readonly IntPtr NativeFieldInfoPtr_style;

			// Token: 0x0400080B RID: 2059
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x020000EE RID: 238
			public enum Style
			{
				// Token: 0x0400080D RID: 2061
				Info,
				// Token: 0x0400080E RID: 2062
				Warning,
				// Token: 0x0400080F RID: 2063
				Error
			}
		}

		// Token: 0x020000EF RID: 239
		public class Panel : Object
		{
			// Token: 0x1700032E RID: 814
			// (get) Token: 0x06000B3C RID: 2876 RVA: 0x000356EC File Offset: 0x000338EC
			// (set) Token: 0x06000B3D RID: 2877 RVA: 0x0003573C File Offset: 0x0003393C
			public unsafe DebugUI.Flags flags
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.NativeMethodInfoPtr_get_flags_Public_get_Flags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(4)]
				[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.NativeMethodInfoPtr_set_flags_Public_set_Void_Flags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700032F RID: 815
			// (get) Token: 0x06000B3E RID: 2878 RVA: 0x00035790 File Offset: 0x00033990
			// (set) Token: 0x06000B3F RID: 2879 RVA: 0x000357DC File Offset: 0x000339DC
			public unsafe virtual string displayName
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.NativeMethodInfoPtr_get_displayName_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.NativeMethodInfoPtr_set_displayName_Public_Virtual_Final_New_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000330 RID: 816
			// (get) Token: 0x06000B40 RID: 2880 RVA: 0x00035838 File Offset: 0x00033A38
			// (set) Token: 0x06000B41 RID: 2881 RVA: 0x00035888 File Offset: 0x00033A88
			public unsafe int groupIndex
			{
				[CallerCount(16)]
				[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.NativeMethodInfoPtr_get_groupIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.NativeMethodInfoPtr_set_groupIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000331 RID: 817
			// (get) Token: 0x06000B42 RID: 2882 RVA: 0x000358DC File Offset: 0x00033ADC
			public unsafe virtual string queryPath
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.NativeMethodInfoPtr_get_queryPath_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x17000332 RID: 818
			// (get) Token: 0x06000B43 RID: 2883 RVA: 0x00035928 File Offset: 0x00033B28
			public unsafe bool isEditorOnly
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 930685, RefRangeEnd = 930686, XrefRangeStart = 930685, XrefRangeEnd = 930685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.NativeMethodInfoPtr_get_isEditorOnly_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000333 RID: 819
			// (get) Token: 0x06000B44 RID: 2884 RVA: 0x00035978 File Offset: 0x00033B78
			public unsafe bool isRuntimeOnly
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.NativeMethodInfoPtr_get_isRuntimeOnly_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000334 RID: 820
			// (get) Token: 0x06000B45 RID: 2885 RVA: 0x000359C8 File Offset: 0x00033BC8
			public unsafe bool isInactiveInEditor
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.NativeMethodInfoPtr_get_isInactiveInEditor_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000335 RID: 821
			// (get) Token: 0x06000B46 RID: 2886 RVA: 0x00035A18 File Offset: 0x00033C18
			public unsafe bool editorForceUpdate
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.NativeMethodInfoPtr_get_editorForceUpdate_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000336 RID: 822
			// (get) Token: 0x06000B47 RID: 2887 RVA: 0x00035A68 File Offset: 0x00033C68
			// (set) Token: 0x06000B48 RID: 2888 RVA: 0x00035AC0 File Offset: 0x00033CC0
			public unsafe virtual ObservableList<DebugUI.Widget> children
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.NativeMethodInfoPtr_get_children_Public_Virtual_Final_New_get_ObservableList_1_Widget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObservableList<DebugUI.Widget>>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.NativeMethodInfoPtr_set_children_Private_set_Void_ObservableList_1_Widget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000B49 RID: 2889 RVA: 0x00035B1C File Offset: 0x00033D1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930686, XrefRangeEnd = 930691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void add_onSetDirty(Action<DebugUI.Panel> value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.NativeMethodInfoPtr_add_onSetDirty_Public_add_Void_Action_1_Panel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000B4A RID: 2890 RVA: 0x00035B78 File Offset: 0x00033D78
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 930696, RefRangeEnd = 930697, XrefRangeStart = 930691, XrefRangeEnd = 930696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void remove_onSetDirty(Action<DebugUI.Panel> value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.NativeMethodInfoPtr_remove_onSetDirty_Public_rem_Void_Action_1_Panel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000B4B RID: 2891 RVA: 0x00035BD4 File Offset: 0x00033DD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930697, XrefRangeEnd = 930735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Panel()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B4C RID: 2892 RVA: 0x00035C20 File Offset: 0x00033E20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930735, XrefRangeEnd = 930737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void OnItemAdded(ObservableList<DebugUI.Widget> sender, ListChangedEventArgs<DebugUI.Widget> e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.Panel.NativeMethodInfoPtr_OnItemAdded_Protected_Virtual_New_Void_ObservableList_1_Widget_ListChangedEventArgs_1_Widget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B4D RID: 2893 RVA: 0x00035C9C File Offset: 0x00033E9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930737, XrefRangeEnd = 930739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void OnItemRemoved(ObservableList<DebugUI.Widget> sender, ListChangedEventArgs<DebugUI.Widget> e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.Panel.NativeMethodInfoPtr_OnItemRemoved_Protected_Virtual_New_Void_ObservableList_1_Widget_ListChangedEventArgs_1_Widget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B4E RID: 2894 RVA: 0x00035D18 File Offset: 0x00033F18
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 930756, RefRangeEnd = 930762, XrefRangeStart = 930739, XrefRangeEnd = 930756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetDirty()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.NativeMethodInfoPtr_SetDirty_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B4F RID: 2895 RVA: 0x00035D5C File Offset: 0x00033F5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930762, XrefRangeEnd = 930779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUI.Panel.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000B50 RID: 2896 RVA: 0x00035DB8 File Offset: 0x00033FB8
			[CallerCount(0)]
			public unsafe virtual int System_IComparable_UnityEngine_Rendering_DebugUI_Panel__CompareTo(DebugUI.Panel other)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.NativeMethodInfoPtr_System_IComparable_UnityEngine_Rendering_DebugUI_Panel__CompareTo_Private_Virtual_Final_New_Int32_Panel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000B51 RID: 2897 RVA: 0x00035E20 File Offset: 0x00034020
			// Note: this type is marked as 'beforefieldinit'.
			static Panel()
			{
				Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI>.NativeClassPtr, "Panel");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr);
				DebugUI.Panel.NativeFieldInfoPtr_field_Private_Flags_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, "<flags>k__BackingField");
				DebugUI.Panel.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, "<displayName>k__BackingField");
				DebugUI.Panel.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, "<groupIndex>k__BackingField");
				DebugUI.Panel.NativeFieldInfoPtr_field_Private_ObservableList_1_Widget_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, "<children>k__BackingField");
				DebugUI.Panel.NativeFieldInfoPtr_onSetDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, "onSetDirty");
				DebugUI.Panel.NativeMethodInfoPtr_get_flags_Public_get_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664427);
				DebugUI.Panel.NativeMethodInfoPtr_set_flags_Public_set_Void_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664428);
				DebugUI.Panel.NativeMethodInfoPtr_get_displayName_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664429);
				DebugUI.Panel.NativeMethodInfoPtr_set_displayName_Public_Virtual_Final_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664430);
				DebugUI.Panel.NativeMethodInfoPtr_get_groupIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664431);
				DebugUI.Panel.NativeMethodInfoPtr_set_groupIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664432);
				DebugUI.Panel.NativeMethodInfoPtr_get_queryPath_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664433);
				DebugUI.Panel.NativeMethodInfoPtr_get_isEditorOnly_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664434);
				DebugUI.Panel.NativeMethodInfoPtr_get_isRuntimeOnly_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664435);
				DebugUI.Panel.NativeMethodInfoPtr_get_isInactiveInEditor_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664436);
				DebugUI.Panel.NativeMethodInfoPtr_get_editorForceUpdate_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664437);
				DebugUI.Panel.NativeMethodInfoPtr_get_children_Public_Virtual_Final_New_get_ObservableList_1_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664438);
				DebugUI.Panel.NativeMethodInfoPtr_set_children_Private_set_Void_ObservableList_1_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664439);
				DebugUI.Panel.NativeMethodInfoPtr_add_onSetDirty_Public_add_Void_Action_1_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664440);
				DebugUI.Panel.NativeMethodInfoPtr_remove_onSetDirty_Public_rem_Void_Action_1_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664441);
				DebugUI.Panel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664442);
				DebugUI.Panel.NativeMethodInfoPtr_OnItemAdded_Protected_Virtual_New_Void_ObservableList_1_Widget_ListChangedEventArgs_1_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664443);
				DebugUI.Panel.NativeMethodInfoPtr_OnItemRemoved_Protected_Virtual_New_Void_ObservableList_1_Widget_ListChangedEventArgs_1_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664444);
				DebugUI.Panel.NativeMethodInfoPtr_SetDirty_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664445);
				DebugUI.Panel.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664446);
				DebugUI.Panel.NativeMethodInfoPtr_System_IComparable_UnityEngine_Rendering_DebugUI_Panel__CompareTo_Private_Virtual_Final_New_Int32_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, 100664447);
			}

			// Token: 0x06000B52 RID: 2898 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public Panel(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000329 RID: 809
			// (get) Token: 0x06000B53 RID: 2899 RVA: 0x00036054 File Offset: 0x00034254
			// (set) Token: 0x06000B54 RID: 2900 RVA: 0x0003607C File Offset: 0x0003427C
			public unsafe DebugUI.Flags field_Private_Flags_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Panel.NativeFieldInfoPtr_field_Private_Flags_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Panel.NativeFieldInfoPtr_field_Private_Flags_0)) = value;
				}
			}

			// Token: 0x1700032A RID: 810
			// (get) Token: 0x06000B55 RID: 2901 RVA: 0x000360A0 File Offset: 0x000342A0
			// (set) Token: 0x06000B56 RID: 2902 RVA: 0x000360C9 File Offset: 0x000342C9
			public unsafe string field_Private_String_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Panel.NativeFieldInfoPtr_field_Private_String_0);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Panel.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700032B RID: 811
			// (get) Token: 0x06000B57 RID: 2903 RVA: 0x000360F0 File Offset: 0x000342F0
			// (set) Token: 0x06000B58 RID: 2904 RVA: 0x00036118 File Offset: 0x00034318
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Panel.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Panel.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700032C RID: 812
			// (get) Token: 0x06000B59 RID: 2905 RVA: 0x0003613C File Offset: 0x0003433C
			// (set) Token: 0x06000B5A RID: 2906 RVA: 0x00036170 File Offset: 0x00034370
			public unsafe ObservableList<DebugUI.Widget> field_Private_ObservableList_1_Widget_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Panel.NativeFieldInfoPtr_field_Private_ObservableList_1_Widget_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableList<DebugUI.Widget>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Panel.NativeFieldInfoPtr_field_Private_ObservableList_1_Widget_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700032D RID: 813
			// (get) Token: 0x06000B5B RID: 2907 RVA: 0x00036198 File Offset: 0x00034398
			// (set) Token: 0x06000B5C RID: 2908 RVA: 0x000361CC File Offset: 0x000343CC
			public unsafe Action<DebugUI.Panel> onSetDirty
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Panel.NativeFieldInfoPtr_onSetDirty);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DebugUI.Panel>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUI.Panel.NativeFieldInfoPtr_onSetDirty), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000810 RID: 2064
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Flags_0;

			// Token: 0x04000811 RID: 2065
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

			// Token: 0x04000812 RID: 2066
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000813 RID: 2067
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_ObservableList_1_Widget_0;

			// Token: 0x04000814 RID: 2068
			private static readonly IntPtr NativeFieldInfoPtr_onSetDirty;

			// Token: 0x04000815 RID: 2069
			private static readonly IntPtr NativeMethodInfoPtr_get_flags_Public_get_Flags_0;

			// Token: 0x04000816 RID: 2070
			private static readonly IntPtr NativeMethodInfoPtr_set_flags_Public_set_Void_Flags_0;

			// Token: 0x04000817 RID: 2071
			private static readonly IntPtr NativeMethodInfoPtr_get_displayName_Public_Virtual_Final_New_get_String_0;

			// Token: 0x04000818 RID: 2072
			private static readonly IntPtr NativeMethodInfoPtr_set_displayName_Public_Virtual_Final_New_set_Void_String_0;

			// Token: 0x04000819 RID: 2073
			private static readonly IntPtr NativeMethodInfoPtr_get_groupIndex_Public_get_Int32_0;

			// Token: 0x0400081A RID: 2074
			private static readonly IntPtr NativeMethodInfoPtr_set_groupIndex_Public_set_Void_Int32_0;

			// Token: 0x0400081B RID: 2075
			private static readonly IntPtr NativeMethodInfoPtr_get_queryPath_Public_Virtual_Final_New_get_String_0;

			// Token: 0x0400081C RID: 2076
			private static readonly IntPtr NativeMethodInfoPtr_get_isEditorOnly_Public_get_Boolean_0;

			// Token: 0x0400081D RID: 2077
			private static readonly IntPtr NativeMethodInfoPtr_get_isRuntimeOnly_Public_get_Boolean_0;

			// Token: 0x0400081E RID: 2078
			private static readonly IntPtr NativeMethodInfoPtr_get_isInactiveInEditor_Public_get_Boolean_0;

			// Token: 0x0400081F RID: 2079
			private static readonly IntPtr NativeMethodInfoPtr_get_editorForceUpdate_Public_get_Boolean_0;

			// Token: 0x04000820 RID: 2080
			private static readonly IntPtr NativeMethodInfoPtr_get_children_Public_Virtual_Final_New_get_ObservableList_1_Widget_0;

			// Token: 0x04000821 RID: 2081
			private static readonly IntPtr NativeMethodInfoPtr_set_children_Private_set_Void_ObservableList_1_Widget_0;

			// Token: 0x04000822 RID: 2082
			private static readonly IntPtr NativeMethodInfoPtr_add_onSetDirty_Public_add_Void_Action_1_Panel_0;

			// Token: 0x04000823 RID: 2083
			private static readonly IntPtr NativeMethodInfoPtr_remove_onSetDirty_Public_rem_Void_Action_1_Panel_0;

			// Token: 0x04000824 RID: 2084
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000825 RID: 2085
			private static readonly IntPtr NativeMethodInfoPtr_OnItemAdded_Protected_Virtual_New_Void_ObservableList_1_Widget_ListChangedEventArgs_1_Widget_0;

			// Token: 0x04000826 RID: 2086
			private static readonly IntPtr NativeMethodInfoPtr_OnItemRemoved_Protected_Virtual_New_Void_ObservableList_1_Widget_ListChangedEventArgs_1_Widget_0;

			// Token: 0x04000827 RID: 2087
			private static readonly IntPtr NativeMethodInfoPtr_SetDirty_Public_Void_0;

			// Token: 0x04000828 RID: 2088
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

			// Token: 0x04000829 RID: 2089
			private static readonly IntPtr NativeMethodInfoPtr_System_IComparable_UnityEngine_Rendering_DebugUI_Panel__CompareTo_Private_Virtual_Final_New_Int32_Panel_0;

			// Token: 0x020000F0 RID: 240
			[ObfuscatedName("UnityEngine.Rendering.DebugUI/Panel/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique : Object
			{
				// Token: 0x06000B5D RID: 2909 RVA: 0x000361F4 File Offset: 0x000343F4
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUI.Panel.ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000B5E RID: 2910 RVA: 0x00036240 File Offset: 0x00034440
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void __ctor_b__29_0(DebugUI.Panel <p0>)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(<p0>);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUI.Panel.ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique.NativeMethodInfoPtr___ctor_b__29_0_Internal_Void_Panel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000B5F RID: 2911 RVA: 0x0003629C File Offset: 0x0003449C
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique()
				{
					Il2CppClassPointerStore<DebugUI.Panel.ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUI.Panel>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUI.Panel.ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique>.NativeClassPtr);
					DebugUI.Panel.ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Panel.ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique>.NativeClassPtr, "<>9");
					DebugUI.Panel.ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique.NativeFieldInfoPtr___9__29_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUI.Panel.ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique>.NativeClassPtr, "<>9__29_0");
					DebugUI.Panel.ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel.ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique>.NativeClassPtr, 100664449);
					DebugUI.Panel.ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique.NativeMethodInfoPtr___ctor_b__29_0_Internal_Void_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUI.Panel.ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique>.NativeClassPtr, 100664450);
				}

				// Token: 0x06000B60 RID: 2912 RVA: 0x00003BB0 File Offset: 0x00001DB0
				public ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000337 RID: 823
				// (get) Token: 0x06000B61 RID: 2913 RVA: 0x00036318 File Offset: 0x00034518
				// (set) Token: 0x06000B62 RID: 2914 RVA: 0x00036343 File Offset: 0x00034543
				public unsafe static DebugUI.Panel.ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugUI.Panel.ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUI.Panel.ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugUI.Panel.ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000338 RID: 824
				// (get) Token: 0x06000B63 RID: 2915 RVA: 0x00036358 File Offset: 0x00034558
				// (set) Token: 0x06000B64 RID: 2916 RVA: 0x00036383 File Offset: 0x00034583
				public unsafe static Action<DebugUI.Panel> __9__29_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugUI.Panel.ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique.NativeFieldInfoPtr___9__29_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DebugUI.Panel>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugUI.Panel.ObjectCompilerGeneratedNPrivateSealedObAc1PaUnique.NativeFieldInfoPtr___9__29_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400082A RID: 2090
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x0400082B RID: 2091
				private static readonly IntPtr NativeFieldInfoPtr___9__29_0;

				// Token: 0x0400082C RID: 2092
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x0400082D RID: 2093
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__29_0_Internal_Void_Panel_0;
			}
		}
	}
}
