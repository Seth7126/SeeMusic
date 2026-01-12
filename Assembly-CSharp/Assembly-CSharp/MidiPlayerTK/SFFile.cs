using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x020002F0 RID: 752
	public class SFFile : Object
	{
		// Token: 0x06008674 RID: 34420 RVA: 0x002CB740 File Offset: 0x002C9940
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 310883, RefRangeEnd = 310884, XrefRangeStart = 310872, XrefRangeEnd = 310883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EscapeConvert(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFFile.NativeMethodInfoPtr_EscapeConvert_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06008675 RID: 34421 RVA: 0x002CB794 File Offset: 0x002C9994
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 310889, RefRangeEnd = 310913, XrefRangeStart = 310884, XrefRangeEnd = 310889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Log(SFFile.LogLevel level, string fmt, Il2CppReferenceArray<Object> list = null)
		{
			if (list == null)
			{
				list = new Il2CppReferenceArray<Object>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref level;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(fmt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFFile.NativeMethodInfoPtr_Log_Public_Static_Void_LogLevel_String_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008676 RID: 34422 RVA: 0x002CB820 File Offset: 0x002C9A20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310913, XrefRangeEnd = 311146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DumpSFToFile(SFData sf, string filename)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sf);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(filename);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFFile.NativeMethodInfoPtr_DumpSFToFile_Public_Static_Void_SFData_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008677 RID: 34423 RVA: 0x002CB884 File Offset: 0x002C9A84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311146, XrefRangeEnd = 311323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Sort(SFData sfdata)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sfdata);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFFile.NativeMethodInfoPtr_Sort_Public_Static_Void_SFData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06008678 RID: 34424 RVA: 0x002CB8D0 File Offset: 0x002C9AD0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SFFile()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SFFile>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFFile.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008679 RID: 34425 RVA: 0x002CB91B File Offset: 0x002C9B1B
		public static void Log(SFFile.LogLevel level, string fmt, params Object[] list)
		{
			SFFile.Log(level, fmt, new Il2CppReferenceArray<Object>(list));
		}

		// Token: 0x0600867A RID: 34426 RVA: 0x002CB934 File Offset: 0x002C9B34
		// Note: this type is marked as 'beforefieldinit'.
		static SFFile()
		{
			Il2CppClassPointerStore<SFFile>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "SFFile");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SFFile>.NativeClassPtr);
			SFFile.NativeFieldInfoPtr_idlist = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "idlist");
			SFFile.NativeFieldInfoPtr_field_Public_Static_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "SFPHDRSIZE");
			SFFile.NativeFieldInfoPtr_field_Public_Static_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "SFBAGSIZE");
			SFFile.NativeFieldInfoPtr_field_Public_Static_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "SFMODSIZE");
			SFFile.NativeFieldInfoPtr_field_Public_Static_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "SFGENSIZE");
			SFFile.NativeFieldInfoPtr_field_Public_Static_Int32_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "SFIHDRSIZE");
			SFFile.NativeFieldInfoPtr_field_Public_Static_Int32_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "SFSHDRSIZE");
			SFFile.NativeFieldInfoPtr_SF_SAMPLETYPE_MONO = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "SF_SAMPLETYPE_MONO");
			SFFile.NativeFieldInfoPtr_SF_SAMPLETYPE_RIGHT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "SF_SAMPLETYPE_RIGHT");
			SFFile.NativeFieldInfoPtr_SF_SAMPLETYPE_LEFT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "SF_SAMPLETYPE_LEFT");
			SFFile.NativeFieldInfoPtr_SF_SAMPLETYPE_LINKED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "SF_SAMPLETYPE_LINKED");
			SFFile.NativeFieldInfoPtr_SF_SAMPLETYPE_ROM = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "SF_SAMPLETYPE_ROM");
			SFFile.NativeFieldInfoPtr_SF_SAMPMODES_LOOP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "SF_SAMPMODES_LOOP");
			SFFile.NativeFieldInfoPtr_SF_SAMPMODES_UNROLL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "SF_SAMPMODES_UNROLL");
			SFFile.NativeFieldInfoPtr_SF_MIN_SAMPLERATE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "SF_MIN_SAMPLERATE");
			SFFile.NativeFieldInfoPtr_SF_MAX_SAMPLERATE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "SF_MAX_SAMPLERATE");
			SFFile.NativeFieldInfoPtr_SF_MIN_SAMPLE_LENGTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "SF_MIN_SAMPLE_LENGTH");
			SFFile.NativeFieldInfoPtr_zero_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "zero_size");
			SFFile.NativeFieldInfoPtr_Verbose = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "Verbose");
			SFFile.NativeMethodInfoPtr_EscapeConvert_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFFile>.NativeClassPtr, 100684677);
			SFFile.NativeMethodInfoPtr_Log_Public_Static_Void_LogLevel_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFFile>.NativeClassPtr, 100684678);
			SFFile.NativeMethodInfoPtr_DumpSFToFile_Public_Static_Void_SFData_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFFile>.NativeClassPtr, 100684679);
			SFFile.NativeMethodInfoPtr_Sort_Public_Static_Void_SFData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFFile>.NativeClassPtr, 100684680);
			SFFile.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFFile>.NativeClassPtr, 100684681);
		}

		// Token: 0x0600867B RID: 34427 RVA: 0x00003C40 File Offset: 0x00001E40
		public SFFile(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001A18 RID: 6680
		// (get) Token: 0x0600867C RID: 34428 RVA: 0x002CBB44 File Offset: 0x002C9D44
		// (set) Token: 0x0600867D RID: 34429 RVA: 0x002CBB6F File Offset: 0x002C9D6F
		public unsafe static Il2CppStringArray idlist
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SFFile.NativeFieldInfoPtr_idlist, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SFFile.NativeFieldInfoPtr_idlist, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001A19 RID: 6681
		// (get) Token: 0x0600867E RID: 34430 RVA: 0x002CBB84 File Offset: 0x002C9D84
		// (set) Token: 0x0600867F RID: 34431 RVA: 0x002CBBA2 File Offset: 0x002C9DA2
		public unsafe static int field_Public_Static_Int32_0
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SFFile.NativeFieldInfoPtr_field_Public_Static_Int32_0, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SFFile.NativeFieldInfoPtr_field_Public_Static_Int32_0, (void*)(&value));
			}
		}

		// Token: 0x17001A1A RID: 6682
		// (get) Token: 0x06008680 RID: 34432 RVA: 0x002CBBB4 File Offset: 0x002C9DB4
		// (set) Token: 0x06008681 RID: 34433 RVA: 0x002CBBD2 File Offset: 0x002C9DD2
		public unsafe static int field_Public_Static_Int32_1
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SFFile.NativeFieldInfoPtr_field_Public_Static_Int32_1, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SFFile.NativeFieldInfoPtr_field_Public_Static_Int32_1, (void*)(&value));
			}
		}

		// Token: 0x17001A1B RID: 6683
		// (get) Token: 0x06008682 RID: 34434 RVA: 0x002CBBE4 File Offset: 0x002C9DE4
		// (set) Token: 0x06008683 RID: 34435 RVA: 0x002CBC02 File Offset: 0x002C9E02
		public unsafe static int field_Public_Static_Int32_2
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SFFile.NativeFieldInfoPtr_field_Public_Static_Int32_2, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SFFile.NativeFieldInfoPtr_field_Public_Static_Int32_2, (void*)(&value));
			}
		}

		// Token: 0x17001A1C RID: 6684
		// (get) Token: 0x06008684 RID: 34436 RVA: 0x002CBC14 File Offset: 0x002C9E14
		// (set) Token: 0x06008685 RID: 34437 RVA: 0x002CBC32 File Offset: 0x002C9E32
		public unsafe static int field_Public_Static_Int32_3
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SFFile.NativeFieldInfoPtr_field_Public_Static_Int32_3, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SFFile.NativeFieldInfoPtr_field_Public_Static_Int32_3, (void*)(&value));
			}
		}

		// Token: 0x17001A1D RID: 6685
		// (get) Token: 0x06008686 RID: 34438 RVA: 0x002CBC44 File Offset: 0x002C9E44
		// (set) Token: 0x06008687 RID: 34439 RVA: 0x002CBC62 File Offset: 0x002C9E62
		public unsafe static int field_Public_Static_Int32_4
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SFFile.NativeFieldInfoPtr_field_Public_Static_Int32_4, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SFFile.NativeFieldInfoPtr_field_Public_Static_Int32_4, (void*)(&value));
			}
		}

		// Token: 0x17001A1E RID: 6686
		// (get) Token: 0x06008688 RID: 34440 RVA: 0x002CBC74 File Offset: 0x002C9E74
		// (set) Token: 0x06008689 RID: 34441 RVA: 0x002CBC92 File Offset: 0x002C9E92
		public unsafe static int field_Public_Static_Int32_5
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SFFile.NativeFieldInfoPtr_field_Public_Static_Int32_5, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SFFile.NativeFieldInfoPtr_field_Public_Static_Int32_5, (void*)(&value));
			}
		}

		// Token: 0x17001A1F RID: 6687
		// (get) Token: 0x0600868A RID: 34442 RVA: 0x002CBCA4 File Offset: 0x002C9EA4
		// (set) Token: 0x0600868B RID: 34443 RVA: 0x002CBCC2 File Offset: 0x002C9EC2
		public unsafe static int SF_SAMPLETYPE_MONO
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SFFile.NativeFieldInfoPtr_SF_SAMPLETYPE_MONO, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SFFile.NativeFieldInfoPtr_SF_SAMPLETYPE_MONO, (void*)(&value));
			}
		}

		// Token: 0x17001A20 RID: 6688
		// (get) Token: 0x0600868C RID: 34444 RVA: 0x002CBCD4 File Offset: 0x002C9ED4
		// (set) Token: 0x0600868D RID: 34445 RVA: 0x002CBCF2 File Offset: 0x002C9EF2
		public unsafe static int SF_SAMPLETYPE_RIGHT
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SFFile.NativeFieldInfoPtr_SF_SAMPLETYPE_RIGHT, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SFFile.NativeFieldInfoPtr_SF_SAMPLETYPE_RIGHT, (void*)(&value));
			}
		}

		// Token: 0x17001A21 RID: 6689
		// (get) Token: 0x0600868E RID: 34446 RVA: 0x002CBD04 File Offset: 0x002C9F04
		// (set) Token: 0x0600868F RID: 34447 RVA: 0x002CBD22 File Offset: 0x002C9F22
		public unsafe static int SF_SAMPLETYPE_LEFT
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SFFile.NativeFieldInfoPtr_SF_SAMPLETYPE_LEFT, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SFFile.NativeFieldInfoPtr_SF_SAMPLETYPE_LEFT, (void*)(&value));
			}
		}

		// Token: 0x17001A22 RID: 6690
		// (get) Token: 0x06008690 RID: 34448 RVA: 0x002CBD34 File Offset: 0x002C9F34
		// (set) Token: 0x06008691 RID: 34449 RVA: 0x002CBD52 File Offset: 0x002C9F52
		public unsafe static int SF_SAMPLETYPE_LINKED
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SFFile.NativeFieldInfoPtr_SF_SAMPLETYPE_LINKED, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SFFile.NativeFieldInfoPtr_SF_SAMPLETYPE_LINKED, (void*)(&value));
			}
		}

		// Token: 0x17001A23 RID: 6691
		// (get) Token: 0x06008692 RID: 34450 RVA: 0x002CBD64 File Offset: 0x002C9F64
		// (set) Token: 0x06008693 RID: 34451 RVA: 0x002CBD82 File Offset: 0x002C9F82
		public unsafe static int SF_SAMPLETYPE_ROM
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SFFile.NativeFieldInfoPtr_SF_SAMPLETYPE_ROM, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SFFile.NativeFieldInfoPtr_SF_SAMPLETYPE_ROM, (void*)(&value));
			}
		}

		// Token: 0x17001A24 RID: 6692
		// (get) Token: 0x06008694 RID: 34452 RVA: 0x002CBD94 File Offset: 0x002C9F94
		// (set) Token: 0x06008695 RID: 34453 RVA: 0x002CBDB2 File Offset: 0x002C9FB2
		public unsafe static int SF_SAMPMODES_LOOP
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SFFile.NativeFieldInfoPtr_SF_SAMPMODES_LOOP, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SFFile.NativeFieldInfoPtr_SF_SAMPMODES_LOOP, (void*)(&value));
			}
		}

		// Token: 0x17001A25 RID: 6693
		// (get) Token: 0x06008696 RID: 34454 RVA: 0x002CBDC4 File Offset: 0x002C9FC4
		// (set) Token: 0x06008697 RID: 34455 RVA: 0x002CBDE2 File Offset: 0x002C9FE2
		public unsafe static int SF_SAMPMODES_UNROLL
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SFFile.NativeFieldInfoPtr_SF_SAMPMODES_UNROLL, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SFFile.NativeFieldInfoPtr_SF_SAMPMODES_UNROLL, (void*)(&value));
			}
		}

		// Token: 0x17001A26 RID: 6694
		// (get) Token: 0x06008698 RID: 34456 RVA: 0x002CBDF4 File Offset: 0x002C9FF4
		// (set) Token: 0x06008699 RID: 34457 RVA: 0x002CBE12 File Offset: 0x002CA012
		public unsafe static int SF_MIN_SAMPLERATE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SFFile.NativeFieldInfoPtr_SF_MIN_SAMPLERATE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SFFile.NativeFieldInfoPtr_SF_MIN_SAMPLERATE, (void*)(&value));
			}
		}

		// Token: 0x17001A27 RID: 6695
		// (get) Token: 0x0600869A RID: 34458 RVA: 0x002CBE24 File Offset: 0x002CA024
		// (set) Token: 0x0600869B RID: 34459 RVA: 0x002CBE42 File Offset: 0x002CA042
		public unsafe static int SF_MAX_SAMPLERATE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SFFile.NativeFieldInfoPtr_SF_MAX_SAMPLERATE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SFFile.NativeFieldInfoPtr_SF_MAX_SAMPLERATE, (void*)(&value));
			}
		}

		// Token: 0x17001A28 RID: 6696
		// (get) Token: 0x0600869C RID: 34460 RVA: 0x002CBE54 File Offset: 0x002CA054
		// (set) Token: 0x0600869D RID: 34461 RVA: 0x002CBE72 File Offset: 0x002CA072
		public unsafe static int SF_MIN_SAMPLE_LENGTH
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SFFile.NativeFieldInfoPtr_SF_MIN_SAMPLE_LENGTH, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SFFile.NativeFieldInfoPtr_SF_MIN_SAMPLE_LENGTH, (void*)(&value));
			}
		}

		// Token: 0x17001A29 RID: 6697
		// (get) Token: 0x0600869E RID: 34462 RVA: 0x002CBE84 File Offset: 0x002CA084
		// (set) Token: 0x0600869F RID: 34463 RVA: 0x002CBEA2 File Offset: 0x002CA0A2
		public unsafe static int zero_size
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SFFile.NativeFieldInfoPtr_zero_size, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SFFile.NativeFieldInfoPtr_zero_size, (void*)(&value));
			}
		}

		// Token: 0x17001A2A RID: 6698
		// (get) Token: 0x060086A0 RID: 34464 RVA: 0x002CBEB4 File Offset: 0x002CA0B4
		// (set) Token: 0x060086A1 RID: 34465 RVA: 0x002CBED2 File Offset: 0x002CA0D2
		public unsafe static bool Verbose
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(SFFile.NativeFieldInfoPtr_Verbose, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SFFile.NativeFieldInfoPtr_Verbose, (void*)(&value));
			}
		}

		// Token: 0x04006D41 RID: 27969
		private static readonly IntPtr NativeFieldInfoPtr_idlist;

		// Token: 0x04006D42 RID: 27970
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_Int32_0;

		// Token: 0x04006D43 RID: 27971
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_Int32_1;

		// Token: 0x04006D44 RID: 27972
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_Int32_2;

		// Token: 0x04006D45 RID: 27973
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_Int32_3;

		// Token: 0x04006D46 RID: 27974
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_Int32_4;

		// Token: 0x04006D47 RID: 27975
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_Int32_5;

		// Token: 0x04006D48 RID: 27976
		private static readonly IntPtr NativeFieldInfoPtr_SF_SAMPLETYPE_MONO;

		// Token: 0x04006D49 RID: 27977
		private static readonly IntPtr NativeFieldInfoPtr_SF_SAMPLETYPE_RIGHT;

		// Token: 0x04006D4A RID: 27978
		private static readonly IntPtr NativeFieldInfoPtr_SF_SAMPLETYPE_LEFT;

		// Token: 0x04006D4B RID: 27979
		private static readonly IntPtr NativeFieldInfoPtr_SF_SAMPLETYPE_LINKED;

		// Token: 0x04006D4C RID: 27980
		private static readonly IntPtr NativeFieldInfoPtr_SF_SAMPLETYPE_ROM;

		// Token: 0x04006D4D RID: 27981
		private static readonly IntPtr NativeFieldInfoPtr_SF_SAMPMODES_LOOP;

		// Token: 0x04006D4E RID: 27982
		private static readonly IntPtr NativeFieldInfoPtr_SF_SAMPMODES_UNROLL;

		// Token: 0x04006D4F RID: 27983
		private static readonly IntPtr NativeFieldInfoPtr_SF_MIN_SAMPLERATE;

		// Token: 0x04006D50 RID: 27984
		private static readonly IntPtr NativeFieldInfoPtr_SF_MAX_SAMPLERATE;

		// Token: 0x04006D51 RID: 27985
		private static readonly IntPtr NativeFieldInfoPtr_SF_MIN_SAMPLE_LENGTH;

		// Token: 0x04006D52 RID: 27986
		private static readonly IntPtr NativeFieldInfoPtr_zero_size;

		// Token: 0x04006D53 RID: 27987
		private static readonly IntPtr NativeFieldInfoPtr_Verbose;

		// Token: 0x04006D54 RID: 27988
		private static readonly IntPtr NativeMethodInfoPtr_EscapeConvert_Public_Static_String_String_0;

		// Token: 0x04006D55 RID: 27989
		private static readonly IntPtr NativeMethodInfoPtr_Log_Public_Static_Void_LogLevel_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04006D56 RID: 27990
		private static readonly IntPtr NativeMethodInfoPtr_DumpSFToFile_Public_Static_Void_SFData_String_0;

		// Token: 0x04006D57 RID: 27991
		private static readonly IntPtr NativeMethodInfoPtr_Sort_Public_Static_Void_SFData_0;

		// Token: 0x04006D58 RID: 27992
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020002F1 RID: 753
		public enum LogLevel
		{
			// Token: 0x04006D5A RID: 27994
			Panic,
			// Token: 0x04006D5B RID: 27995
			Error,
			// Token: 0x04006D5C RID: 27996
			Warn,
			// Token: 0x04006D5D RID: 27997
			Info,
			// Token: 0x04006D5E RID: 27998
			Debug
		}

		// Token: 0x020002F2 RID: 754
		public enum SfSource
		{
			// Token: 0x04006D60 RID: 28000
			SF2,
			// Token: 0x04006D61 RID: 28001
			EnumValue1
		}

		// Token: 0x020002F3 RID: 755
		[ObfuscatedName("MidiPlayerTK.SFFile/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique : Object
		{
			// Token: 0x060086A2 RID: 34466 RVA: 0x002CBEE4 File Offset: 0x002CA0E4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SFFile.ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFFile.ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060086A3 RID: 34467 RVA: 0x002CBF30 File Offset: 0x002CA130
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310871, XrefRangeEnd = 310872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _Sort_b__24_0(HiPreset sp1, HiPreset sp2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sp1);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sp2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFFile.ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique.NativeMethodInfoPtr__Sort_b__24_0_Internal_Int32_HiPreset_HiPreset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060086A4 RID: 34468 RVA: 0x002CBFB0 File Offset: 0x002CA1B0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique()
			{
				Il2CppClassPointerStore<SFFile.ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SFFile>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SFFile.ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique>.NativeClassPtr);
				SFFile.ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile.ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique>.NativeClassPtr, "<>9");
				SFFile.ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique.NativeFieldInfoPtr___9__24_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFFile.ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique>.NativeClassPtr, "<>9__24_0");
				SFFile.ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFFile.ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique>.NativeClassPtr, 100684684);
				SFFile.ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique.NativeMethodInfoPtr__Sort_b__24_0_Internal_Int32_HiPreset_HiPreset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFFile.ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique>.NativeClassPtr, 100684685);
			}

			// Token: 0x060086A5 RID: 34469 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001A2B RID: 6699
			// (get) Token: 0x060086A6 RID: 34470 RVA: 0x002CC02C File Offset: 0x002CA22C
			// (set) Token: 0x060086A7 RID: 34471 RVA: 0x002CC057 File Offset: 0x002CA257
			public unsafe static SFFile.ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SFFile.ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SFFile.ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SFFile.ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001A2C RID: 6700
			// (get) Token: 0x060086A8 RID: 34472 RVA: 0x002CC06C File Offset: 0x002CA26C
			// (set) Token: 0x060086A9 RID: 34473 RVA: 0x002CC097 File Offset: 0x002CA297
			public unsafe static Comparison<HiPreset> __9__24_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SFFile.ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique.NativeFieldInfoPtr___9__24_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<HiPreset>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SFFile.ObjectCompilerGeneratedNPrivateSealedObCo1HiUnique.NativeFieldInfoPtr___9__24_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04006D62 RID: 28002
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04006D63 RID: 28003
			private static readonly IntPtr NativeFieldInfoPtr___9__24_0;

			// Token: 0x04006D64 RID: 28004
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04006D65 RID: 28005
			private static readonly IntPtr NativeMethodInfoPtr__Sort_b__24_0_Internal_Int32_HiPreset_HiPreset_0;
		}
	}
}
