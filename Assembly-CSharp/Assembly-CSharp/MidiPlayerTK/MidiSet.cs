using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace MidiPlayerTK
{
	// Token: 0x020002C6 RID: 710
	public class MidiSet : Object
	{
		// Token: 0x17001905 RID: 6405
		// (get) Token: 0x06007F81 RID: 32641 RVA: 0x002A57E4 File Offset: 0x002A39E4
		public unsafe SoundFontInfo ActiveSounFontInfo
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 293867, RefRangeEnd = 293872, XrefRangeStart = 293863, XrefRangeEnd = 293867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSet.NativeMethodInfoPtr_get_ActiveSounFontInfo_Public_get_SoundFontInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SoundFontInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06007F82 RID: 32642 RVA: 0x002A583C File Offset: 0x002A3A3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 293872, XrefRangeEnd = 293881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiSet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007F83 RID: 32643 RVA: 0x002A5888 File Offset: 0x002A3A88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 293881, XrefRangeEnd = 293891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddSoundFont(ImSoundFont imsf)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(imsf);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSet.NativeMethodInfoPtr_AddSoundFont_Public_Void_ImSoundFont_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007F84 RID: 32644 RVA: 0x002A58E4 File Offset: 0x002A3AE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 293891, XrefRangeEnd = 293892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LastIndexSoundFont()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSet.NativeMethodInfoPtr_LastIndexSoundFont_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007F85 RID: 32645 RVA: 0x002A5934 File Offset: 0x002A3B34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 293892, XrefRangeEnd = 293897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetActiveSoundFont(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSet.NativeMethodInfoPtr_SetActiveSoundFont_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007F86 RID: 32646 RVA: 0x002A5988 File Offset: 0x002A3B88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 293930, RefRangeEnd = 293931, XrefRangeStart = 293897, XrefRangeEnd = 293930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Save()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSet.NativeMethodInfoPtr_Save_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007F87 RID: 32647 RVA: 0x002A59CC File Offset: 0x002A3BCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 293931, XrefRangeEnd = 293970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MidiSet Load(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSet.NativeMethodInfoPtr_Load_Public_Static_MidiSet_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiSet>(intPtr3) : null;
			}
		}

		// Token: 0x06007F88 RID: 32648 RVA: 0x002A5A2C File Offset: 0x002A3C2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 293996, RefRangeEnd = 293997, XrefRangeStart = 293970, XrefRangeEnd = 293996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MidiSet LoadRsc(string data)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSet.NativeMethodInfoPtr_LoadRsc_Public_Static_MidiSet_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiSet>(intPtr3) : null;
			}
		}

		// Token: 0x06007F89 RID: 32649 RVA: 0x002A5A8C File Offset: 0x002A3C8C
		// Note: this type is marked as 'beforefieldinit'.
		static MidiSet()
		{
			Il2CppClassPointerStore<MidiSet>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MidiSet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSet>.NativeClassPtr);
			MidiSet.NativeFieldInfoPtr_SoundFonts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSet>.NativeClassPtr, "SoundFonts");
			MidiSet.NativeFieldInfoPtr_IndexSelectedSF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSet>.NativeClassPtr, "IndexSelectedSF");
			MidiSet.NativeFieldInfoPtr_MidiFiles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSet>.NativeClassPtr, "MidiFiles");
			MidiSet.NativeMethodInfoPtr_get_ActiveSounFontInfo_Public_get_SoundFontInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSet>.NativeClassPtr, 100683478);
			MidiSet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSet>.NativeClassPtr, 100683479);
			MidiSet.NativeMethodInfoPtr_AddSoundFont_Public_Void_ImSoundFont_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSet>.NativeClassPtr, 100683480);
			MidiSet.NativeMethodInfoPtr_LastIndexSoundFont_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSet>.NativeClassPtr, 100683481);
			MidiSet.NativeMethodInfoPtr_SetActiveSoundFont_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSet>.NativeClassPtr, 100683482);
			MidiSet.NativeMethodInfoPtr_Save_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSet>.NativeClassPtr, 100683483);
			MidiSet.NativeMethodInfoPtr_Load_Public_Static_MidiSet_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSet>.NativeClassPtr, 100683484);
			MidiSet.NativeMethodInfoPtr_LoadRsc_Public_Static_MidiSet_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSet>.NativeClassPtr, 100683485);
		}

		// Token: 0x06007F8A RID: 32650 RVA: 0x00003C40 File Offset: 0x00001E40
		public MidiSet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001902 RID: 6402
		// (get) Token: 0x06007F8B RID: 32651 RVA: 0x002A5B98 File Offset: 0x002A3D98
		// (set) Token: 0x06007F8C RID: 32652 RVA: 0x002A5BCC File Offset: 0x002A3DCC
		public unsafe List<SoundFontInfo> SoundFonts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSet.NativeFieldInfoPtr_SoundFonts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SoundFontInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSet.NativeFieldInfoPtr_SoundFonts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001903 RID: 6403
		// (get) Token: 0x06007F8D RID: 32653 RVA: 0x002A5BF4 File Offset: 0x002A3DF4
		// (set) Token: 0x06007F8E RID: 32654 RVA: 0x002A5C1C File Offset: 0x002A3E1C
		public unsafe int IndexSelectedSF
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSet.NativeFieldInfoPtr_IndexSelectedSF);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSet.NativeFieldInfoPtr_IndexSelectedSF)) = value;
			}
		}

		// Token: 0x17001904 RID: 6404
		// (get) Token: 0x06007F8F RID: 32655 RVA: 0x002A5C40 File Offset: 0x002A3E40
		// (set) Token: 0x06007F90 RID: 32656 RVA: 0x002A5C74 File Offset: 0x002A3E74
		public unsafe List<string> MidiFiles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSet.NativeFieldInfoPtr_MidiFiles);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSet.NativeFieldInfoPtr_MidiFiles), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400671E RID: 26398
		private static readonly IntPtr NativeFieldInfoPtr_SoundFonts;

		// Token: 0x0400671F RID: 26399
		private static readonly IntPtr NativeFieldInfoPtr_IndexSelectedSF;

		// Token: 0x04006720 RID: 26400
		private static readonly IntPtr NativeFieldInfoPtr_MidiFiles;

		// Token: 0x04006721 RID: 26401
		private static readonly IntPtr NativeMethodInfoPtr_get_ActiveSounFontInfo_Public_get_SoundFontInfo_0;

		// Token: 0x04006722 RID: 26402
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04006723 RID: 26403
		private static readonly IntPtr NativeMethodInfoPtr_AddSoundFont_Public_Void_ImSoundFont_0;

		// Token: 0x04006724 RID: 26404
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexSoundFont_Public_Int32_0;

		// Token: 0x04006725 RID: 26405
		private static readonly IntPtr NativeMethodInfoPtr_SetActiveSoundFont_Public_Void_Int32_0;

		// Token: 0x04006726 RID: 26406
		private static readonly IntPtr NativeMethodInfoPtr_Save_Public_Void_0;

		// Token: 0x04006727 RID: 26407
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_MidiSet_String_0;

		// Token: 0x04006728 RID: 26408
		private static readonly IntPtr NativeMethodInfoPtr_LoadRsc_Public_Static_MidiSet_String_0;
	}
}
