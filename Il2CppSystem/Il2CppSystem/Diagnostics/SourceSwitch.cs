using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000106 RID: 262
	public class SourceSwitch : Switch
	{
		// Token: 0x06000DED RID: 3565 RVA: 0x00047D8C File Offset: 0x00045F8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 578169, XrefRangeEnd = 578177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SourceSwitch(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SourceSwitch>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SourceSwitch.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x00047DF0 File Offset: 0x00045FF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 578183, RefRangeEnd = 578185, XrefRangeStart = 578177, XrefRangeEnd = 578183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SourceSwitch(string displayName, string defaultSwitchValue)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SourceSwitch>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(displayName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultSwitchValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SourceSwitch.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000DEF RID: 3567 RVA: 0x00047E6C File Offset: 0x0004606C
		// (set) Token: 0x06000DF0 RID: 3568 RVA: 0x00047EBC File Offset: 0x000460BC
		public unsafe SourceLevels Level
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 578187, RefRangeEnd = 578193, XrefRangeStart = 578185, XrefRangeEnd = 578187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SourceSwitch.NativeMethodInfoPtr_get_Level_Public_get_SourceLevels_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 578193, XrefRangeEnd = 578194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SourceSwitch.NativeMethodInfoPtr_set_Level_Public_set_Void_SourceLevels_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x00047F10 File Offset: 0x00046110
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 578196, RefRangeEnd = 578202, XrefRangeStart = 578194, XrefRangeEnd = 578196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldTrace(TraceEventType eventType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SourceSwitch.NativeMethodInfoPtr_ShouldTrace_Public_Boolean_TraceEventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x00047F74 File Offset: 0x00046174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 578202, XrefRangeEnd = 578220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnValueChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SourceSwitch.NativeMethodInfoPtr_OnValueChanged_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x00047FC4 File Offset: 0x000461C4
		// Note: this type is marked as 'beforefieldinit'.
		static SourceSwitch()
		{
			Il2CppClassPointerStore<SourceSwitch>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "SourceSwitch");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SourceSwitch>.NativeClassPtr);
			SourceSwitch.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SourceSwitch>.NativeClassPtr, 100664989);
			SourceSwitch.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SourceSwitch>.NativeClassPtr, 100664990);
			SourceSwitch.NativeMethodInfoPtr_get_Level_Public_get_SourceLevels_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SourceSwitch>.NativeClassPtr, 100664991);
			SourceSwitch.NativeMethodInfoPtr_set_Level_Public_set_Void_SourceLevels_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SourceSwitch>.NativeClassPtr, 100664992);
			SourceSwitch.NativeMethodInfoPtr_ShouldTrace_Public_Boolean_TraceEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SourceSwitch>.NativeClassPtr, 100664993);
			SourceSwitch.NativeMethodInfoPtr_OnValueChanged_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SourceSwitch>.NativeClassPtr, 100664994);
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x00045858 File Offset: 0x00043A58
		public SourceSwitch(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000ADE RID: 2782
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000ADF RID: 2783
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x04000AE0 RID: 2784
		private static readonly IntPtr NativeMethodInfoPtr_get_Level_Public_get_SourceLevels_0;

		// Token: 0x04000AE1 RID: 2785
		private static readonly IntPtr NativeMethodInfoPtr_set_Level_Public_set_Void_SourceLevels_0;

		// Token: 0x04000AE2 RID: 2786
		private static readonly IntPtr NativeMethodInfoPtr_ShouldTrace_Public_Boolean_TraceEventType_0;

		// Token: 0x04000AE3 RID: 2787
		private static readonly IntPtr NativeMethodInfoPtr_OnValueChanged_Protected_Virtual_Void_0;
	}
}
