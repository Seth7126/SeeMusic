using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x0200007A RID: 122
	public class ToggleGroup : UIBehaviour
	{
		// Token: 0x17000302 RID: 770
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x0002E2E8 File Offset: 0x0002C4E8
		// (set) Token: 0x060008E9 RID: 2281 RVA: 0x0002E338 File Offset: 0x0002C538
		public unsafe bool allowSwitchOff
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToggleGroup.NativeMethodInfoPtr_get_allowSwitchOff_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToggleGroup.NativeMethodInfoPtr_set_allowSwitchOff_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0002E38C File Offset: 0x0002C58C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003241, XrefRangeEnd = 1003250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ToggleGroup()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToggleGroup.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x0002E3D8 File Offset: 0x0002C5D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003250, XrefRangeEnd = 1003252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ToggleGroup.NativeMethodInfoPtr_Start_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0002E428 File Offset: 0x0002C628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ToggleGroup.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x0002E478 File Offset: 0x0002C678
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003252, XrefRangeEnd = 1003259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateToggleIsInGroup(Toggle toggle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toggle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToggleGroup.NativeMethodInfoPtr_ValidateToggleIsInGroup_Private_Void_Toggle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x0002E4D4 File Offset: 0x0002C6D4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1003281, RefRangeEnd = 1003284, XrefRangeStart = 1003259, XrefRangeEnd = 1003281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyToggleOn(Toggle toggle, bool sendCallback = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toggle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sendCallback;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToggleGroup.NativeMethodInfoPtr_NotifyToggleOn_Public_Void_Toggle_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x0002E540 File Offset: 0x0002C740
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003284, XrefRangeEnd = 1003290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterToggle(Toggle toggle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toggle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToggleGroup.NativeMethodInfoPtr_UnregisterToggle_Public_Void_Toggle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x0002E59C File Offset: 0x0002C79C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003290, XrefRangeEnd = 1003296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterToggle(Toggle toggle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toggle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToggleGroup.NativeMethodInfoPtr_RegisterToggle_Public_Void_Toggle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x0002E5F8 File Offset: 0x0002C7F8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1003341, RefRangeEnd = 1003344, XrefRangeStart = 1003296, XrefRangeEnd = 1003341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureValidState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToggleGroup.NativeMethodInfoPtr_EnsureValidState_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x0002E63C File Offset: 0x0002C83C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1003367, RefRangeEnd = 1003369, XrefRangeStart = 1003344, XrefRangeEnd = 1003367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AnyTogglesOn()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToggleGroup.NativeMethodInfoPtr_AnyTogglesOn_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x0002E68C File Offset: 0x0002C88C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1003388, RefRangeEnd = 1003391, XrefRangeStart = 1003369, XrefRangeEnd = 1003388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<Toggle> ActiveToggles()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToggleGroup.NativeMethodInfoPtr_ActiveToggles_Public_IEnumerable_1_Toggle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Toggle>>(intPtr3) : null;
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x0002E6E4 File Offset: 0x0002C8E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003391, XrefRangeEnd = 1003398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Toggle GetFirstActiveToggle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToggleGroup.NativeMethodInfoPtr_GetFirstActiveToggle_Public_Toggle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Toggle>(intPtr3) : null;
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x0002E73C File Offset: 0x0002C93C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003398, XrefRangeEnd = 1003408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAllTogglesOff(bool sendCallback = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sendCallback;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToggleGroup.NativeMethodInfoPtr_SetAllTogglesOff_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x0002E790 File Offset: 0x0002C990
		// Note: this type is marked as 'beforefieldinit'.
		static ToggleGroup()
		{
			Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "ToggleGroup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr);
			ToggleGroup.NativeFieldInfoPtr_m_AllowSwitchOff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr, "m_AllowSwitchOff");
			ToggleGroup.NativeFieldInfoPtr_m_Toggles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr, "m_Toggles");
			ToggleGroup.NativeMethodInfoPtr_get_allowSwitchOff_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr, 100664546);
			ToggleGroup.NativeMethodInfoPtr_set_allowSwitchOff_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr, 100664547);
			ToggleGroup.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr, 100664548);
			ToggleGroup.NativeMethodInfoPtr_Start_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr, 100664549);
			ToggleGroup.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr, 100664550);
			ToggleGroup.NativeMethodInfoPtr_ValidateToggleIsInGroup_Private_Void_Toggle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr, 100664551);
			ToggleGroup.NativeMethodInfoPtr_NotifyToggleOn_Public_Void_Toggle_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr, 100664552);
			ToggleGroup.NativeMethodInfoPtr_UnregisterToggle_Public_Void_Toggle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr, 100664553);
			ToggleGroup.NativeMethodInfoPtr_RegisterToggle_Public_Void_Toggle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr, 100664554);
			ToggleGroup.NativeMethodInfoPtr_EnsureValidState_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr, 100664555);
			ToggleGroup.NativeMethodInfoPtr_AnyTogglesOn_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr, 100664556);
			ToggleGroup.NativeMethodInfoPtr_ActiveToggles_Public_IEnumerable_1_Toggle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr, 100664557);
			ToggleGroup.NativeMethodInfoPtr_GetFirstActiveToggle_Public_Toggle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr, 100664558);
			ToggleGroup.NativeMethodInfoPtr_SetAllTogglesOff_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr, 100664559);
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x0000BF88 File Offset: 0x0000A188
		public ToggleGroup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060008F8 RID: 2296 RVA: 0x0002E900 File Offset: 0x0002CB00
		// (set) Token: 0x060008F9 RID: 2297 RVA: 0x0002E928 File Offset: 0x0002CB28
		public unsafe bool m_AllowSwitchOff
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ToggleGroup.NativeFieldInfoPtr_m_AllowSwitchOff);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ToggleGroup.NativeFieldInfoPtr_m_AllowSwitchOff)) = value;
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x060008FA RID: 2298 RVA: 0x0002E94C File Offset: 0x0002CB4C
		// (set) Token: 0x060008FB RID: 2299 RVA: 0x0002E980 File Offset: 0x0002CB80
		public unsafe List<Toggle> m_Toggles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ToggleGroup.NativeFieldInfoPtr_m_Toggles);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Toggle>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ToggleGroup.NativeFieldInfoPtr_m_Toggles), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400072C RID: 1836
		private static readonly IntPtr NativeFieldInfoPtr_m_AllowSwitchOff;

		// Token: 0x0400072D RID: 1837
		private static readonly IntPtr NativeFieldInfoPtr_m_Toggles;

		// Token: 0x0400072E RID: 1838
		private static readonly IntPtr NativeMethodInfoPtr_get_allowSwitchOff_Public_get_Boolean_0;

		// Token: 0x0400072F RID: 1839
		private static readonly IntPtr NativeMethodInfoPtr_set_allowSwitchOff_Public_set_Void_Boolean_0;

		// Token: 0x04000730 RID: 1840
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04000731 RID: 1841
		private static readonly IntPtr NativeMethodInfoPtr_Start_Protected_Virtual_Void_0;

		// Token: 0x04000732 RID: 1842
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0;

		// Token: 0x04000733 RID: 1843
		private static readonly IntPtr NativeMethodInfoPtr_ValidateToggleIsInGroup_Private_Void_Toggle_0;

		// Token: 0x04000734 RID: 1844
		private static readonly IntPtr NativeMethodInfoPtr_NotifyToggleOn_Public_Void_Toggle_Boolean_0;

		// Token: 0x04000735 RID: 1845
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterToggle_Public_Void_Toggle_0;

		// Token: 0x04000736 RID: 1846
		private static readonly IntPtr NativeMethodInfoPtr_RegisterToggle_Public_Void_Toggle_0;

		// Token: 0x04000737 RID: 1847
		private static readonly IntPtr NativeMethodInfoPtr_EnsureValidState_Public_Void_0;

		// Token: 0x04000738 RID: 1848
		private static readonly IntPtr NativeMethodInfoPtr_AnyTogglesOn_Public_Boolean_0;

		// Token: 0x04000739 RID: 1849
		private static readonly IntPtr NativeMethodInfoPtr_ActiveToggles_Public_IEnumerable_1_Toggle_0;

		// Token: 0x0400073A RID: 1850
		private static readonly IntPtr NativeMethodInfoPtr_GetFirstActiveToggle_Public_Toggle_0;

		// Token: 0x0400073B RID: 1851
		private static readonly IntPtr NativeMethodInfoPtr_SetAllTogglesOff_Public_Void_Boolean_0;

		// Token: 0x0200007B RID: 123
		[ObfuscatedName("UnityEngine.UI.ToggleGroup/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique : Object
		{
			// Token: 0x060008FC RID: 2300 RVA: 0x0002E9A8 File Offset: 0x0002CBA8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008FD RID: 2301 RVA: 0x0002E9F4 File Offset: 0x0002CBF4
			[CallerCount(0)]
			public unsafe bool _AnyTogglesOn_b__13_0(Toggle x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique.NativeMethodInfoPtr__AnyTogglesOn_b__13_0_Internal_Boolean_Toggle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060008FE RID: 2302 RVA: 0x0002EA5C File Offset: 0x0002CC5C
			[CallerCount(0)]
			public unsafe bool _ActiveToggles_b__14_0(Toggle x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique.NativeMethodInfoPtr__ActiveToggles_b__14_0_Internal_Boolean_Toggle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060008FF RID: 2303 RVA: 0x0002EAC4 File Offset: 0x0002CCC4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique()
			{
				Il2CppClassPointerStore<ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ToggleGroup>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique>.NativeClassPtr);
				ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique>.NativeClassPtr, "<>9");
				ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique.NativeFieldInfoPtr___9__13_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique>.NativeClassPtr, "<>9__13_0");
				ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique.NativeFieldInfoPtr___9__14_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique>.NativeClassPtr, "<>9__14_0");
				ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique>.NativeClassPtr, 100664561);
				ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique.NativeMethodInfoPtr__AnyTogglesOn_b__13_0_Internal_Boolean_Toggle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique>.NativeClassPtr, 100664562);
				ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique.NativeMethodInfoPtr__ActiveToggles_b__14_0_Internal_Boolean_Toggle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique>.NativeClassPtr, 100664563);
			}

			// Token: 0x06000900 RID: 2304 RVA: 0x000025B8 File Offset: 0x000007B8
			public ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000303 RID: 771
			// (get) Token: 0x06000901 RID: 2305 RVA: 0x0002EB68 File Offset: 0x0002CD68
			// (set) Token: 0x06000902 RID: 2306 RVA: 0x0002EB93 File Offset: 0x0002CD93
			public unsafe static ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000304 RID: 772
			// (get) Token: 0x06000903 RID: 2307 RVA: 0x0002EBA8 File Offset: 0x0002CDA8
			// (set) Token: 0x06000904 RID: 2308 RVA: 0x0002EBD3 File Offset: 0x0002CDD3
			public unsafe static Predicate<Toggle> __9__13_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique.NativeFieldInfoPtr___9__13_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<Toggle>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique.NativeFieldInfoPtr___9__13_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000305 RID: 773
			// (get) Token: 0x06000905 RID: 2309 RVA: 0x0002EBE8 File Offset: 0x0002CDE8
			// (set) Token: 0x06000906 RID: 2310 RVA: 0x0002EC13 File Offset: 0x0002CE13
			public unsafe static Func<Toggle, bool> __9__14_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique.NativeFieldInfoPtr___9__14_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Toggle, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ToggleGroup.ObjectCompilerGeneratedNPrivateSealedObPr1ToFu2BoToUnique.NativeFieldInfoPtr___9__14_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400073C RID: 1852
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400073D RID: 1853
			private static readonly IntPtr NativeFieldInfoPtr___9__13_0;

			// Token: 0x0400073E RID: 1854
			private static readonly IntPtr NativeFieldInfoPtr___9__14_0;

			// Token: 0x0400073F RID: 1855
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000740 RID: 1856
			private static readonly IntPtr NativeMethodInfoPtr__AnyTogglesOn_b__13_0_Internal_Boolean_Toggle_0;

			// Token: 0x04000741 RID: 1857
			private static readonly IntPtr NativeMethodInfoPtr__ActiveToggles_b__14_0_Internal_Boolean_Toggle_0;
		}
	}
}
