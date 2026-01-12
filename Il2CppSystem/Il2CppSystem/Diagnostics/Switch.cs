using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.Specialized;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000107 RID: 263
	public class Switch : Object
	{
		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x0004806C File Offset: 0x0004626C
		public unsafe Object IntializedLock
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 578225, RefRangeEnd = 578228, XrefRangeStart = 578220, XrefRangeEnd = 578225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Switch.NativeMethodInfoPtr_get_IntializedLock_Private_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x000480C4 File Offset: 0x000462C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 578231, RefRangeEnd = 578232, XrefRangeStart = 578228, XrefRangeEnd = 578231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Switch(string displayName, string description)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Switch>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(displayName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(description);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Switch.NativeMethodInfoPtr__ctor_Protected_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x00048140 File Offset: 0x00046340
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 578260, RefRangeEnd = 578266, XrefRangeStart = 578232, XrefRangeEnd = 578260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Switch(string displayName, string description, string defaultSwitchValue)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Switch>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(displayName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(description);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultSwitchValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Switch.NativeMethodInfoPtr__ctor_Protected_Void_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x000481D4 File Offset: 0x000463D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 578329, RefRangeEnd = 578331, XrefRangeStart = 578266, XrefRangeEnd = 578329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void _pruneCachedSwitches()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Switch.NativeMethodInfoPtr__pruneCachedSwitches_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x00048208 File Offset: 0x00046408
		public unsafe StringDictionary Attributes
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 578331, XrefRangeEnd = 578337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Switch.NativeMethodInfoPtr_get_Attributes_Public_get_StringDictionary_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringDictionary>(intPtr3) : null;
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000DFA RID: 3578 RVA: 0x00048260 File Offset: 0x00046460
		public unsafe string DisplayName
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Switch.NativeMethodInfoPtr_get_DisplayName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000DFB RID: 3579 RVA: 0x000482AC File Offset: 0x000464AC
		public unsafe string Description
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 578337, XrefRangeEnd = 578339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Switch.NativeMethodInfoPtr_get_Description_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000DFC RID: 3580 RVA: 0x000482F8 File Offset: 0x000464F8
		// (set) Token: 0x06000DFD RID: 3581 RVA: 0x00048348 File Offset: 0x00046548
		public unsafe int SwitchSetting
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 578187, RefRangeEnd = 578193, XrefRangeStart = 578187, XrefRangeEnd = 578193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Switch.NativeMethodInfoPtr_get_SwitchSetting_Protected_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 578345, RefRangeEnd = 578354, XrefRangeStart = 578339, XrefRangeEnd = 578345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Switch.NativeMethodInfoPtr_set_SwitchSetting_Protected_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000DFE RID: 3582 RVA: 0x0004839C File Offset: 0x0004659C
		// (set) Token: 0x06000DFF RID: 3583 RVA: 0x000483E8 File Offset: 0x000465E8
		public unsafe string Value
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 578356, RefRangeEnd = 578357, XrefRangeStart = 578354, XrefRangeEnd = 578356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Switch.NativeMethodInfoPtr_get_Value_Protected_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 578357, XrefRangeEnd = 578360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Switch.NativeMethodInfoPtr_set_Value_Protected_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x00048444 File Offset: 0x00046644
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 578360, XrefRangeEnd = 578361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Switch.NativeMethodInfoPtr_Initialize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x00048488 File Offset: 0x00046688
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 578371, RefRangeEnd = 578384, XrefRangeStart = 578361, XrefRangeEnd = 578371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InitializeWithStatus()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Switch.NativeMethodInfoPtr_InitializeWithStatus_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x000484D8 File Offset: 0x000466D8
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InitializeConfigSettings()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Switch.NativeMethodInfoPtr_InitializeConfigSettings_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x00048528 File Offset: 0x00046728
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppStringArray GetSupportedAttributes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Switch.NativeMethodInfoPtr_GetSupportedAttributes_FamOrAssem_Virtual_New_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x0004858C File Offset: 0x0004678C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnSwitchSettingChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Switch.NativeMethodInfoPtr_OnSwitchSettingChanged_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x000485DC File Offset: 0x000467DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 578384, XrefRangeEnd = 578392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnValueChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Switch.NativeMethodInfoPtr_OnValueChanged_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x0004862C File Offset: 0x0004682C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 578416, RefRangeEnd = 578417, XrefRangeStart = 578392, XrefRangeEnd = 578416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RefreshAll()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Switch.NativeMethodInfoPtr_RefreshAll_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x00048660 File Offset: 0x00046860
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 578425, RefRangeEnd = 578426, XrefRangeStart = 578417, XrefRangeEnd = 578425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Refresh()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Switch.NativeMethodInfoPtr_Refresh_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x000486A4 File Offset: 0x000468A4
		// Note: this type is marked as 'beforefieldinit'.
		static Switch()
		{
			Il2CppClassPointerStore<Switch>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "Switch");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Switch>.NativeClassPtr);
			Switch.NativeFieldInfoPtr_switchSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Switch>.NativeClassPtr, "switchSettings");
			Switch.NativeFieldInfoPtr_description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Switch>.NativeClassPtr, "description");
			Switch.NativeFieldInfoPtr_displayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Switch>.NativeClassPtr, "displayName");
			Switch.NativeFieldInfoPtr_switchSetting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Switch>.NativeClassPtr, "switchSetting");
			Switch.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Switch>.NativeClassPtr, "initialized");
			Switch.NativeFieldInfoPtr_initializing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Switch>.NativeClassPtr, "initializing");
			Switch.NativeFieldInfoPtr_switchValueString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Switch>.NativeClassPtr, "switchValueString");
			Switch.NativeFieldInfoPtr_attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Switch>.NativeClassPtr, "attributes");
			Switch.NativeFieldInfoPtr_defaultValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Switch>.NativeClassPtr, "defaultValue");
			Switch.NativeFieldInfoPtr_m_intializedLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Switch>.NativeClassPtr, "m_intializedLock");
			Switch.NativeFieldInfoPtr_switches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Switch>.NativeClassPtr, "switches");
			Switch.NativeFieldInfoPtr_s_LastCollectionCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Switch>.NativeClassPtr, "s_LastCollectionCount");
			Switch.NativeMethodInfoPtr_get_IntializedLock_Private_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Switch>.NativeClassPtr, 100664995);
			Switch.NativeMethodInfoPtr__ctor_Protected_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Switch>.NativeClassPtr, 100664996);
			Switch.NativeMethodInfoPtr__ctor_Protected_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Switch>.NativeClassPtr, 100664997);
			Switch.NativeMethodInfoPtr__pruneCachedSwitches_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Switch>.NativeClassPtr, 100664998);
			Switch.NativeMethodInfoPtr_get_Attributes_Public_get_StringDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Switch>.NativeClassPtr, 100664999);
			Switch.NativeMethodInfoPtr_get_DisplayName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Switch>.NativeClassPtr, 100665000);
			Switch.NativeMethodInfoPtr_get_Description_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Switch>.NativeClassPtr, 100665001);
			Switch.NativeMethodInfoPtr_get_SwitchSetting_Protected_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Switch>.NativeClassPtr, 100665002);
			Switch.NativeMethodInfoPtr_set_SwitchSetting_Protected_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Switch>.NativeClassPtr, 100665003);
			Switch.NativeMethodInfoPtr_get_Value_Protected_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Switch>.NativeClassPtr, 100665004);
			Switch.NativeMethodInfoPtr_set_Value_Protected_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Switch>.NativeClassPtr, 100665005);
			Switch.NativeMethodInfoPtr_Initialize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Switch>.NativeClassPtr, 100665006);
			Switch.NativeMethodInfoPtr_InitializeWithStatus_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Switch>.NativeClassPtr, 100665007);
			Switch.NativeMethodInfoPtr_InitializeConfigSettings_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Switch>.NativeClassPtr, 100665008);
			Switch.NativeMethodInfoPtr_GetSupportedAttributes_FamOrAssem_Virtual_New_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Switch>.NativeClassPtr, 100665009);
			Switch.NativeMethodInfoPtr_OnSwitchSettingChanged_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Switch>.NativeClassPtr, 100665010);
			Switch.NativeMethodInfoPtr_OnValueChanged_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Switch>.NativeClassPtr, 100665011);
			Switch.NativeMethodInfoPtr_RefreshAll_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Switch>.NativeClassPtr, 100665012);
			Switch.NativeMethodInfoPtr_Refresh_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Switch>.NativeClassPtr, 100665013);
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x0000257C File Offset: 0x0000077C
		public Switch(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000E0A RID: 3594 RVA: 0x00048940 File Offset: 0x00046B40
		// (set) Token: 0x06000E0B RID: 3595 RVA: 0x00048974 File Offset: 0x00046B74
		public unsafe Object switchSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_switchSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_switchSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000E0C RID: 3596 RVA: 0x0004899C File Offset: 0x00046B9C
		// (set) Token: 0x06000E0D RID: 3597 RVA: 0x000489C5 File Offset: 0x00046BC5
		public unsafe string description
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_description);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_description), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x000489EC File Offset: 0x00046BEC
		// (set) Token: 0x06000E0F RID: 3599 RVA: 0x00048A15 File Offset: 0x00046C15
		public unsafe string displayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_displayName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_displayName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000E10 RID: 3600 RVA: 0x00048A3C File Offset: 0x00046C3C
		// (set) Token: 0x06000E11 RID: 3601 RVA: 0x00048A64 File Offset: 0x00046C64
		public unsafe int switchSetting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_switchSetting);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_switchSetting)) = value;
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000E12 RID: 3602 RVA: 0x00048A88 File Offset: 0x00046C88
		// (set) Token: 0x06000E13 RID: 3603 RVA: 0x00048AB0 File Offset: 0x00046CB0
		public unsafe bool initialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_initialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_initialized)) = value;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000E14 RID: 3604 RVA: 0x00048AD4 File Offset: 0x00046CD4
		// (set) Token: 0x06000E15 RID: 3605 RVA: 0x00048AFC File Offset: 0x00046CFC
		public unsafe bool initializing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_initializing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_initializing)) = value;
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000E16 RID: 3606 RVA: 0x00048B20 File Offset: 0x00046D20
		// (set) Token: 0x06000E17 RID: 3607 RVA: 0x00048B49 File Offset: 0x00046D49
		public unsafe string switchValueString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_switchValueString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_switchValueString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000E18 RID: 3608 RVA: 0x00048B70 File Offset: 0x00046D70
		// (set) Token: 0x06000E19 RID: 3609 RVA: 0x00048BA4 File Offset: 0x00046DA4
		public unsafe StringDictionary attributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_attributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringDictionary>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_attributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000E1A RID: 3610 RVA: 0x00048BCC File Offset: 0x00046DCC
		// (set) Token: 0x06000E1B RID: 3611 RVA: 0x00048BF5 File Offset: 0x00046DF5
		public unsafe string defaultValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_defaultValue);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_defaultValue), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000E1C RID: 3612 RVA: 0x00048C1C File Offset: 0x00046E1C
		// (set) Token: 0x06000E1D RID: 3613 RVA: 0x00048C50 File Offset: 0x00046E50
		public unsafe Object m_intializedLock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_m_intializedLock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Switch.NativeFieldInfoPtr_m_intializedLock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000E1E RID: 3614 RVA: 0x00048C78 File Offset: 0x00046E78
		// (set) Token: 0x06000E1F RID: 3615 RVA: 0x00048CA3 File Offset: 0x00046EA3
		public unsafe static List<WeakReference> switches
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Switch.NativeFieldInfoPtr_switches, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<WeakReference>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Switch.NativeFieldInfoPtr_switches, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000E20 RID: 3616 RVA: 0x00048CB8 File Offset: 0x00046EB8
		// (set) Token: 0x06000E21 RID: 3617 RVA: 0x00048CD6 File Offset: 0x00046ED6
		public unsafe static int s_LastCollectionCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Switch.NativeFieldInfoPtr_s_LastCollectionCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Switch.NativeFieldInfoPtr_s_LastCollectionCount, (void*)(&value));
			}
		}

		// Token: 0x04000AE4 RID: 2788
		private static readonly IntPtr NativeFieldInfoPtr_switchSettings;

		// Token: 0x04000AE5 RID: 2789
		private static readonly IntPtr NativeFieldInfoPtr_description;

		// Token: 0x04000AE6 RID: 2790
		private static readonly IntPtr NativeFieldInfoPtr_displayName;

		// Token: 0x04000AE7 RID: 2791
		private static readonly IntPtr NativeFieldInfoPtr_switchSetting;

		// Token: 0x04000AE8 RID: 2792
		private static readonly IntPtr NativeFieldInfoPtr_initialized;

		// Token: 0x04000AE9 RID: 2793
		private static readonly IntPtr NativeFieldInfoPtr_initializing;

		// Token: 0x04000AEA RID: 2794
		private static readonly IntPtr NativeFieldInfoPtr_switchValueString;

		// Token: 0x04000AEB RID: 2795
		private static readonly IntPtr NativeFieldInfoPtr_attributes;

		// Token: 0x04000AEC RID: 2796
		private static readonly IntPtr NativeFieldInfoPtr_defaultValue;

		// Token: 0x04000AED RID: 2797
		private static readonly IntPtr NativeFieldInfoPtr_m_intializedLock;

		// Token: 0x04000AEE RID: 2798
		private static readonly IntPtr NativeFieldInfoPtr_switches;

		// Token: 0x04000AEF RID: 2799
		private static readonly IntPtr NativeFieldInfoPtr_s_LastCollectionCount;

		// Token: 0x04000AF0 RID: 2800
		private static readonly IntPtr NativeMethodInfoPtr_get_IntializedLock_Private_get_Object_0;

		// Token: 0x04000AF1 RID: 2801
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_String_String_0;

		// Token: 0x04000AF2 RID: 2802
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_String_String_String_0;

		// Token: 0x04000AF3 RID: 2803
		private static readonly IntPtr NativeMethodInfoPtr__pruneCachedSwitches_Private_Static_Void_0;

		// Token: 0x04000AF4 RID: 2804
		private static readonly IntPtr NativeMethodInfoPtr_get_Attributes_Public_get_StringDictionary_0;

		// Token: 0x04000AF5 RID: 2805
		private static readonly IntPtr NativeMethodInfoPtr_get_DisplayName_Public_get_String_0;

		// Token: 0x04000AF6 RID: 2806
		private static readonly IntPtr NativeMethodInfoPtr_get_Description_Public_get_String_0;

		// Token: 0x04000AF7 RID: 2807
		private static readonly IntPtr NativeMethodInfoPtr_get_SwitchSetting_Protected_get_Int32_0;

		// Token: 0x04000AF8 RID: 2808
		private static readonly IntPtr NativeMethodInfoPtr_set_SwitchSetting_Protected_set_Void_Int32_0;

		// Token: 0x04000AF9 RID: 2809
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Protected_get_String_0;

		// Token: 0x04000AFA RID: 2810
		private static readonly IntPtr NativeMethodInfoPtr_set_Value_Protected_set_Void_String_0;

		// Token: 0x04000AFB RID: 2811
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Void_0;

		// Token: 0x04000AFC RID: 2812
		private static readonly IntPtr NativeMethodInfoPtr_InitializeWithStatus_Private_Boolean_0;

		// Token: 0x04000AFD RID: 2813
		private static readonly IntPtr NativeMethodInfoPtr_InitializeConfigSettings_Private_Boolean_0;

		// Token: 0x04000AFE RID: 2814
		private static readonly IntPtr NativeMethodInfoPtr_GetSupportedAttributes_FamOrAssem_Virtual_New_Il2CppStringArray_0;

		// Token: 0x04000AFF RID: 2815
		private static readonly IntPtr NativeMethodInfoPtr_OnSwitchSettingChanged_Protected_Virtual_New_Void_0;

		// Token: 0x04000B00 RID: 2816
		private static readonly IntPtr NativeMethodInfoPtr_OnValueChanged_Protected_Virtual_New_Void_0;

		// Token: 0x04000B01 RID: 2817
		private static readonly IntPtr NativeMethodInfoPtr_RefreshAll_Internal_Static_Void_0;

		// Token: 0x04000B02 RID: 2818
		private static readonly IntPtr NativeMethodInfoPtr_Refresh_Internal_Void_0;
	}
}
