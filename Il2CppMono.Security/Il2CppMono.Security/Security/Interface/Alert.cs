using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Security.Interface
{
	// Token: 0x0200003A RID: 58
	public class Alert : Object
	{
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x0000F3F4 File Offset: 0x0000D5F4
		public unsafe AlertLevel Level
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Alert.NativeMethodInfoPtr_get_Level_Public_get_AlertLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000F444 File Offset: 0x0000D644
		public unsafe AlertDescription Description
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52573, RefRangeEnd = 52581, XrefRangeStart = 52573, XrefRangeEnd = 52581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Alert.NativeMethodInfoPtr_get_Description_Public_get_AlertDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000F494 File Offset: 0x0000D694
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1106301, RefRangeEnd = 1106303, XrefRangeStart = 1106300, XrefRangeEnd = 1106301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Alert(AlertDescription description)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Alert>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref description;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Alert.NativeMethodInfoPtr__ctor_Public_Void_AlertDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000F4F4 File Offset: 0x0000D6F4
		[CallerCount(0)]
		public unsafe void inferAlertLevel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Alert.NativeMethodInfoPtr_inferAlertLevel_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000F538 File Offset: 0x0000D738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1106303, XrefRangeEnd = 1106312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Alert.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000F590 File Offset: 0x0000D790
		// Note: this type is marked as 'beforefieldinit'.
		static Alert()
		{
			Il2CppClassPointerStore<Alert>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.Interface", "Alert");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Alert>.NativeClassPtr);
			Alert.NativeFieldInfoPtr_level = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Alert>.NativeClassPtr, "level");
			Alert.NativeFieldInfoPtr_description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Alert>.NativeClassPtr, "description");
			Alert.NativeMethodInfoPtr_get_Level_Public_get_AlertLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Alert>.NativeClassPtr, 100663615);
			Alert.NativeMethodInfoPtr_get_Description_Public_get_AlertDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Alert>.NativeClassPtr, 100663616);
			Alert.NativeMethodInfoPtr__ctor_Public_Void_AlertDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Alert>.NativeClassPtr, 100663617);
			Alert.NativeMethodInfoPtr_inferAlertLevel_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Alert>.NativeClassPtr, 100663618);
			Alert.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Alert>.NativeClassPtr, 100663619);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00002190 File Offset: 0x00000390
		public Alert(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000F64C File Offset: 0x0000D84C
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000F674 File Offset: 0x0000D874
		public unsafe AlertLevel level
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Alert.NativeFieldInfoPtr_level);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Alert.NativeFieldInfoPtr_level)) = value;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000F698 File Offset: 0x0000D898
		// (set) Token: 0x060002DA RID: 730 RVA: 0x0000F6C0 File Offset: 0x0000D8C0
		public unsafe AlertDescription description
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Alert.NativeFieldInfoPtr_description);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Alert.NativeFieldInfoPtr_description)) = value;
			}
		}

		// Token: 0x04000205 RID: 517
		private static readonly IntPtr NativeFieldInfoPtr_level;

		// Token: 0x04000206 RID: 518
		private static readonly IntPtr NativeFieldInfoPtr_description;

		// Token: 0x04000207 RID: 519
		private static readonly IntPtr NativeMethodInfoPtr_get_Level_Public_get_AlertLevel_0;

		// Token: 0x04000208 RID: 520
		private static readonly IntPtr NativeMethodInfoPtr_get_Description_Public_get_AlertDescription_0;

		// Token: 0x04000209 RID: 521
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AlertDescription_0;

		// Token: 0x0400020A RID: 522
		private static readonly IntPtr NativeMethodInfoPtr_inferAlertLevel_Private_Void_0;

		// Token: 0x0400020B RID: 523
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
