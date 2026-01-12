using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace MidiPlayerTK
{
	// Token: 0x02000003 RID: 3
	public class SFData : Object
	{
		// Token: 0x06000040 RID: 64 RVA: 0x00003AE8 File Offset: 0x00001CE8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 313, XrefRangeEnd = 322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SFData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SFData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003B34 File Offset: 0x00001D34
		// Note: this type is marked as 'beforefieldinit'.
		static SFData()
		{
			Il2CppClassPointerStore<SFData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "SFData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SFData>.NativeClassPtr);
			SFData.NativeFieldInfoPtr_Source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFData>.NativeClassPtr, "Source");
			SFData.NativeFieldInfoPtr_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFData>.NativeClassPtr, "version");
			SFData.NativeFieldInfoPtr_romver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFData>.NativeClassPtr, "romver");
			SFData.NativeFieldInfoPtr_samplepos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFData>.NativeClassPtr, "samplepos");
			SFData.NativeFieldInfoPtr_fname = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFData>.NativeClassPtr, "fname");
			SFData.NativeFieldInfoPtr_info = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFData>.NativeClassPtr, "info");
			SFData.NativeFieldInfoPtr_preset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFData>.NativeClassPtr, "preset");
			SFData.NativeFieldInfoPtr_inst = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFData>.NativeClassPtr, "inst");
			SFData.NativeFieldInfoPtr_Samples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFData>.NativeClassPtr, "Samples");
			SFData.NativeFieldInfoPtr_SampleData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFData>.NativeClassPtr, "SampleData");
			SFData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFData>.NativeClassPtr, 100663357);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003C40 File Offset: 0x00001E40
		public SFData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00003C4C File Offset: 0x00001E4C
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00003C74 File Offset: 0x00001E74
		public unsafe SFFile.SfSource Source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_Source);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_Source)) = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00003C98 File Offset: 0x00001E98
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00003CCC File Offset: 0x00001ECC
		public unsafe SFVersion version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_version);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SFVersion>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_version), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00003CF4 File Offset: 0x00001EF4
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00003D28 File Offset: 0x00001F28
		public unsafe SFVersion romver
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_romver);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SFVersion>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_romver), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00003D50 File Offset: 0x00001F50
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00003D78 File Offset: 0x00001F78
		public unsafe uint samplepos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_samplepos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_samplepos)) = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00003D9C File Offset: 0x00001F9C
		// (set) Token: 0x0600004C RID: 76 RVA: 0x00003DC5 File Offset: 0x00001FC5
		public unsafe string fname
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_fname);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_fname), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00003DEC File Offset: 0x00001FEC
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00003E20 File Offset: 0x00002020
		public unsafe List<SFInfo> info
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_info);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SFInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_info), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00003E48 File Offset: 0x00002048
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00003E7C File Offset: 0x0000207C
		public unsafe Il2CppReferenceArray<HiPreset> preset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_preset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<HiPreset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_preset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00003EA4 File Offset: 0x000020A4
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00003ED8 File Offset: 0x000020D8
		public unsafe Il2CppReferenceArray<HiInstrument> inst
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_inst);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<HiInstrument>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_inst), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00003F00 File Offset: 0x00002100
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00003F34 File Offset: 0x00002134
		public unsafe Il2CppReferenceArray<HiSample> Samples
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_Samples);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<HiSample>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_Samples), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00003F5C File Offset: 0x0000215C
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00003F90 File Offset: 0x00002190
		public unsafe Il2CppStructArray<byte> SampleData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_SampleData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFData.NativeFieldInfoPtr_SampleData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeFieldInfoPtr_Source;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeFieldInfoPtr_version;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeFieldInfoPtr_romver;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeFieldInfoPtr_samplepos;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeFieldInfoPtr_fname;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeFieldInfoPtr_info;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeFieldInfoPtr_preset;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeFieldInfoPtr_inst;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeFieldInfoPtr_Samples;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeFieldInfoPtr_SampleData;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
