using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x02000159 RID: 345
	public class SoundFontInfo : Object
	{
		// Token: 0x060041D7 RID: 16855 RVA: 0x001634D4 File Offset: 0x001616D4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SoundFontInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoundFontInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060041D8 RID: 16856 RVA: 0x00163520 File Offset: 0x00161720
		// Note: this type is marked as 'beforefieldinit'.
		static SoundFontInfo()
		{
			Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "SoundFontInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr);
			SoundFontInfo.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, "Name");
			SoundFontInfo.NativeFieldInfoPtr_PatchCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, "PatchCount");
			SoundFontInfo.NativeFieldInfoPtr_WaveCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, "WaveCount");
			SoundFontInfo.NativeFieldInfoPtr_WaveSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, "WaveSize");
			SoundFontInfo.NativeFieldInfoPtr_SF2Path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, "SF2Path");
			SoundFontInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, 100674050);
		}

		// Token: 0x060041D9 RID: 16857 RVA: 0x00003C40 File Offset: 0x00001E40
		public SoundFontInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x060041DA RID: 16858 RVA: 0x001635C8 File Offset: 0x001617C8
		// (set) Token: 0x060041DB RID: 16859 RVA: 0x001635F1 File Offset: 0x001617F1
		public unsafe string Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x060041DC RID: 16860 RVA: 0x00163618 File Offset: 0x00161818
		// (set) Token: 0x060041DD RID: 16861 RVA: 0x00163640 File Offset: 0x00161840
		public unsafe int PatchCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_PatchCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_PatchCount)) = value;
			}
		}

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x060041DE RID: 16862 RVA: 0x00163664 File Offset: 0x00161864
		// (set) Token: 0x060041DF RID: 16863 RVA: 0x0016368C File Offset: 0x0016188C
		public unsafe int WaveCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_WaveCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_WaveCount)) = value;
			}
		}

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x060041E0 RID: 16864 RVA: 0x001636B0 File Offset: 0x001618B0
		// (set) Token: 0x060041E1 RID: 16865 RVA: 0x001636D8 File Offset: 0x001618D8
		public unsafe long WaveSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_WaveSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_WaveSize)) = value;
			}
		}

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x060041E2 RID: 16866 RVA: 0x001636FC File Offset: 0x001618FC
		// (set) Token: 0x060041E3 RID: 16867 RVA: 0x00163725 File Offset: 0x00161925
		public unsafe string SF2Path
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_SF2Path);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_SF2Path), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003618 RID: 13848
		private static readonly IntPtr NativeFieldInfoPtr_Name;

		// Token: 0x04003619 RID: 13849
		private static readonly IntPtr NativeFieldInfoPtr_PatchCount;

		// Token: 0x0400361A RID: 13850
		private static readonly IntPtr NativeFieldInfoPtr_WaveCount;

		// Token: 0x0400361B RID: 13851
		private static readonly IntPtr NativeFieldInfoPtr_WaveSize;

		// Token: 0x0400361C RID: 13852
		private static readonly IntPtr NativeFieldInfoPtr_SF2Path;

		// Token: 0x0400361D RID: 13853
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
