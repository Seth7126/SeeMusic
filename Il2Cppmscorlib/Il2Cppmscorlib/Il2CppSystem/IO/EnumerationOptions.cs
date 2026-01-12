using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.IO
{
	// Token: 0x02000780 RID: 1920
	public class EnumerationOptions : Object
	{
		// Token: 0x1700180D RID: 6157
		// (get) Token: 0x06005ED5 RID: 24277 RVA: 0x00204950 File Offset: 0x00202B50
		public unsafe static EnumerationOptions Compatible
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1369854, XrefRangeEnd = 1369858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerationOptions.NativeMethodInfoPtr_get_Compatible_Internal_Static_get_EnumerationOptions_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EnumerationOptions>(intPtr3) : null;
			}
		}

		// Token: 0x1700180E RID: 6158
		// (get) Token: 0x06005ED6 RID: 24278 RVA: 0x00204998 File Offset: 0x00202B98
		public unsafe static EnumerationOptions CompatibleRecursive
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1369858, XrefRangeEnd = 1369862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerationOptions.NativeMethodInfoPtr_get_CompatibleRecursive_Private_Static_get_EnumerationOptions_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EnumerationOptions>(intPtr3) : null;
			}
		}

		// Token: 0x1700180F RID: 6159
		// (get) Token: 0x06005ED7 RID: 24279 RVA: 0x002049E0 File Offset: 0x00202BE0
		public unsafe static EnumerationOptions Default
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1369862, XrefRangeEnd = 1369866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerationOptions.NativeMethodInfoPtr_get_Default_Internal_Static_get_EnumerationOptions_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EnumerationOptions>(intPtr3) : null;
			}
		}

		// Token: 0x06005ED8 RID: 24280 RVA: 0x00204A28 File Offset: 0x00202C28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1369866, XrefRangeEnd = 1369867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnumerationOptions()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerationOptions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005ED9 RID: 24281 RVA: 0x00204A74 File Offset: 0x00202C74
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1369874, RefRangeEnd = 1369877, XrefRangeStart = 1369867, XrefRangeEnd = 1369874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EnumerationOptions FromSearchOption(SearchOption searchOption)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref searchOption;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerationOptions.NativeMethodInfoPtr_FromSearchOption_Internal_Static_EnumerationOptions_SearchOption_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EnumerationOptions>(intPtr3) : null;
			}
		}

		// Token: 0x17001810 RID: 6160
		// (get) Token: 0x06005EDA RID: 24282 RVA: 0x00204AD0 File Offset: 0x00202CD0
		// (set) Token: 0x06005EDB RID: 24283 RVA: 0x00204B20 File Offset: 0x00202D20
		public unsafe bool RecurseSubdirectories
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerationOptions.NativeMethodInfoPtr_get_RecurseSubdirectories_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerationOptions.NativeMethodInfoPtr_set_RecurseSubdirectories_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001811 RID: 6161
		// (get) Token: 0x06005EDC RID: 24284 RVA: 0x00204B74 File Offset: 0x00202D74
		// (set) Token: 0x06005EDD RID: 24285 RVA: 0x00204BC4 File Offset: 0x00202DC4
		public unsafe bool IgnoreInaccessible
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52573, RefRangeEnd = 52581, XrefRangeStart = 52573, XrefRangeEnd = 52581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerationOptions.NativeMethodInfoPtr_get_IgnoreInaccessible_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerationOptions.NativeMethodInfoPtr_set_IgnoreInaccessible_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001812 RID: 6162
		// (get) Token: 0x06005EDE RID: 24286 RVA: 0x00204C18 File Offset: 0x00202E18
		public unsafe int BufferSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerationOptions.NativeMethodInfoPtr_get_BufferSize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001813 RID: 6163
		// (get) Token: 0x06005EDF RID: 24287 RVA: 0x00204C68 File Offset: 0x00202E68
		// (set) Token: 0x06005EE0 RID: 24288 RVA: 0x00204CB8 File Offset: 0x00202EB8
		public unsafe FileAttributes AttributesToSkip
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerationOptions.NativeMethodInfoPtr_get_AttributesToSkip_Public_get_FileAttributes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerationOptions.NativeMethodInfoPtr_set_AttributesToSkip_Public_set_Void_FileAttributes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001814 RID: 6164
		// (get) Token: 0x06005EE1 RID: 24289 RVA: 0x00204D0C File Offset: 0x00202F0C
		// (set) Token: 0x06005EE2 RID: 24290 RVA: 0x00204D5C File Offset: 0x00202F5C
		public unsafe MatchType MatchType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerationOptions.NativeMethodInfoPtr_get_MatchType_Public_get_MatchType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerationOptions.NativeMethodInfoPtr_set_MatchType_Public_set_Void_MatchType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001815 RID: 6165
		// (get) Token: 0x06005EE3 RID: 24291 RVA: 0x00204DB0 File Offset: 0x00202FB0
		public unsafe MatchCasing MatchCasing
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerationOptions.NativeMethodInfoPtr_get_MatchCasing_Public_get_MatchCasing_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001816 RID: 6166
		// (get) Token: 0x06005EE4 RID: 24292 RVA: 0x00204E00 File Offset: 0x00203000
		public unsafe bool ReturnSpecialDirectories
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerationOptions.NativeMethodInfoPtr_get_ReturnSpecialDirectories_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005EE5 RID: 24293 RVA: 0x00204E50 File Offset: 0x00203050
		// Note: this type is marked as 'beforefieldinit'.
		static EnumerationOptions()
		{
			Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "EnumerationOptions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr);
			EnumerationOptions.NativeFieldInfoPtr_field_Private_Static_EnumerationOptions_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, "<Compatible>k__BackingField");
			EnumerationOptions.NativeFieldInfoPtr_field_Private_Static_EnumerationOptions_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, "<CompatibleRecursive>k__BackingField");
			EnumerationOptions.NativeFieldInfoPtr_field_Private_Static_EnumerationOptions_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, "<Default>k__BackingField");
			EnumerationOptions.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, "<RecurseSubdirectories>k__BackingField");
			EnumerationOptions.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, "<IgnoreInaccessible>k__BackingField");
			EnumerationOptions.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, "<BufferSize>k__BackingField");
			EnumerationOptions.NativeFieldInfoPtr_field_Private_FileAttributes_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, "<AttributesToSkip>k__BackingField");
			EnumerationOptions.NativeFieldInfoPtr_field_Private_MatchType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, "<MatchType>k__BackingField");
			EnumerationOptions.NativeFieldInfoPtr_field_Private_MatchCasing_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, "<MatchCasing>k__BackingField");
			EnumerationOptions.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, "<ReturnSpecialDirectories>k__BackingField");
			EnumerationOptions.NativeMethodInfoPtr_get_Compatible_Internal_Static_get_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, 100676034);
			EnumerationOptions.NativeMethodInfoPtr_get_CompatibleRecursive_Private_Static_get_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, 100676035);
			EnumerationOptions.NativeMethodInfoPtr_get_Default_Internal_Static_get_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, 100676036);
			EnumerationOptions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, 100676037);
			EnumerationOptions.NativeMethodInfoPtr_FromSearchOption_Internal_Static_EnumerationOptions_SearchOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, 100676038);
			EnumerationOptions.NativeMethodInfoPtr_get_RecurseSubdirectories_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, 100676039);
			EnumerationOptions.NativeMethodInfoPtr_set_RecurseSubdirectories_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, 100676040);
			EnumerationOptions.NativeMethodInfoPtr_get_IgnoreInaccessible_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, 100676041);
			EnumerationOptions.NativeMethodInfoPtr_set_IgnoreInaccessible_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, 100676042);
			EnumerationOptions.NativeMethodInfoPtr_get_BufferSize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, 100676043);
			EnumerationOptions.NativeMethodInfoPtr_get_AttributesToSkip_Public_get_FileAttributes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, 100676044);
			EnumerationOptions.NativeMethodInfoPtr_set_AttributesToSkip_Public_set_Void_FileAttributes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, 100676045);
			EnumerationOptions.NativeMethodInfoPtr_get_MatchType_Public_get_MatchType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, 100676046);
			EnumerationOptions.NativeMethodInfoPtr_set_MatchType_Public_set_Void_MatchType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, 100676047);
			EnumerationOptions.NativeMethodInfoPtr_get_MatchCasing_Public_get_MatchCasing_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, 100676048);
			EnumerationOptions.NativeMethodInfoPtr_get_ReturnSpecialDirectories_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerationOptions>.NativeClassPtr, 100676049);
		}

		// Token: 0x06005EE6 RID: 24294 RVA: 0x0000215C File Offset: 0x0000035C
		public EnumerationOptions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001803 RID: 6147
		// (get) Token: 0x06005EE7 RID: 24295 RVA: 0x00205088 File Offset: 0x00203288
		// (set) Token: 0x06005EE8 RID: 24296 RVA: 0x002050B3 File Offset: 0x002032B3
		public unsafe static EnumerationOptions field_Private_Static_EnumerationOptions_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumerationOptions.NativeFieldInfoPtr_field_Private_Static_EnumerationOptions_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnumerationOptions>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumerationOptions.NativeFieldInfoPtr_field_Private_Static_EnumerationOptions_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001804 RID: 6148
		// (get) Token: 0x06005EE9 RID: 24297 RVA: 0x002050C8 File Offset: 0x002032C8
		// (set) Token: 0x06005EEA RID: 24298 RVA: 0x002050F3 File Offset: 0x002032F3
		public unsafe static EnumerationOptions field_Private_Static_EnumerationOptions_1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumerationOptions.NativeFieldInfoPtr_field_Private_Static_EnumerationOptions_1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnumerationOptions>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumerationOptions.NativeFieldInfoPtr_field_Private_Static_EnumerationOptions_1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001805 RID: 6149
		// (get) Token: 0x06005EEB RID: 24299 RVA: 0x00205108 File Offset: 0x00203308
		// (set) Token: 0x06005EEC RID: 24300 RVA: 0x00205133 File Offset: 0x00203333
		public unsafe static EnumerationOptions field_Private_Static_EnumerationOptions_2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumerationOptions.NativeFieldInfoPtr_field_Private_Static_EnumerationOptions_2, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnumerationOptions>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumerationOptions.NativeFieldInfoPtr_field_Private_Static_EnumerationOptions_2, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001806 RID: 6150
		// (get) Token: 0x06005EED RID: 24301 RVA: 0x00205148 File Offset: 0x00203348
		// (set) Token: 0x06005EEE RID: 24302 RVA: 0x00205170 File Offset: 0x00203370
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerationOptions.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerationOptions.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17001807 RID: 6151
		// (get) Token: 0x06005EEF RID: 24303 RVA: 0x00205194 File Offset: 0x00203394
		// (set) Token: 0x06005EF0 RID: 24304 RVA: 0x002051BC File Offset: 0x002033BC
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerationOptions.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerationOptions.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x17001808 RID: 6152
		// (get) Token: 0x06005EF1 RID: 24305 RVA: 0x002051E0 File Offset: 0x002033E0
		// (set) Token: 0x06005EF2 RID: 24306 RVA: 0x00205208 File Offset: 0x00203408
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerationOptions.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerationOptions.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17001809 RID: 6153
		// (get) Token: 0x06005EF3 RID: 24307 RVA: 0x0020522C File Offset: 0x0020342C
		// (set) Token: 0x06005EF4 RID: 24308 RVA: 0x00205254 File Offset: 0x00203454
		public unsafe FileAttributes field_Private_FileAttributes_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerationOptions.NativeFieldInfoPtr_field_Private_FileAttributes_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerationOptions.NativeFieldInfoPtr_field_Private_FileAttributes_0)) = value;
			}
		}

		// Token: 0x1700180A RID: 6154
		// (get) Token: 0x06005EF5 RID: 24309 RVA: 0x00205278 File Offset: 0x00203478
		// (set) Token: 0x06005EF6 RID: 24310 RVA: 0x002052A0 File Offset: 0x002034A0
		public unsafe MatchType field_Private_MatchType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerationOptions.NativeFieldInfoPtr_field_Private_MatchType_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerationOptions.NativeFieldInfoPtr_field_Private_MatchType_0)) = value;
			}
		}

		// Token: 0x1700180B RID: 6155
		// (get) Token: 0x06005EF7 RID: 24311 RVA: 0x002052C4 File Offset: 0x002034C4
		// (set) Token: 0x06005EF8 RID: 24312 RVA: 0x002052EC File Offset: 0x002034EC
		public unsafe MatchCasing field_Private_MatchCasing_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerationOptions.NativeFieldInfoPtr_field_Private_MatchCasing_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerationOptions.NativeFieldInfoPtr_field_Private_MatchCasing_0)) = value;
			}
		}

		// Token: 0x1700180C RID: 6156
		// (get) Token: 0x06005EF9 RID: 24313 RVA: 0x00205310 File Offset: 0x00203510
		// (set) Token: 0x06005EFA RID: 24314 RVA: 0x00205338 File Offset: 0x00203538
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerationOptions.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerationOptions.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x04004EFC RID: 20220
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_EnumerationOptions_0;

		// Token: 0x04004EFD RID: 20221
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_EnumerationOptions_1;

		// Token: 0x04004EFE RID: 20222
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_EnumerationOptions_2;

		// Token: 0x04004EFF RID: 20223
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04004F00 RID: 20224
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04004F01 RID: 20225
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04004F02 RID: 20226
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_FileAttributes_0;

		// Token: 0x04004F03 RID: 20227
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MatchType_0;

		// Token: 0x04004F04 RID: 20228
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MatchCasing_0;

		// Token: 0x04004F05 RID: 20229
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x04004F06 RID: 20230
		private static readonly IntPtr NativeMethodInfoPtr_get_Compatible_Internal_Static_get_EnumerationOptions_0;

		// Token: 0x04004F07 RID: 20231
		private static readonly IntPtr NativeMethodInfoPtr_get_CompatibleRecursive_Private_Static_get_EnumerationOptions_0;

		// Token: 0x04004F08 RID: 20232
		private static readonly IntPtr NativeMethodInfoPtr_get_Default_Internal_Static_get_EnumerationOptions_0;

		// Token: 0x04004F09 RID: 20233
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04004F0A RID: 20234
		private static readonly IntPtr NativeMethodInfoPtr_FromSearchOption_Internal_Static_EnumerationOptions_SearchOption_0;

		// Token: 0x04004F0B RID: 20235
		private static readonly IntPtr NativeMethodInfoPtr_get_RecurseSubdirectories_Public_get_Boolean_0;

		// Token: 0x04004F0C RID: 20236
		private static readonly IntPtr NativeMethodInfoPtr_set_RecurseSubdirectories_Public_set_Void_Boolean_0;

		// Token: 0x04004F0D RID: 20237
		private static readonly IntPtr NativeMethodInfoPtr_get_IgnoreInaccessible_Public_get_Boolean_0;

		// Token: 0x04004F0E RID: 20238
		private static readonly IntPtr NativeMethodInfoPtr_set_IgnoreInaccessible_Public_set_Void_Boolean_0;

		// Token: 0x04004F0F RID: 20239
		private static readonly IntPtr NativeMethodInfoPtr_get_BufferSize_Public_get_Int32_0;

		// Token: 0x04004F10 RID: 20240
		private static readonly IntPtr NativeMethodInfoPtr_get_AttributesToSkip_Public_get_FileAttributes_0;

		// Token: 0x04004F11 RID: 20241
		private static readonly IntPtr NativeMethodInfoPtr_set_AttributesToSkip_Public_set_Void_FileAttributes_0;

		// Token: 0x04004F12 RID: 20242
		private static readonly IntPtr NativeMethodInfoPtr_get_MatchType_Public_get_MatchType_0;

		// Token: 0x04004F13 RID: 20243
		private static readonly IntPtr NativeMethodInfoPtr_set_MatchType_Public_set_Void_MatchType_0;

		// Token: 0x04004F14 RID: 20244
		private static readonly IntPtr NativeMethodInfoPtr_get_MatchCasing_Public_get_MatchCasing_0;

		// Token: 0x04004F15 RID: 20245
		private static readonly IntPtr NativeMethodInfoPtr_get_ReturnSpecialDirectories_Public_get_Boolean_0;
	}
}
