using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x020000FE RID: 254
	public class KeySignatureEvent : MetaEvent
	{
		// Token: 0x0600110C RID: 4364 RVA: 0x0004D06C File Offset: 0x0004B26C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954803, XrefRangeEnd = 954804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeySignatureEvent(BinaryReader br, int length)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeySignatureEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(br);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeySignatureEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x0004D0E4 File Offset: 0x0004B2E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954804, XrefRangeEnd = 954805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeySignatureEvent(int sharpsFlats, int majorMinor, long absoluteTime)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeySignatureEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sharpsFlats;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref majorMinor;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref absoluteTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeySignatureEvent.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x0600110E RID: 4366 RVA: 0x0004D168 File Offset: 0x0004B368
		public unsafe int SharpsFlats
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeySignatureEvent.NativeMethodInfoPtr_get_SharpsFlats_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x0600110F RID: 4367 RVA: 0x0004D1B8 File Offset: 0x0004B3B8
		public unsafe int MajorMinor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeySignatureEvent.NativeMethodInfoPtr_get_MajorMinor_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x0004D208 File Offset: 0x0004B408
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954805, XrefRangeEnd = 954814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeySignatureEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x0004D260 File Offset: 0x0004B460
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954814, XrefRangeEnd = 954817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Export(ref long absoluteTime, BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &absoluteTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeySignatureEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x0004D2D8 File Offset: 0x0004B4D8
		// Note: this type is marked as 'beforefieldinit'.
		static KeySignatureEvent()
		{
			Il2CppClassPointerStore<KeySignatureEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Midi", "KeySignatureEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeySignatureEvent>.NativeClassPtr);
			KeySignatureEvent.NativeFieldInfoPtr_sharpsFlats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeySignatureEvent>.NativeClassPtr, "sharpsFlats");
			KeySignatureEvent.NativeFieldInfoPtr_majorMinor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeySignatureEvent>.NativeClassPtr, "majorMinor");
			KeySignatureEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySignatureEvent>.NativeClassPtr, 100665084);
			KeySignatureEvent.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySignatureEvent>.NativeClassPtr, 100665085);
			KeySignatureEvent.NativeMethodInfoPtr_get_SharpsFlats_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySignatureEvent>.NativeClassPtr, 100665086);
			KeySignatureEvent.NativeMethodInfoPtr_get_MajorMinor_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySignatureEvent>.NativeClassPtr, 100665087);
			KeySignatureEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySignatureEvent>.NativeClassPtr, 100665088);
			KeySignatureEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySignatureEvent>.NativeClassPtr, 100665089);
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x0004D3A8 File Offset: 0x0004B5A8
		public KeySignatureEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06001114 RID: 4372 RVA: 0x0004D3B4 File Offset: 0x0004B5B4
		// (set) Token: 0x06001115 RID: 4373 RVA: 0x0004D3DC File Offset: 0x0004B5DC
		public unsafe byte sharpsFlats
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySignatureEvent.NativeFieldInfoPtr_sharpsFlats);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySignatureEvent.NativeFieldInfoPtr_sharpsFlats)) = value;
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06001116 RID: 4374 RVA: 0x0004D400 File Offset: 0x0004B600
		// (set) Token: 0x06001117 RID: 4375 RVA: 0x0004D428 File Offset: 0x0004B628
		public unsafe byte majorMinor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySignatureEvent.NativeFieldInfoPtr_majorMinor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySignatureEvent.NativeFieldInfoPtr_majorMinor)) = value;
			}
		}

		// Token: 0x04000D82 RID: 3458
		private static readonly IntPtr NativeFieldInfoPtr_sharpsFlats;

		// Token: 0x04000D83 RID: 3459
		private static readonly IntPtr NativeFieldInfoPtr_majorMinor;

		// Token: 0x04000D84 RID: 3460
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_Int32_0;

		// Token: 0x04000D85 RID: 3461
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int64_0;

		// Token: 0x04000D86 RID: 3462
		private static readonly IntPtr NativeMethodInfoPtr_get_SharpsFlats_Public_get_Int32_0;

		// Token: 0x04000D87 RID: 3463
		private static readonly IntPtr NativeMethodInfoPtr_get_MajorMinor_Public_get_Int32_0;

		// Token: 0x04000D88 RID: 3464
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000D89 RID: 3465
		private static readonly IntPtr NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0;
	}
}
