using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x0200046E RID: 1134
	public class mptk_channel : Object
	{
		// Token: 0x0600CFFC RID: 53244 RVA: 0x0044C7F0 File Offset: 0x0044A9F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 490967, RefRangeEnd = 490968, XrefRangeStart = 490966, XrefRangeEnd = 490967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe mptk_channel(MidiSynth psynth, int pchanum)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<mptk_channel>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(psynth);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pchanum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(mptk_channel.NativeMethodInfoPtr__ctor_Public_Void_MidiSynth_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600CFFD RID: 53245 RVA: 0x0044C868 File Offset: 0x0044AA68
		// Note: this type is marked as 'beforefieldinit'.
		static mptk_channel()
		{
			Il2CppClassPointerStore<mptk_channel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "mptk_channel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<mptk_channel>.NativeClassPtr);
			mptk_channel.NativeFieldInfoPtr_enabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<mptk_channel>.NativeClassPtr, "enabled");
			mptk_channel.NativeFieldInfoPtr_volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<mptk_channel>.NativeClassPtr, "volume");
			mptk_channel.NativeFieldInfoPtr_forcedPreset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<mptk_channel>.NativeClassPtr, "forcedPreset");
			mptk_channel.NativeFieldInfoPtr_forcedBank = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<mptk_channel>.NativeClassPtr, "forcedBank");
			mptk_channel.NativeFieldInfoPtr_lastPreset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<mptk_channel>.NativeClassPtr, "lastPreset");
			mptk_channel.NativeFieldInfoPtr_lastBank = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<mptk_channel>.NativeClassPtr, "lastBank");
			mptk_channel.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<mptk_channel>.NativeClassPtr, "count");
			mptk_channel.NativeMethodInfoPtr__ctor_Public_Void_MidiSynth_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<mptk_channel>.NativeClassPtr, 100696165);
		}

		// Token: 0x0600CFFE RID: 53246 RVA: 0x00003C40 File Offset: 0x00001E40
		public mptk_channel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17002837 RID: 10295
		// (get) Token: 0x0600CFFF RID: 53247 RVA: 0x0044C938 File Offset: 0x0044AB38
		// (set) Token: 0x0600D000 RID: 53248 RVA: 0x0044C960 File Offset: 0x0044AB60
		public unsafe bool enabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(mptk_channel.NativeFieldInfoPtr_enabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(mptk_channel.NativeFieldInfoPtr_enabled)) = value;
			}
		}

		// Token: 0x17002838 RID: 10296
		// (get) Token: 0x0600D001 RID: 53249 RVA: 0x0044C984 File Offset: 0x0044AB84
		// (set) Token: 0x0600D002 RID: 53250 RVA: 0x0044C9AC File Offset: 0x0044ABAC
		public unsafe float volume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(mptk_channel.NativeFieldInfoPtr_volume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(mptk_channel.NativeFieldInfoPtr_volume)) = value;
			}
		}

		// Token: 0x17002839 RID: 10297
		// (get) Token: 0x0600D003 RID: 53251 RVA: 0x0044C9D0 File Offset: 0x0044ABD0
		// (set) Token: 0x0600D004 RID: 53252 RVA: 0x0044C9F8 File Offset: 0x0044ABF8
		public unsafe int forcedPreset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(mptk_channel.NativeFieldInfoPtr_forcedPreset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(mptk_channel.NativeFieldInfoPtr_forcedPreset)) = value;
			}
		}

		// Token: 0x1700283A RID: 10298
		// (get) Token: 0x0600D005 RID: 53253 RVA: 0x0044CA1C File Offset: 0x0044AC1C
		// (set) Token: 0x0600D006 RID: 53254 RVA: 0x0044CA44 File Offset: 0x0044AC44
		public unsafe int forcedBank
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(mptk_channel.NativeFieldInfoPtr_forcedBank);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(mptk_channel.NativeFieldInfoPtr_forcedBank)) = value;
			}
		}

		// Token: 0x1700283B RID: 10299
		// (get) Token: 0x0600D007 RID: 53255 RVA: 0x0044CA68 File Offset: 0x0044AC68
		// (set) Token: 0x0600D008 RID: 53256 RVA: 0x0044CA90 File Offset: 0x0044AC90
		public unsafe int lastPreset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(mptk_channel.NativeFieldInfoPtr_lastPreset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(mptk_channel.NativeFieldInfoPtr_lastPreset)) = value;
			}
		}

		// Token: 0x1700283C RID: 10300
		// (get) Token: 0x0600D009 RID: 53257 RVA: 0x0044CAB4 File Offset: 0x0044ACB4
		// (set) Token: 0x0600D00A RID: 53258 RVA: 0x0044CADC File Offset: 0x0044ACDC
		public unsafe int lastBank
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(mptk_channel.NativeFieldInfoPtr_lastBank);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(mptk_channel.NativeFieldInfoPtr_lastBank)) = value;
			}
		}

		// Token: 0x1700283D RID: 10301
		// (get) Token: 0x0600D00B RID: 53259 RVA: 0x0044CB00 File Offset: 0x0044AD00
		// (set) Token: 0x0600D00C RID: 53260 RVA: 0x0044CB28 File Offset: 0x0044AD28
		public unsafe int count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(mptk_channel.NativeFieldInfoPtr_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(mptk_channel.NativeFieldInfoPtr_count)) = value;
			}
		}

		// Token: 0x0400A880 RID: 43136
		private static readonly IntPtr NativeFieldInfoPtr_enabled;

		// Token: 0x0400A881 RID: 43137
		private static readonly IntPtr NativeFieldInfoPtr_volume;

		// Token: 0x0400A882 RID: 43138
		private static readonly IntPtr NativeFieldInfoPtr_forcedPreset;

		// Token: 0x0400A883 RID: 43139
		private static readonly IntPtr NativeFieldInfoPtr_forcedBank;

		// Token: 0x0400A884 RID: 43140
		private static readonly IntPtr NativeFieldInfoPtr_lastPreset;

		// Token: 0x0400A885 RID: 43141
		private static readonly IntPtr NativeFieldInfoPtr_lastBank;

		// Token: 0x0400A886 RID: 43142
		private static readonly IntPtr NativeFieldInfoPtr_count;

		// Token: 0x0400A887 RID: 43143
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MidiSynth_Int32_0;
	}
}
