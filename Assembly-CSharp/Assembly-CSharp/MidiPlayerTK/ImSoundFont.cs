using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Networking;

namespace MidiPlayerTK
{
	// Token: 0x020002DE RID: 734
	[Serializable]
	public class ImSoundFont : Object
	{
		// Token: 0x060083DF RID: 33759 RVA: 0x002BEE3C File Offset: 0x002BD03C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305565, XrefRangeEnd = 305570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ImSoundFont()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001991 RID: 6545
		// (get) Token: 0x060083E0 RID: 33760 RVA: 0x002BEE88 File Offset: 0x002BD088
		public unsafe int IndexInstrumentBank
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305570, XrefRangeEnd = 305571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont.NativeMethodInfoPtr_get_IndexInstrumentBank_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001992 RID: 6546
		// (get) Token: 0x060083E1 RID: 33761 RVA: 0x002BEED8 File Offset: 0x002BD0D8
		public unsafe int IndexDrumBank
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305571, XrefRangeEnd = 305572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont.NativeMethodInfoPtr_get_IndexDrumBank_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060083E2 RID: 33762 RVA: 0x002BEF28 File Offset: 0x002BD128
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305572, XrefRangeEnd = 305573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectAllBanks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont.NativeMethodInfoPtr_SelectAllBanks_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060083E3 RID: 33763 RVA: 0x002BEF6C File Offset: 0x002BD16C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305573, XrefRangeEnd = 305574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnSelectAllBanks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont.NativeMethodInfoPtr_UnSelectAllBanks_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060083E4 RID: 33764 RVA: 0x002BEFB0 File Offset: 0x002BD1B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305574, XrefRangeEnd = 305575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InverseSelectedBanks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont.NativeMethodInfoPtr_InverseSelectedBanks_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060083E5 RID: 33765 RVA: 0x002BEFF4 File Offset: 0x002BD1F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 305580, RefRangeEnd = 305581, XrefRangeStart = 305575, XrefRangeEnd = 305580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FirstBank()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont.NativeMethodInfoPtr_FirstBank_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060083E6 RID: 33766 RVA: 0x002BF044 File Offset: 0x002BD244
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 305586, RefRangeEnd = 305587, XrefRangeStart = 305581, XrefRangeEnd = 305586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LastBank()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont.NativeMethodInfoPtr_LastBank_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060083E7 RID: 33767 RVA: 0x002BF094 File Offset: 0x002BD294
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 305726, RefRangeEnd = 305727, XrefRangeStart = 305587, XrefRangeEnd = 305726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ImSoundFont LoadMPTKSoundFont(string path, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont.NativeMethodInfoPtr_LoadMPTKSoundFont_Public_Static_ImSoundFont_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ImSoundFont>(intPtr3) : null;
		}

		// Token: 0x060083E8 RID: 33768 RVA: 0x002BF10C File Offset: 0x002BD30C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305727, XrefRangeEnd = 305756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadBanks(ImSoundFont imsf)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(imsf);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont.NativeMethodInfoPtr_LoadBanks_Public_Static_Void_ImSoundFont_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060083E9 RID: 33769 RVA: 0x002BF158 File Offset: 0x002BD358
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305756, XrefRangeEnd = 305804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveMPTK(string path, string name, bool onlyXML)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref onlyXML;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont.NativeMethodInfoPtr_SaveMPTK_Public_Void_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060083EA RID: 33770 RVA: 0x002BF1DC File Offset: 0x002BD3DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 305810, RefRangeEnd = 305812, XrefRangeStart = 305804, XrefRangeEnd = 305810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerator<float> LoadLiveSF(string pathSF, int defaultBank = -1, int drumBank = -1, Il2CppReferenceArray<MidiSynth> synths = null, bool restartPlayer = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pathSF);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultBank;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref drumBank;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(synths);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref restartPlayer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont.NativeMethodInfoPtr_LoadLiveSF_Public_Static_IEnumerator_1_Single_String_Int32_Int32_Il2CppReferenceArray_1_MidiSynth_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
		}

		// Token: 0x060083EB RID: 33771 RVA: 0x002BF28C File Offset: 0x002BD48C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 305908, RefRangeEnd = 305909, XrefRangeStart = 305812, XrefRangeEnd = 305908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateDefaultSoundFont(SFData sfData, int defaultBank, int drumBank, Il2CppReferenceArray<MidiSynth> synths = null, bool restartPlayer = true, List<MidiFilePlayer> playerToRestart = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sfData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultBank;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref drumBank;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(synths);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref restartPlayer;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerToRestart);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont.NativeMethodInfoPtr_CreateDefaultSoundFont_Public_Static_Void_SFData_Int32_Int32_Il2CppReferenceArray_1_MidiSynth_Boolean_List_1_MidiFilePlayer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060083EC RID: 33772 RVA: 0x002BF340 File Offset: 0x002BD540
		// Note: this type is marked as 'beforefieldinit'.
		static ImSoundFont()
		{
			Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "ImSoundFont");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr);
			ImSoundFont.NativeFieldInfoPtr_SoundFontName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, "SoundFontName");
			ImSoundFont.NativeFieldInfoPtr_DefaultBankNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, "DefaultBankNumber");
			ImSoundFont.NativeFieldInfoPtr_DrumKitBankNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, "DrumKitBankNumber");
			ImSoundFont.NativeFieldInfoPtr_field_Public_Static_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, "MAXBANKPRESET");
			ImSoundFont.NativeFieldInfoPtr_LoadType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, "LoadType");
			ImSoundFont.NativeFieldInfoPtr_CompressionFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, "CompressionFormat");
			ImSoundFont.NativeFieldInfoPtr_StrBankSelected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, "StrBankSelected");
			ImSoundFont.NativeFieldInfoPtr_LiveSF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, "LiveSF");
			ImSoundFont.NativeFieldInfoPtr_BankSelected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, "BankSelected");
			ImSoundFont.NativeFieldInfoPtr_HiSf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, "HiSf");
			ImSoundFont.NativeFieldInfoPtr_SamplesData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, "SamplesData");
			ImSoundFont.NativeFieldInfoPtr_Banks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, "Banks");
			ImSoundFont.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, 100684318);
			ImSoundFont.NativeMethodInfoPtr_get_IndexInstrumentBank_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, 100684319);
			ImSoundFont.NativeMethodInfoPtr_get_IndexDrumBank_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, 100684320);
			ImSoundFont.NativeMethodInfoPtr_SelectAllBanks_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, 100684321);
			ImSoundFont.NativeMethodInfoPtr_UnSelectAllBanks_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, 100684322);
			ImSoundFont.NativeMethodInfoPtr_InverseSelectedBanks_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, 100684323);
			ImSoundFont.NativeMethodInfoPtr_FirstBank_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, 100684324);
			ImSoundFont.NativeMethodInfoPtr_LastBank_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, 100684325);
			ImSoundFont.NativeMethodInfoPtr_LoadMPTKSoundFont_Public_Static_ImSoundFont_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, 100684326);
			ImSoundFont.NativeMethodInfoPtr_LoadBanks_Public_Static_Void_ImSoundFont_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, 100684327);
			ImSoundFont.NativeMethodInfoPtr_SaveMPTK_Public_Void_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, 100684328);
			ImSoundFont.NativeMethodInfoPtr_LoadLiveSF_Public_Static_IEnumerator_1_Single_String_Int32_Int32_Il2CppReferenceArray_1_MidiSynth_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, 100684329);
			ImSoundFont.NativeMethodInfoPtr_CreateDefaultSoundFont_Public_Static_Void_SFData_Int32_Int32_Il2CppReferenceArray_1_MidiSynth_Boolean_List_1_MidiFilePlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, 100684330);
		}

		// Token: 0x060083ED RID: 33773 RVA: 0x00003C40 File Offset: 0x00001E40
		public ImSoundFont(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001985 RID: 6533
		// (get) Token: 0x060083EE RID: 33774 RVA: 0x002BF564 File Offset: 0x002BD764
		// (set) Token: 0x060083EF RID: 33775 RVA: 0x002BF58D File Offset: 0x002BD78D
		public unsafe string SoundFontName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_SoundFontName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_SoundFontName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001986 RID: 6534
		// (get) Token: 0x060083F0 RID: 33776 RVA: 0x002BF5B4 File Offset: 0x002BD7B4
		// (set) Token: 0x060083F1 RID: 33777 RVA: 0x002BF5DC File Offset: 0x002BD7DC
		public unsafe int DefaultBankNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_DefaultBankNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_DefaultBankNumber)) = value;
			}
		}

		// Token: 0x17001987 RID: 6535
		// (get) Token: 0x060083F2 RID: 33778 RVA: 0x002BF600 File Offset: 0x002BD800
		// (set) Token: 0x060083F3 RID: 33779 RVA: 0x002BF628 File Offset: 0x002BD828
		public unsafe int DrumKitBankNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_DrumKitBankNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_DrumKitBankNumber)) = value;
			}
		}

		// Token: 0x17001988 RID: 6536
		// (get) Token: 0x060083F4 RID: 33780 RVA: 0x002BF64C File Offset: 0x002BD84C
		// (set) Token: 0x060083F5 RID: 33781 RVA: 0x002BF66A File Offset: 0x002BD86A
		public unsafe static int field_Public_Static_Int32_0
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ImSoundFont.NativeFieldInfoPtr_field_Public_Static_Int32_0, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ImSoundFont.NativeFieldInfoPtr_field_Public_Static_Int32_0, (void*)(&value));
			}
		}

		// Token: 0x17001989 RID: 6537
		// (get) Token: 0x060083F6 RID: 33782 RVA: 0x002BF67C File Offset: 0x002BD87C
		// (set) Token: 0x060083F7 RID: 33783 RVA: 0x002BF6A4 File Offset: 0x002BD8A4
		public unsafe int LoadType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_LoadType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_LoadType)) = value;
			}
		}

		// Token: 0x1700198A RID: 6538
		// (get) Token: 0x060083F8 RID: 33784 RVA: 0x002BF6C8 File Offset: 0x002BD8C8
		// (set) Token: 0x060083F9 RID: 33785 RVA: 0x002BF6F0 File Offset: 0x002BD8F0
		public unsafe int CompressionFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_CompressionFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_CompressionFormat)) = value;
			}
		}

		// Token: 0x1700198B RID: 6539
		// (get) Token: 0x060083FA RID: 33786 RVA: 0x002BF714 File Offset: 0x002BD914
		// (set) Token: 0x060083FB RID: 33787 RVA: 0x002BF73D File Offset: 0x002BD93D
		public unsafe string StrBankSelected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_StrBankSelected);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_StrBankSelected), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700198C RID: 6540
		// (get) Token: 0x060083FC RID: 33788 RVA: 0x002BF764 File Offset: 0x002BD964
		// (set) Token: 0x060083FD RID: 33789 RVA: 0x002BF78C File Offset: 0x002BD98C
		public unsafe bool LiveSF
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_LiveSF);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_LiveSF)) = value;
			}
		}

		// Token: 0x1700198D RID: 6541
		// (get) Token: 0x060083FE RID: 33790 RVA: 0x002BF7B0 File Offset: 0x002BD9B0
		// (set) Token: 0x060083FF RID: 33791 RVA: 0x002BF7E4 File Offset: 0x002BD9E4
		public unsafe Il2CppStructArray<bool> BankSelected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_BankSelected);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_BankSelected), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700198E RID: 6542
		// (get) Token: 0x06008400 RID: 33792 RVA: 0x002BF80C File Offset: 0x002BDA0C
		// (set) Token: 0x06008401 RID: 33793 RVA: 0x002BF840 File Offset: 0x002BDA40
		public unsafe SFData HiSf
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_HiSf);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SFData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_HiSf), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700198F RID: 6543
		// (get) Token: 0x06008402 RID: 33794 RVA: 0x002BF868 File Offset: 0x002BDA68
		// (set) Token: 0x06008403 RID: 33795 RVA: 0x002BF89C File Offset: 0x002BDA9C
		public unsafe Il2CppStructArray<float> SamplesData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_SamplesData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_SamplesData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001990 RID: 6544
		// (get) Token: 0x06008404 RID: 33796 RVA: 0x002BF8C4 File Offset: 0x002BDAC4
		// (set) Token: 0x06008405 RID: 33797 RVA: 0x002BF8F8 File Offset: 0x002BDAF8
		public unsafe Il2CppReferenceArray<ImBank> Banks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_Banks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ImBank>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont.NativeFieldInfoPtr_Banks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04006B47 RID: 27463
		private static readonly IntPtr NativeFieldInfoPtr_SoundFontName;

		// Token: 0x04006B48 RID: 27464
		private static readonly IntPtr NativeFieldInfoPtr_DefaultBankNumber;

		// Token: 0x04006B49 RID: 27465
		private static readonly IntPtr NativeFieldInfoPtr_DrumKitBankNumber;

		// Token: 0x04006B4A RID: 27466
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_Int32_0;

		// Token: 0x04006B4B RID: 27467
		private static readonly IntPtr NativeFieldInfoPtr_LoadType;

		// Token: 0x04006B4C RID: 27468
		private static readonly IntPtr NativeFieldInfoPtr_CompressionFormat;

		// Token: 0x04006B4D RID: 27469
		private static readonly IntPtr NativeFieldInfoPtr_StrBankSelected;

		// Token: 0x04006B4E RID: 27470
		private static readonly IntPtr NativeFieldInfoPtr_LiveSF;

		// Token: 0x04006B4F RID: 27471
		private static readonly IntPtr NativeFieldInfoPtr_BankSelected;

		// Token: 0x04006B50 RID: 27472
		private static readonly IntPtr NativeFieldInfoPtr_HiSf;

		// Token: 0x04006B51 RID: 27473
		private static readonly IntPtr NativeFieldInfoPtr_SamplesData;

		// Token: 0x04006B52 RID: 27474
		private static readonly IntPtr NativeFieldInfoPtr_Banks;

		// Token: 0x04006B53 RID: 27475
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04006B54 RID: 27476
		private static readonly IntPtr NativeMethodInfoPtr_get_IndexInstrumentBank_Public_get_Int32_0;

		// Token: 0x04006B55 RID: 27477
		private static readonly IntPtr NativeMethodInfoPtr_get_IndexDrumBank_Public_get_Int32_0;

		// Token: 0x04006B56 RID: 27478
		private static readonly IntPtr NativeMethodInfoPtr_SelectAllBanks_Public_Void_0;

		// Token: 0x04006B57 RID: 27479
		private static readonly IntPtr NativeMethodInfoPtr_UnSelectAllBanks_Public_Void_0;

		// Token: 0x04006B58 RID: 27480
		private static readonly IntPtr NativeMethodInfoPtr_InverseSelectedBanks_Public_Void_0;

		// Token: 0x04006B59 RID: 27481
		private static readonly IntPtr NativeMethodInfoPtr_FirstBank_Public_Int32_0;

		// Token: 0x04006B5A RID: 27482
		private static readonly IntPtr NativeMethodInfoPtr_LastBank_Public_Int32_0;

		// Token: 0x04006B5B RID: 27483
		private static readonly IntPtr NativeMethodInfoPtr_LoadMPTKSoundFont_Public_Static_ImSoundFont_String_String_0;

		// Token: 0x04006B5C RID: 27484
		private static readonly IntPtr NativeMethodInfoPtr_LoadBanks_Public_Static_Void_ImSoundFont_0;

		// Token: 0x04006B5D RID: 27485
		private static readonly IntPtr NativeMethodInfoPtr_SaveMPTK_Public_Void_String_String_Boolean_0;

		// Token: 0x04006B5E RID: 27486
		private static readonly IntPtr NativeMethodInfoPtr_LoadLiveSF_Public_Static_IEnumerator_1_Single_String_Int32_Int32_Il2CppReferenceArray_1_MidiSynth_Boolean_0;

		// Token: 0x04006B5F RID: 27487
		private static readonly IntPtr NativeMethodInfoPtr_CreateDefaultSoundFont_Public_Static_Void_SFData_Int32_Int32_Il2CppReferenceArray_1_MidiSynth_Boolean_List_1_MidiFilePlayer_0;

		// Token: 0x020002DF RID: 735
		[ObfuscatedName("MidiPlayerTK.ImSoundFont/<LoadLiveSF>d__25")]
		public sealed class _LoadLiveSF_d__25 : Object
		{
			// Token: 0x06008406 RID: 33798 RVA: 0x002BF920 File Offset: 0x002BDB20
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _LoadLiveSF_d__25(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont._LoadLiveSF_d__25.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06008407 RID: 33799 RVA: 0x002BF980 File Offset: 0x002BDB80
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 305444, RefRangeEnd = 305445, XrefRangeStart = 305437, XrefRangeEnd = 305444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont._LoadLiveSF_d__25.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06008408 RID: 33800 RVA: 0x002BF9C4 File Offset: 0x002BDBC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305445, XrefRangeEnd = 305553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont._LoadLiveSF_d__25.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06008409 RID: 33801 RVA: 0x002BFA14 File Offset: 0x002BDC14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305553, XrefRangeEnd = 305556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont._LoadLiveSF_d__25.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700199F RID: 6559
			// (get) Token: 0x0600840A RID: 33802 RVA: 0x002BFA58 File Offset: 0x002BDC58
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont._LoadLiveSF_d__25.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600840B RID: 33803 RVA: 0x002BFAA8 File Offset: 0x002BDCA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305556, XrefRangeEnd = 305562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont._LoadLiveSF_d__25.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170019A0 RID: 6560
			// (get) Token: 0x0600840C RID: 33804 RVA: 0x002BFAEC File Offset: 0x002BDCEC
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305562, XrefRangeEnd = 305565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImSoundFont._LoadLiveSF_d__25.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600840D RID: 33805 RVA: 0x002BFB44 File Offset: 0x002BDD44
			// Note: this type is marked as 'beforefieldinit'.
			static _LoadLiveSF_d__25()
			{
				Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ImSoundFont>.NativeClassPtr, "<LoadLiveSF>d__25");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr);
				ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr, "<>1__state");
				ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr, "<>2__current");
				ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_pathSF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr, "pathSF");
				ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_synths = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr, "synths");
				ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_defaultBank = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr, "defaultBank");
				ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_drumBank = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr, "drumBank");
				ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_restartPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr, "restartPlayer");
				ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr__playerToRestart_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr, "<playerToRestart>5__2");
				ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr, "<>7__wrap2");
				ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr___7__wrap3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr, "<>7__wrap3");
				ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr__synth_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr, "<synth>5__5");
				ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr__req_5__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr, "<req>5__6");
				ImSoundFont._LoadLiveSF_d__25.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr, 100684331);
				ImSoundFont._LoadLiveSF_d__25.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr, 100684332);
				ImSoundFont._LoadLiveSF_d__25.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr, 100684333);
				ImSoundFont._LoadLiveSF_d__25.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr, 100684334);
				ImSoundFont._LoadLiveSF_d__25.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr, 100684335);
				ImSoundFont._LoadLiveSF_d__25.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr, 100684336);
				ImSoundFont._LoadLiveSF_d__25.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImSoundFont._LoadLiveSF_d__25>.NativeClassPtr, 100684337);
			}

			// Token: 0x0600840E RID: 33806 RVA: 0x00003C40 File Offset: 0x00001E40
			public _LoadLiveSF_d__25(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001993 RID: 6547
			// (get) Token: 0x0600840F RID: 33807 RVA: 0x002BFCEC File Offset: 0x002BDEEC
			// (set) Token: 0x06008410 RID: 33808 RVA: 0x002BFD14 File Offset: 0x002BDF14
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17001994 RID: 6548
			// (get) Token: 0x06008411 RID: 33809 RVA: 0x002BFD38 File Offset: 0x002BDF38
			// (set) Token: 0x06008412 RID: 33810 RVA: 0x002BFD60 File Offset: 0x002BDF60
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x17001995 RID: 6549
			// (get) Token: 0x06008413 RID: 33811 RVA: 0x002BFD84 File Offset: 0x002BDF84
			// (set) Token: 0x06008414 RID: 33812 RVA: 0x002BFDAD File Offset: 0x002BDFAD
			public unsafe string pathSF
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_pathSF);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_pathSF), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17001996 RID: 6550
			// (get) Token: 0x06008415 RID: 33813 RVA: 0x002BFDD4 File Offset: 0x002BDFD4
			// (set) Token: 0x06008416 RID: 33814 RVA: 0x002BFE08 File Offset: 0x002BE008
			public unsafe Il2CppReferenceArray<MidiSynth> synths
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_synths);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MidiSynth>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_synths), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001997 RID: 6551
			// (get) Token: 0x06008417 RID: 33815 RVA: 0x002BFE30 File Offset: 0x002BE030
			// (set) Token: 0x06008418 RID: 33816 RVA: 0x002BFE58 File Offset: 0x002BE058
			public unsafe int defaultBank
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_defaultBank);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_defaultBank)) = value;
				}
			}

			// Token: 0x17001998 RID: 6552
			// (get) Token: 0x06008419 RID: 33817 RVA: 0x002BFE7C File Offset: 0x002BE07C
			// (set) Token: 0x0600841A RID: 33818 RVA: 0x002BFEA4 File Offset: 0x002BE0A4
			public unsafe int drumBank
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_drumBank);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_drumBank)) = value;
				}
			}

			// Token: 0x17001999 RID: 6553
			// (get) Token: 0x0600841B RID: 33819 RVA: 0x002BFEC8 File Offset: 0x002BE0C8
			// (set) Token: 0x0600841C RID: 33820 RVA: 0x002BFEF0 File Offset: 0x002BE0F0
			public unsafe bool restartPlayer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_restartPlayer);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr_restartPlayer)) = value;
				}
			}

			// Token: 0x1700199A RID: 6554
			// (get) Token: 0x0600841D RID: 33821 RVA: 0x002BFF14 File Offset: 0x002BE114
			// (set) Token: 0x0600841E RID: 33822 RVA: 0x002BFF48 File Offset: 0x002BE148
			public unsafe List<MidiFilePlayer> _playerToRestart_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr__playerToRestart_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiFilePlayer>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr__playerToRestart_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700199B RID: 6555
			// (get) Token: 0x0600841F RID: 33823 RVA: 0x002BFF70 File Offset: 0x002BE170
			// (set) Token: 0x06008420 RID: 33824 RVA: 0x002BFFA4 File Offset: 0x002BE1A4
			public unsafe Il2CppReferenceArray<MidiSynth> __7__wrap2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr___7__wrap2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MidiSynth>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr___7__wrap2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700199C RID: 6556
			// (get) Token: 0x06008421 RID: 33825 RVA: 0x002BFFCC File Offset: 0x002BE1CC
			// (set) Token: 0x06008422 RID: 33826 RVA: 0x002BFFF4 File Offset: 0x002BE1F4
			public unsafe int __7__wrap3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr___7__wrap3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr___7__wrap3)) = value;
				}
			}

			// Token: 0x1700199D RID: 6557
			// (get) Token: 0x06008423 RID: 33827 RVA: 0x002C0018 File Offset: 0x002BE218
			// (set) Token: 0x06008424 RID: 33828 RVA: 0x002C004C File Offset: 0x002BE24C
			public unsafe MidiSynth _synth_5__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr__synth_5__5);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSynth>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr__synth_5__5), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700199E RID: 6558
			// (get) Token: 0x06008425 RID: 33829 RVA: 0x002C0074 File Offset: 0x002BE274
			// (set) Token: 0x06008426 RID: 33830 RVA: 0x002C00A8 File Offset: 0x002BE2A8
			public unsafe UnityWebRequest _req_5__6
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr__req_5__6);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImSoundFont._LoadLiveSF_d__25.NativeFieldInfoPtr__req_5__6), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04006B60 RID: 27488
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04006B61 RID: 27489
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x04006B62 RID: 27490
			private static readonly IntPtr NativeFieldInfoPtr_pathSF;

			// Token: 0x04006B63 RID: 27491
			private static readonly IntPtr NativeFieldInfoPtr_synths;

			// Token: 0x04006B64 RID: 27492
			private static readonly IntPtr NativeFieldInfoPtr_defaultBank;

			// Token: 0x04006B65 RID: 27493
			private static readonly IntPtr NativeFieldInfoPtr_drumBank;

			// Token: 0x04006B66 RID: 27494
			private static readonly IntPtr NativeFieldInfoPtr_restartPlayer;

			// Token: 0x04006B67 RID: 27495
			private static readonly IntPtr NativeFieldInfoPtr__playerToRestart_5__2;

			// Token: 0x04006B68 RID: 27496
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

			// Token: 0x04006B69 RID: 27497
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap3;

			// Token: 0x04006B6A RID: 27498
			private static readonly IntPtr NativeFieldInfoPtr__synth_5__5;

			// Token: 0x04006B6B RID: 27499
			private static readonly IntPtr NativeFieldInfoPtr__req_5__6;

			// Token: 0x04006B6C RID: 27500
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04006B6D RID: 27501
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04006B6E RID: 27502
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04006B6F RID: 27503
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x04006B70 RID: 27504
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x04006B71 RID: 27505
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04006B72 RID: 27506
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
