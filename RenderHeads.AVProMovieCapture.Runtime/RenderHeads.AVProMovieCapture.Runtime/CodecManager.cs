using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000048 RID: 72
	public static class CodecManager : Object
	{
		// Token: 0x060005E8 RID: 1512 RVA: 0x0001CBF8 File Offset: 0x0001ADF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053597, XrefRangeEnd = 1053604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Codec FindCodec(CodecType codecType, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codecType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodecManager.NativeMethodInfoPtr_FindCodec_Public_Static_Codec_CodecType_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Codec>(intPtr3) : null;
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0001CC6C File Offset: 0x0001AE6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053604, XrefRangeEnd = 1053609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetCodecCount(CodecType codecType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codecType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodecManager.NativeMethodInfoPtr_GetCodecCount_Public_Static_Int32_CodecType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0001CCC0 File Offset: 0x0001AEC0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1053620, RefRangeEnd = 1053626, XrefRangeStart = 1053609, XrefRangeEnd = 1053620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckInit()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodecManager.NativeMethodInfoPtr_CheckInit_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0001CCF4 File Offset: 0x0001AEF4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1053630, RefRangeEnd = 1053632, XrefRangeStart = 1053626, XrefRangeEnd = 1053630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CodecList GetCodecs(CodecType codecType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codecType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodecManager.NativeMethodInfoPtr_GetCodecs_Private_Static_CodecList_CodecType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CodecList>(intPtr3) : null;
			}
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0001CD50 File Offset: 0x0001AF50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1053730, RefRangeEnd = 1053731, XrefRangeStart = 1053632, XrefRangeEnd = 1053730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EnumerateCodecs()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodecManager.NativeMethodInfoPtr_EnumerateCodecs_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x0001CD84 File Offset: 0x0001AF84
		public unsafe static CodecList VideoCodecs
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 1053736, RefRangeEnd = 1053752, XrefRangeStart = 1053731, XrefRangeEnd = 1053736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodecManager.NativeMethodInfoPtr_get_VideoCodecs_Public_Static_get_CodecList_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CodecList>(intPtr3) : null;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x0001CDCC File Offset: 0x0001AFCC
		public unsafe static CodecList AudioCodecs
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 1053757, RefRangeEnd = 1053769, XrefRangeStart = 1053752, XrefRangeEnd = 1053757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodecManager.NativeMethodInfoPtr_get_AudioCodecs_Public_Static_get_CodecList_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CodecList>(intPtr3) : null;
			}
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0001CE14 File Offset: 0x0001B014
		// Note: this type is marked as 'beforefieldinit'.
		static CodecManager()
		{
			Il2CppClassPointerStore<CodecManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "CodecManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodecManager>.NativeClassPtr);
			CodecManager.NativeFieldInfoPtr__isEnumerated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodecManager>.NativeClassPtr, "_isEnumerated");
			CodecManager.NativeFieldInfoPtr__videoCodecs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodecManager>.NativeClassPtr, "_videoCodecs");
			CodecManager.NativeFieldInfoPtr__audioCodecs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodecManager>.NativeClassPtr, "_audioCodecs");
			CodecManager.NativeMethodInfoPtr_FindCodec_Public_Static_Codec_CodecType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodecManager>.NativeClassPtr, 100663953);
			CodecManager.NativeMethodInfoPtr_GetCodecCount_Public_Static_Int32_CodecType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodecManager>.NativeClassPtr, 100663954);
			CodecManager.NativeMethodInfoPtr_CheckInit_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodecManager>.NativeClassPtr, 100663955);
			CodecManager.NativeMethodInfoPtr_GetCodecs_Private_Static_CodecList_CodecType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodecManager>.NativeClassPtr, 100663956);
			CodecManager.NativeMethodInfoPtr_EnumerateCodecs_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodecManager>.NativeClassPtr, 100663957);
			CodecManager.NativeMethodInfoPtr_get_VideoCodecs_Public_Static_get_CodecList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodecManager>.NativeClassPtr, 100663958);
			CodecManager.NativeMethodInfoPtr_get_AudioCodecs_Public_Static_get_CodecList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodecManager>.NativeClassPtr, 100663959);
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0000714F File Offset: 0x0000534F
		public CodecManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x0001CF0C File Offset: 0x0001B10C
		// (set) Token: 0x060005F2 RID: 1522 RVA: 0x0001CF2A File Offset: 0x0001B12A
		public unsafe static bool _isEnumerated
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(CodecManager.NativeFieldInfoPtr__isEnumerated, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodecManager.NativeFieldInfoPtr__isEnumerated, (void*)(&value));
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x0001CF3C File Offset: 0x0001B13C
		// (set) Token: 0x060005F4 RID: 1524 RVA: 0x0001CF67 File Offset: 0x0001B167
		public unsafe static CodecList _videoCodecs
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CodecManager.NativeFieldInfoPtr__videoCodecs, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodecList>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodecManager.NativeFieldInfoPtr__videoCodecs, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x0001CF7C File Offset: 0x0001B17C
		// (set) Token: 0x060005F6 RID: 1526 RVA: 0x0001CFA7 File Offset: 0x0001B1A7
		public unsafe static CodecList _audioCodecs
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CodecManager.NativeFieldInfoPtr__audioCodecs, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodecList>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodecManager.NativeFieldInfoPtr__audioCodecs, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004B2 RID: 1202
		private static readonly IntPtr NativeFieldInfoPtr__isEnumerated;

		// Token: 0x040004B3 RID: 1203
		private static readonly IntPtr NativeFieldInfoPtr__videoCodecs;

		// Token: 0x040004B4 RID: 1204
		private static readonly IntPtr NativeFieldInfoPtr__audioCodecs;

		// Token: 0x040004B5 RID: 1205
		private static readonly IntPtr NativeMethodInfoPtr_FindCodec_Public_Static_Codec_CodecType_String_0;

		// Token: 0x040004B6 RID: 1206
		private static readonly IntPtr NativeMethodInfoPtr_GetCodecCount_Public_Static_Int32_CodecType_0;

		// Token: 0x040004B7 RID: 1207
		private static readonly IntPtr NativeMethodInfoPtr_CheckInit_Private_Static_Void_0;

		// Token: 0x040004B8 RID: 1208
		private static readonly IntPtr NativeMethodInfoPtr_GetCodecs_Private_Static_CodecList_CodecType_0;

		// Token: 0x040004B9 RID: 1209
		private static readonly IntPtr NativeMethodInfoPtr_EnumerateCodecs_Private_Static_Void_0;

		// Token: 0x040004BA RID: 1210
		private static readonly IntPtr NativeMethodInfoPtr_get_VideoCodecs_Public_Static_get_CodecList_0;

		// Token: 0x040004BB RID: 1211
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioCodecs_Public_Static_get_CodecList_0;
	}
}
