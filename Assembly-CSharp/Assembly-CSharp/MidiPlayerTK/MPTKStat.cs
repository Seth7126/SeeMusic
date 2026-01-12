using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x02000392 RID: 914
	public class MPTKStat : Object
	{
		// Token: 0x0600A1E1 RID: 41441 RVA: 0x00358F8C File Offset: 0x0035718C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MPTKStat()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MPTKStat>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKStat.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A1E2 RID: 41442 RVA: 0x00358FD8 File Offset: 0x003571D8
		// Note: this type is marked as 'beforefieldinit'.
		static MPTKStat()
		{
			Il2CppClassPointerStore<MPTKStat>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MPTKStat");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MPTKStat>.NativeClassPtr);
			MPTKStat.NativeFieldInfoPtr_CountAll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKStat>.NativeClassPtr, "CountAll");
			MPTKStat.NativeFieldInfoPtr_CountNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKStat>.NativeClassPtr, "CountNote");
			MPTKStat.NativeFieldInfoPtr_CountPreset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKStat>.NativeClassPtr, "CountPreset");
			MPTKStat.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKStat>.NativeClassPtr, 100688568);
		}

		// Token: 0x0600A1E3 RID: 41443 RVA: 0x00003C40 File Offset: 0x00001E40
		public MPTKStat(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17002005 RID: 8197
		// (get) Token: 0x0600A1E4 RID: 41444 RVA: 0x00359058 File Offset: 0x00357258
		// (set) Token: 0x0600A1E5 RID: 41445 RVA: 0x00359080 File Offset: 0x00357280
		public unsafe int CountAll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKStat.NativeFieldInfoPtr_CountAll);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKStat.NativeFieldInfoPtr_CountAll)) = value;
			}
		}

		// Token: 0x17002006 RID: 8198
		// (get) Token: 0x0600A1E6 RID: 41446 RVA: 0x003590A4 File Offset: 0x003572A4
		// (set) Token: 0x0600A1E7 RID: 41447 RVA: 0x003590CC File Offset: 0x003572CC
		public unsafe int CountNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKStat.NativeFieldInfoPtr_CountNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKStat.NativeFieldInfoPtr_CountNote)) = value;
			}
		}

		// Token: 0x17002007 RID: 8199
		// (get) Token: 0x0600A1E8 RID: 41448 RVA: 0x003590F0 File Offset: 0x003572F0
		// (set) Token: 0x0600A1E9 RID: 41449 RVA: 0x00359118 File Offset: 0x00357318
		public unsafe int CountPreset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKStat.NativeFieldInfoPtr_CountPreset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKStat.NativeFieldInfoPtr_CountPreset)) = value;
			}
		}

		// Token: 0x04008289 RID: 33417
		private static readonly IntPtr NativeFieldInfoPtr_CountAll;

		// Token: 0x0400828A RID: 33418
		private static readonly IntPtr NativeFieldInfoPtr_CountNote;

		// Token: 0x0400828B RID: 33419
		private static readonly IntPtr NativeFieldInfoPtr_CountPreset;

		// Token: 0x0400828C RID: 33420
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
