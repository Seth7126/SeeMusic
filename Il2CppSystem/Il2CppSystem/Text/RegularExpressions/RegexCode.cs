using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Text.RegularExpressions
{
	// Token: 0x020000EF RID: 239
	public sealed class RegexCode : Object
	{
		// Token: 0x06000B5D RID: 2909 RVA: 0x0003B9B0 File Offset: 0x00039BB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 575315, RefRangeEnd = 575316, XrefRangeStart = 575306, XrefRangeEnd = 575315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexCode(Il2CppStructArray<int> codes, List<string> stringlist, int trackcount, Hashtable caps, int capsize, RegexBoyerMoore bmPrefix, Nullable<RegexPrefix> fcPrefix, int anchors, bool rightToLeft)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexCode>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(codes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stringlist);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trackcount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(caps);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capsize;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bmPrefix);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(fcPrefix));
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anchors;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightToLeft;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCode.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_List_1_String_Int32_Hashtable_Int32_RegexBoyerMoore_Nullable_1_RegexPrefix_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x0003BAC4 File Offset: 0x00039CC4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 575316, RefRangeEnd = 575323, XrefRangeStart = 575316, XrefRangeEnd = 575316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool OpcodeBacktracks(int Op)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref Op;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCode.NativeMethodInfoPtr_OpcodeBacktracks_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x0003BB18 File Offset: 0x00039D18
		// Note: this type is marked as 'beforefieldinit'.
		static RegexCode()
		{
			Il2CppClassPointerStore<RegexCode>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Text.RegularExpressions", "RegexCode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegexCode>.NativeClassPtr);
			RegexCode.NativeFieldInfoPtr_Onerep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Onerep");
			RegexCode.NativeFieldInfoPtr_Notonerep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Notonerep");
			RegexCode.NativeFieldInfoPtr_Setrep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Setrep");
			RegexCode.NativeFieldInfoPtr_Oneloop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Oneloop");
			RegexCode.NativeFieldInfoPtr_Notoneloop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Notoneloop");
			RegexCode.NativeFieldInfoPtr_Setloop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Setloop");
			RegexCode.NativeFieldInfoPtr_Onelazy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Onelazy");
			RegexCode.NativeFieldInfoPtr_Notonelazy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Notonelazy");
			RegexCode.NativeFieldInfoPtr_Setlazy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Setlazy");
			RegexCode.NativeFieldInfoPtr_One = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "One");
			RegexCode.NativeFieldInfoPtr_Notone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Notone");
			RegexCode.NativeFieldInfoPtr_Set = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Set");
			RegexCode.NativeFieldInfoPtr_Multi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Multi");
			RegexCode.NativeFieldInfoPtr_Ref = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Ref");
			RegexCode.NativeFieldInfoPtr_Bol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Bol");
			RegexCode.NativeFieldInfoPtr_Eol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Eol");
			RegexCode.NativeFieldInfoPtr_Boundary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Boundary");
			RegexCode.NativeFieldInfoPtr_Nonboundary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Nonboundary");
			RegexCode.NativeFieldInfoPtr_Beginning = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Beginning");
			RegexCode.NativeFieldInfoPtr_Start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Start");
			RegexCode.NativeFieldInfoPtr_EndZ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "EndZ");
			RegexCode.NativeFieldInfoPtr_End = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "End");
			RegexCode.NativeFieldInfoPtr_Nothing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Nothing");
			RegexCode.NativeFieldInfoPtr_Lazybranch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Lazybranch");
			RegexCode.NativeFieldInfoPtr_Branchmark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Branchmark");
			RegexCode.NativeFieldInfoPtr_Lazybranchmark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Lazybranchmark");
			RegexCode.NativeFieldInfoPtr_Nullcount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Nullcount");
			RegexCode.NativeFieldInfoPtr_Setcount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Setcount");
			RegexCode.NativeFieldInfoPtr_Branchcount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Branchcount");
			RegexCode.NativeFieldInfoPtr_Lazybranchcount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Lazybranchcount");
			RegexCode.NativeFieldInfoPtr_Nullmark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Nullmark");
			RegexCode.NativeFieldInfoPtr_Setmark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Setmark");
			RegexCode.NativeFieldInfoPtr_Capturemark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Capturemark");
			RegexCode.NativeFieldInfoPtr_Getmark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Getmark");
			RegexCode.NativeFieldInfoPtr_Setjump = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Setjump");
			RegexCode.NativeFieldInfoPtr_Backjump = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Backjump");
			RegexCode.NativeFieldInfoPtr_Forejump = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Forejump");
			RegexCode.NativeFieldInfoPtr_Testref = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Testref");
			RegexCode.NativeFieldInfoPtr_Goto = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Goto");
			RegexCode.NativeFieldInfoPtr_Prune = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Prune");
			RegexCode.NativeFieldInfoPtr_Stop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Stop");
			RegexCode.NativeFieldInfoPtr_ECMABoundary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "ECMABoundary");
			RegexCode.NativeFieldInfoPtr_NonECMABoundary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "NonECMABoundary");
			RegexCode.NativeFieldInfoPtr_Mask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Mask");
			RegexCode.NativeFieldInfoPtr_Rtl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Rtl");
			RegexCode.NativeFieldInfoPtr_Back = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Back");
			RegexCode.NativeFieldInfoPtr_Back2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Back2");
			RegexCode.NativeFieldInfoPtr_Ci = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Ci");
			RegexCode.NativeFieldInfoPtr_Codes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Codes");
			RegexCode.NativeFieldInfoPtr_Strings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Strings");
			RegexCode.NativeFieldInfoPtr_TrackCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "TrackCount");
			RegexCode.NativeFieldInfoPtr_Caps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Caps");
			RegexCode.NativeFieldInfoPtr_CapSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "CapSize");
			RegexCode.NativeFieldInfoPtr_FCPrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "FCPrefix");
			RegexCode.NativeFieldInfoPtr_BMPrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "BMPrefix");
			RegexCode.NativeFieldInfoPtr_Anchors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "Anchors");
			RegexCode.NativeFieldInfoPtr_RightToLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, "RightToLeft");
			RegexCode.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_List_1_String_Int32_Hashtable_Int32_RegexBoyerMoore_Nullable_1_RegexPrefix_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, 100664689);
			RegexCode.NativeMethodInfoPtr_OpcodeBacktracks_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCode>.NativeClassPtr, 100664690);
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x0000257C File Offset: 0x0000077C
		public RegexCode(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000B61 RID: 2913 RVA: 0x0003BFE4 File Offset: 0x0003A1E4
		// (set) Token: 0x06000B62 RID: 2914 RVA: 0x0003C002 File Offset: 0x0003A202
		public unsafe static int Onerep
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Onerep, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Onerep, (void*)(&value));
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000B63 RID: 2915 RVA: 0x0003C014 File Offset: 0x0003A214
		// (set) Token: 0x06000B64 RID: 2916 RVA: 0x0003C032 File Offset: 0x0003A232
		public unsafe static int Notonerep
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Notonerep, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Notonerep, (void*)(&value));
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000B65 RID: 2917 RVA: 0x0003C044 File Offset: 0x0003A244
		// (set) Token: 0x06000B66 RID: 2918 RVA: 0x0003C062 File Offset: 0x0003A262
		public unsafe static int Setrep
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Setrep, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Setrep, (void*)(&value));
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000B67 RID: 2919 RVA: 0x0003C074 File Offset: 0x0003A274
		// (set) Token: 0x06000B68 RID: 2920 RVA: 0x0003C092 File Offset: 0x0003A292
		public unsafe static int Oneloop
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Oneloop, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Oneloop, (void*)(&value));
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000B69 RID: 2921 RVA: 0x0003C0A4 File Offset: 0x0003A2A4
		// (set) Token: 0x06000B6A RID: 2922 RVA: 0x0003C0C2 File Offset: 0x0003A2C2
		public unsafe static int Notoneloop
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Notoneloop, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Notoneloop, (void*)(&value));
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000B6B RID: 2923 RVA: 0x0003C0D4 File Offset: 0x0003A2D4
		// (set) Token: 0x06000B6C RID: 2924 RVA: 0x0003C0F2 File Offset: 0x0003A2F2
		public unsafe static int Setloop
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Setloop, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Setloop, (void*)(&value));
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000B6D RID: 2925 RVA: 0x0003C104 File Offset: 0x0003A304
		// (set) Token: 0x06000B6E RID: 2926 RVA: 0x0003C122 File Offset: 0x0003A322
		public unsafe static int Onelazy
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Onelazy, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Onelazy, (void*)(&value));
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000B6F RID: 2927 RVA: 0x0003C134 File Offset: 0x0003A334
		// (set) Token: 0x06000B70 RID: 2928 RVA: 0x0003C152 File Offset: 0x0003A352
		public unsafe static int Notonelazy
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Notonelazy, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Notonelazy, (void*)(&value));
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000B71 RID: 2929 RVA: 0x0003C164 File Offset: 0x0003A364
		// (set) Token: 0x06000B72 RID: 2930 RVA: 0x0003C182 File Offset: 0x0003A382
		public unsafe static int Setlazy
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Setlazy, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Setlazy, (void*)(&value));
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000B73 RID: 2931 RVA: 0x0003C194 File Offset: 0x0003A394
		// (set) Token: 0x06000B74 RID: 2932 RVA: 0x0003C1B2 File Offset: 0x0003A3B2
		public unsafe static int One
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_One, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_One, (void*)(&value));
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x0003C1C4 File Offset: 0x0003A3C4
		// (set) Token: 0x06000B76 RID: 2934 RVA: 0x0003C1E2 File Offset: 0x0003A3E2
		public unsafe static int Notone
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Notone, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Notone, (void*)(&value));
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000B77 RID: 2935 RVA: 0x0003C1F4 File Offset: 0x0003A3F4
		// (set) Token: 0x06000B78 RID: 2936 RVA: 0x0003C212 File Offset: 0x0003A412
		public unsafe static int Set
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Set, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Set, (void*)(&value));
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000B79 RID: 2937 RVA: 0x0003C224 File Offset: 0x0003A424
		// (set) Token: 0x06000B7A RID: 2938 RVA: 0x0003C242 File Offset: 0x0003A442
		public unsafe static int Multi
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Multi, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Multi, (void*)(&value));
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000B7B RID: 2939 RVA: 0x0003C254 File Offset: 0x0003A454
		// (set) Token: 0x06000B7C RID: 2940 RVA: 0x0003C272 File Offset: 0x0003A472
		public unsafe static int Ref
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Ref, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Ref, (void*)(&value));
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000B7D RID: 2941 RVA: 0x0003C284 File Offset: 0x0003A484
		// (set) Token: 0x06000B7E RID: 2942 RVA: 0x0003C2A2 File Offset: 0x0003A4A2
		public unsafe static int Bol
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Bol, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Bol, (void*)(&value));
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000B7F RID: 2943 RVA: 0x0003C2B4 File Offset: 0x0003A4B4
		// (set) Token: 0x06000B80 RID: 2944 RVA: 0x0003C2D2 File Offset: 0x0003A4D2
		public unsafe static int Eol
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Eol, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Eol, (void*)(&value));
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x0003C2E4 File Offset: 0x0003A4E4
		// (set) Token: 0x06000B82 RID: 2946 RVA: 0x0003C302 File Offset: 0x0003A502
		public unsafe static int Boundary
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Boundary, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Boundary, (void*)(&value));
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000B83 RID: 2947 RVA: 0x0003C314 File Offset: 0x0003A514
		// (set) Token: 0x06000B84 RID: 2948 RVA: 0x0003C332 File Offset: 0x0003A532
		public unsafe static int Nonboundary
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Nonboundary, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Nonboundary, (void*)(&value));
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x0003C344 File Offset: 0x0003A544
		// (set) Token: 0x06000B86 RID: 2950 RVA: 0x0003C362 File Offset: 0x0003A562
		public unsafe static int Beginning
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Beginning, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Beginning, (void*)(&value));
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x0003C374 File Offset: 0x0003A574
		// (set) Token: 0x06000B88 RID: 2952 RVA: 0x0003C392 File Offset: 0x0003A592
		public unsafe static int Start
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Start, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Start, (void*)(&value));
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000B89 RID: 2953 RVA: 0x0003C3A4 File Offset: 0x0003A5A4
		// (set) Token: 0x06000B8A RID: 2954 RVA: 0x0003C3C2 File Offset: 0x0003A5C2
		public unsafe static int EndZ
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_EndZ, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_EndZ, (void*)(&value));
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000B8B RID: 2955 RVA: 0x0003C3D4 File Offset: 0x0003A5D4
		// (set) Token: 0x06000B8C RID: 2956 RVA: 0x0003C3F2 File Offset: 0x0003A5F2
		public unsafe static int End
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_End, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_End, (void*)(&value));
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000B8D RID: 2957 RVA: 0x0003C404 File Offset: 0x0003A604
		// (set) Token: 0x06000B8E RID: 2958 RVA: 0x0003C422 File Offset: 0x0003A622
		public unsafe static int Nothing
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Nothing, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Nothing, (void*)(&value));
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x0003C434 File Offset: 0x0003A634
		// (set) Token: 0x06000B90 RID: 2960 RVA: 0x0003C452 File Offset: 0x0003A652
		public unsafe static int Lazybranch
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Lazybranch, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Lazybranch, (void*)(&value));
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000B91 RID: 2961 RVA: 0x0003C464 File Offset: 0x0003A664
		// (set) Token: 0x06000B92 RID: 2962 RVA: 0x0003C482 File Offset: 0x0003A682
		public unsafe static int Branchmark
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Branchmark, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Branchmark, (void*)(&value));
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000B93 RID: 2963 RVA: 0x0003C494 File Offset: 0x0003A694
		// (set) Token: 0x06000B94 RID: 2964 RVA: 0x0003C4B2 File Offset: 0x0003A6B2
		public unsafe static int Lazybranchmark
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Lazybranchmark, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Lazybranchmark, (void*)(&value));
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000B95 RID: 2965 RVA: 0x0003C4C4 File Offset: 0x0003A6C4
		// (set) Token: 0x06000B96 RID: 2966 RVA: 0x0003C4E2 File Offset: 0x0003A6E2
		public unsafe static int Nullcount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Nullcount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Nullcount, (void*)(&value));
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000B97 RID: 2967 RVA: 0x0003C4F4 File Offset: 0x0003A6F4
		// (set) Token: 0x06000B98 RID: 2968 RVA: 0x0003C512 File Offset: 0x0003A712
		public unsafe static int Setcount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Setcount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Setcount, (void*)(&value));
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000B99 RID: 2969 RVA: 0x0003C524 File Offset: 0x0003A724
		// (set) Token: 0x06000B9A RID: 2970 RVA: 0x0003C542 File Offset: 0x0003A742
		public unsafe static int Branchcount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Branchcount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Branchcount, (void*)(&value));
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000B9B RID: 2971 RVA: 0x0003C554 File Offset: 0x0003A754
		// (set) Token: 0x06000B9C RID: 2972 RVA: 0x0003C572 File Offset: 0x0003A772
		public unsafe static int Lazybranchcount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Lazybranchcount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Lazybranchcount, (void*)(&value));
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x0003C584 File Offset: 0x0003A784
		// (set) Token: 0x06000B9E RID: 2974 RVA: 0x0003C5A2 File Offset: 0x0003A7A2
		public unsafe static int Nullmark
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Nullmark, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Nullmark, (void*)(&value));
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000B9F RID: 2975 RVA: 0x0003C5B4 File Offset: 0x0003A7B4
		// (set) Token: 0x06000BA0 RID: 2976 RVA: 0x0003C5D2 File Offset: 0x0003A7D2
		public unsafe static int Setmark
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Setmark, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Setmark, (void*)(&value));
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000BA1 RID: 2977 RVA: 0x0003C5E4 File Offset: 0x0003A7E4
		// (set) Token: 0x06000BA2 RID: 2978 RVA: 0x0003C602 File Offset: 0x0003A802
		public unsafe static int Capturemark
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Capturemark, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Capturemark, (void*)(&value));
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x0003C614 File Offset: 0x0003A814
		// (set) Token: 0x06000BA4 RID: 2980 RVA: 0x0003C632 File Offset: 0x0003A832
		public unsafe static int Getmark
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Getmark, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Getmark, (void*)(&value));
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x0003C644 File Offset: 0x0003A844
		// (set) Token: 0x06000BA6 RID: 2982 RVA: 0x0003C662 File Offset: 0x0003A862
		public unsafe static int Setjump
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Setjump, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Setjump, (void*)(&value));
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x0003C674 File Offset: 0x0003A874
		// (set) Token: 0x06000BA8 RID: 2984 RVA: 0x0003C692 File Offset: 0x0003A892
		public unsafe static int Backjump
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Backjump, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Backjump, (void*)(&value));
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x0003C6A4 File Offset: 0x0003A8A4
		// (set) Token: 0x06000BAA RID: 2986 RVA: 0x0003C6C2 File Offset: 0x0003A8C2
		public unsafe static int Forejump
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Forejump, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Forejump, (void*)(&value));
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x0003C6D4 File Offset: 0x0003A8D4
		// (set) Token: 0x06000BAC RID: 2988 RVA: 0x0003C6F2 File Offset: 0x0003A8F2
		public unsafe static int Testref
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Testref, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Testref, (void*)(&value));
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x0003C704 File Offset: 0x0003A904
		// (set) Token: 0x06000BAE RID: 2990 RVA: 0x0003C722 File Offset: 0x0003A922
		public unsafe static int Goto
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Goto, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Goto, (void*)(&value));
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000BAF RID: 2991 RVA: 0x0003C734 File Offset: 0x0003A934
		// (set) Token: 0x06000BB0 RID: 2992 RVA: 0x0003C752 File Offset: 0x0003A952
		public unsafe static int Prune
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Prune, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Prune, (void*)(&value));
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x0003C764 File Offset: 0x0003A964
		// (set) Token: 0x06000BB2 RID: 2994 RVA: 0x0003C782 File Offset: 0x0003A982
		public unsafe static int Stop
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Stop, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Stop, (void*)(&value));
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000BB3 RID: 2995 RVA: 0x0003C794 File Offset: 0x0003A994
		// (set) Token: 0x06000BB4 RID: 2996 RVA: 0x0003C7B2 File Offset: 0x0003A9B2
		public unsafe static int ECMABoundary
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_ECMABoundary, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_ECMABoundary, (void*)(&value));
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x0003C7C4 File Offset: 0x0003A9C4
		// (set) Token: 0x06000BB6 RID: 2998 RVA: 0x0003C7E2 File Offset: 0x0003A9E2
		public unsafe static int NonECMABoundary
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_NonECMABoundary, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_NonECMABoundary, (void*)(&value));
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000BB7 RID: 2999 RVA: 0x0003C7F4 File Offset: 0x0003A9F4
		// (set) Token: 0x06000BB8 RID: 3000 RVA: 0x0003C812 File Offset: 0x0003AA12
		public unsafe static int Mask
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Mask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Mask, (void*)(&value));
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x0003C824 File Offset: 0x0003AA24
		// (set) Token: 0x06000BBA RID: 3002 RVA: 0x0003C842 File Offset: 0x0003AA42
		public unsafe static int Rtl
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Rtl, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Rtl, (void*)(&value));
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000BBB RID: 3003 RVA: 0x0003C854 File Offset: 0x0003AA54
		// (set) Token: 0x06000BBC RID: 3004 RVA: 0x0003C872 File Offset: 0x0003AA72
		public unsafe static int Back
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Back, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Back, (void*)(&value));
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x0003C884 File Offset: 0x0003AA84
		// (set) Token: 0x06000BBE RID: 3006 RVA: 0x0003C8A2 File Offset: 0x0003AAA2
		public unsafe static int Back2
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Back2, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Back2, (void*)(&value));
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000BBF RID: 3007 RVA: 0x0003C8B4 File Offset: 0x0003AAB4
		// (set) Token: 0x06000BC0 RID: 3008 RVA: 0x0003C8D2 File Offset: 0x0003AAD2
		public unsafe static int Ci
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexCode.NativeFieldInfoPtr_Ci, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCode.NativeFieldInfoPtr_Ci, (void*)(&value));
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x0003C8E4 File Offset: 0x0003AAE4
		// (set) Token: 0x06000BC2 RID: 3010 RVA: 0x0003C918 File Offset: 0x0003AB18
		public unsafe Il2CppStructArray<int> Codes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCode.NativeFieldInfoPtr_Codes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCode.NativeFieldInfoPtr_Codes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x0003C940 File Offset: 0x0003AB40
		// (set) Token: 0x06000BC4 RID: 3012 RVA: 0x0003C974 File Offset: 0x0003AB74
		public unsafe Il2CppStringArray Strings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCode.NativeFieldInfoPtr_Strings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCode.NativeFieldInfoPtr_Strings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x0003C99C File Offset: 0x0003AB9C
		// (set) Token: 0x06000BC6 RID: 3014 RVA: 0x0003C9C4 File Offset: 0x0003ABC4
		public unsafe int TrackCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCode.NativeFieldInfoPtr_TrackCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCode.NativeFieldInfoPtr_TrackCount)) = value;
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x0003C9E8 File Offset: 0x0003ABE8
		// (set) Token: 0x06000BC8 RID: 3016 RVA: 0x0003CA1C File Offset: 0x0003AC1C
		public unsafe Hashtable Caps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCode.NativeFieldInfoPtr_Caps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCode.NativeFieldInfoPtr_Caps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x0003CA44 File Offset: 0x0003AC44
		// (set) Token: 0x06000BCA RID: 3018 RVA: 0x0003CA6C File Offset: 0x0003AC6C
		public unsafe int CapSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCode.NativeFieldInfoPtr_CapSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCode.NativeFieldInfoPtr_CapSize)) = value;
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000BCB RID: 3019 RVA: 0x0003CA90 File Offset: 0x0003AC90
		// (set) Token: 0x06000BCC RID: 3020 RVA: 0x0003CAC2 File Offset: 0x0003ACC2
		public Nullable<RegexPrefix> FCPrefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCode.NativeFieldInfoPtr_FCPrefix);
				return new Nullable<RegexPrefix>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<RegexPrefix>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCode.NativeFieldInfoPtr_FCPrefix), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<RegexPrefix>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000BCD RID: 3021 RVA: 0x0003CAF8 File Offset: 0x0003ACF8
		// (set) Token: 0x06000BCE RID: 3022 RVA: 0x0003CB2C File Offset: 0x0003AD2C
		public unsafe RegexBoyerMoore BMPrefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCode.NativeFieldInfoPtr_BMPrefix);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegexBoyerMoore>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCode.NativeFieldInfoPtr_BMPrefix), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000BCF RID: 3023 RVA: 0x0003CB54 File Offset: 0x0003AD54
		// (set) Token: 0x06000BD0 RID: 3024 RVA: 0x0003CB7C File Offset: 0x0003AD7C
		public unsafe int Anchors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCode.NativeFieldInfoPtr_Anchors);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCode.NativeFieldInfoPtr_Anchors)) = value;
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x0003CBA0 File Offset: 0x0003ADA0
		// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x0003CBC8 File Offset: 0x0003ADC8
		public unsafe bool RightToLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCode.NativeFieldInfoPtr_RightToLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCode.NativeFieldInfoPtr_RightToLeft)) = value;
			}
		}

		// Token: 0x04000906 RID: 2310
		private static readonly IntPtr NativeFieldInfoPtr_Onerep;

		// Token: 0x04000907 RID: 2311
		private static readonly IntPtr NativeFieldInfoPtr_Notonerep;

		// Token: 0x04000908 RID: 2312
		private static readonly IntPtr NativeFieldInfoPtr_Setrep;

		// Token: 0x04000909 RID: 2313
		private static readonly IntPtr NativeFieldInfoPtr_Oneloop;

		// Token: 0x0400090A RID: 2314
		private static readonly IntPtr NativeFieldInfoPtr_Notoneloop;

		// Token: 0x0400090B RID: 2315
		private static readonly IntPtr NativeFieldInfoPtr_Setloop;

		// Token: 0x0400090C RID: 2316
		private static readonly IntPtr NativeFieldInfoPtr_Onelazy;

		// Token: 0x0400090D RID: 2317
		private static readonly IntPtr NativeFieldInfoPtr_Notonelazy;

		// Token: 0x0400090E RID: 2318
		private static readonly IntPtr NativeFieldInfoPtr_Setlazy;

		// Token: 0x0400090F RID: 2319
		private static readonly IntPtr NativeFieldInfoPtr_One;

		// Token: 0x04000910 RID: 2320
		private static readonly IntPtr NativeFieldInfoPtr_Notone;

		// Token: 0x04000911 RID: 2321
		private static readonly IntPtr NativeFieldInfoPtr_Set;

		// Token: 0x04000912 RID: 2322
		private static readonly IntPtr NativeFieldInfoPtr_Multi;

		// Token: 0x04000913 RID: 2323
		private static readonly IntPtr NativeFieldInfoPtr_Ref;

		// Token: 0x04000914 RID: 2324
		private static readonly IntPtr NativeFieldInfoPtr_Bol;

		// Token: 0x04000915 RID: 2325
		private static readonly IntPtr NativeFieldInfoPtr_Eol;

		// Token: 0x04000916 RID: 2326
		private static readonly IntPtr NativeFieldInfoPtr_Boundary;

		// Token: 0x04000917 RID: 2327
		private static readonly IntPtr NativeFieldInfoPtr_Nonboundary;

		// Token: 0x04000918 RID: 2328
		private static readonly IntPtr NativeFieldInfoPtr_Beginning;

		// Token: 0x04000919 RID: 2329
		private static readonly IntPtr NativeFieldInfoPtr_Start;

		// Token: 0x0400091A RID: 2330
		private static readonly IntPtr NativeFieldInfoPtr_EndZ;

		// Token: 0x0400091B RID: 2331
		private static readonly IntPtr NativeFieldInfoPtr_End;

		// Token: 0x0400091C RID: 2332
		private static readonly IntPtr NativeFieldInfoPtr_Nothing;

		// Token: 0x0400091D RID: 2333
		private static readonly IntPtr NativeFieldInfoPtr_Lazybranch;

		// Token: 0x0400091E RID: 2334
		private static readonly IntPtr NativeFieldInfoPtr_Branchmark;

		// Token: 0x0400091F RID: 2335
		private static readonly IntPtr NativeFieldInfoPtr_Lazybranchmark;

		// Token: 0x04000920 RID: 2336
		private static readonly IntPtr NativeFieldInfoPtr_Nullcount;

		// Token: 0x04000921 RID: 2337
		private static readonly IntPtr NativeFieldInfoPtr_Setcount;

		// Token: 0x04000922 RID: 2338
		private static readonly IntPtr NativeFieldInfoPtr_Branchcount;

		// Token: 0x04000923 RID: 2339
		private static readonly IntPtr NativeFieldInfoPtr_Lazybranchcount;

		// Token: 0x04000924 RID: 2340
		private static readonly IntPtr NativeFieldInfoPtr_Nullmark;

		// Token: 0x04000925 RID: 2341
		private static readonly IntPtr NativeFieldInfoPtr_Setmark;

		// Token: 0x04000926 RID: 2342
		private static readonly IntPtr NativeFieldInfoPtr_Capturemark;

		// Token: 0x04000927 RID: 2343
		private static readonly IntPtr NativeFieldInfoPtr_Getmark;

		// Token: 0x04000928 RID: 2344
		private static readonly IntPtr NativeFieldInfoPtr_Setjump;

		// Token: 0x04000929 RID: 2345
		private static readonly IntPtr NativeFieldInfoPtr_Backjump;

		// Token: 0x0400092A RID: 2346
		private static readonly IntPtr NativeFieldInfoPtr_Forejump;

		// Token: 0x0400092B RID: 2347
		private static readonly IntPtr NativeFieldInfoPtr_Testref;

		// Token: 0x0400092C RID: 2348
		private static readonly IntPtr NativeFieldInfoPtr_Goto;

		// Token: 0x0400092D RID: 2349
		private static readonly IntPtr NativeFieldInfoPtr_Prune;

		// Token: 0x0400092E RID: 2350
		private static readonly IntPtr NativeFieldInfoPtr_Stop;

		// Token: 0x0400092F RID: 2351
		private static readonly IntPtr NativeFieldInfoPtr_ECMABoundary;

		// Token: 0x04000930 RID: 2352
		private static readonly IntPtr NativeFieldInfoPtr_NonECMABoundary;

		// Token: 0x04000931 RID: 2353
		private static readonly IntPtr NativeFieldInfoPtr_Mask;

		// Token: 0x04000932 RID: 2354
		private static readonly IntPtr NativeFieldInfoPtr_Rtl;

		// Token: 0x04000933 RID: 2355
		private static readonly IntPtr NativeFieldInfoPtr_Back;

		// Token: 0x04000934 RID: 2356
		private static readonly IntPtr NativeFieldInfoPtr_Back2;

		// Token: 0x04000935 RID: 2357
		private static readonly IntPtr NativeFieldInfoPtr_Ci;

		// Token: 0x04000936 RID: 2358
		private static readonly IntPtr NativeFieldInfoPtr_Codes;

		// Token: 0x04000937 RID: 2359
		private static readonly IntPtr NativeFieldInfoPtr_Strings;

		// Token: 0x04000938 RID: 2360
		private static readonly IntPtr NativeFieldInfoPtr_TrackCount;

		// Token: 0x04000939 RID: 2361
		private static readonly IntPtr NativeFieldInfoPtr_Caps;

		// Token: 0x0400093A RID: 2362
		private static readonly IntPtr NativeFieldInfoPtr_CapSize;

		// Token: 0x0400093B RID: 2363
		private static readonly IntPtr NativeFieldInfoPtr_FCPrefix;

		// Token: 0x0400093C RID: 2364
		private static readonly IntPtr NativeFieldInfoPtr_BMPrefix;

		// Token: 0x0400093D RID: 2365
		private static readonly IntPtr NativeFieldInfoPtr_Anchors;

		// Token: 0x0400093E RID: 2366
		private static readonly IntPtr NativeFieldInfoPtr_RightToLeft;

		// Token: 0x0400093F RID: 2367
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_List_1_String_Int32_Hashtable_Int32_RegexBoyerMoore_Nullable_1_RegexPrefix_Int32_Boolean_0;

		// Token: 0x04000940 RID: 2368
		private static readonly IntPtr NativeMethodInfoPtr_OpcodeBacktracks_Public_Static_Boolean_Int32_0;
	}
}
