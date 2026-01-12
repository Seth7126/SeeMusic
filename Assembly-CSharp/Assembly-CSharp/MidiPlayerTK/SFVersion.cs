using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x020000BA RID: 186
	public class SFVersion : Object
	{
		// Token: 0x06001EF8 RID: 7928 RVA: 0x000ADEC8 File Offset: 0x000AC0C8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SFVersion()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SFVersion>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFVersion.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x000ADF14 File Offset: 0x000AC114
		// Note: this type is marked as 'beforefieldinit'.
		static SFVersion()
		{
			Il2CppClassPointerStore<SFVersion>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "SFVersion");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SFVersion>.NativeClassPtr);
			SFVersion.NativeFieldInfoPtr_major = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFVersion>.NativeClassPtr, "major");
			SFVersion.NativeFieldInfoPtr_minor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFVersion>.NativeClassPtr, "minor");
			SFVersion.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFVersion>.NativeClassPtr, 100668464);
		}

		// Token: 0x06001EFA RID: 7930 RVA: 0x00003C40 File Offset: 0x00001E40
		public SFVersion(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06001EFB RID: 7931 RVA: 0x000ADF80 File Offset: 0x000AC180
		// (set) Token: 0x06001EFC RID: 7932 RVA: 0x000ADFA8 File Offset: 0x000AC1A8
		public unsafe ushort major
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFVersion.NativeFieldInfoPtr_major);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFVersion.NativeFieldInfoPtr_major)) = value;
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06001EFD RID: 7933 RVA: 0x000ADFCC File Offset: 0x000AC1CC
		// (set) Token: 0x06001EFE RID: 7934 RVA: 0x000ADFF4 File Offset: 0x000AC1F4
		public unsafe ushort minor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFVersion.NativeFieldInfoPtr_minor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFVersion.NativeFieldInfoPtr_minor)) = value;
			}
		}

		// Token: 0x04001977 RID: 6519
		private static readonly IntPtr NativeFieldInfoPtr_major;

		// Token: 0x04001978 RID: 6520
		private static readonly IntPtr NativeFieldInfoPtr_minor;

		// Token: 0x04001979 RID: 6521
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
