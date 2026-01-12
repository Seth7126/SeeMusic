using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000047 RID: 71
	public class CodecList : Object
	{
		// Token: 0x060005DE RID: 1502 RVA: 0x0001C894 File Offset: 0x0001AA94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053569, XrefRangeEnd = 1053575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CodecList(Il2CppReferenceArray<Codec> codecs)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CodecList>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(codecs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodecList.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Codec_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0001C8F8 File Offset: 0x0001AAF8
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1053577, RefRangeEnd = 1053592, XrefRangeStart = 1053575, XrefRangeEnd = 1053577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Codec FindCodec(string name, MediaApi mediaApi = MediaApi.Unknown)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mediaApi;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodecList.NativeMethodInfoPtr_FindCodec_Public_Codec_String_MediaApi_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Codec>(intPtr3) : null;
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0001C978 File Offset: 0x0001AB78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053592, XrefRangeEnd = 1053593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Codec GetFirstWithMediaApi(MediaApi api)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref api;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodecList.NativeMethodInfoPtr_GetFirstWithMediaApi_Public_Codec_MediaApi_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Codec>(intPtr3) : null;
			}
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0001C9E0 File Offset: 0x0001ABE0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1053595, RefRangeEnd = 1053597, XrefRangeStart = 1053593, XrefRangeEnd = 1053595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodecList.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x0001CA38 File Offset: 0x0001AC38
		public unsafe Il2CppReferenceArray<Codec> Codecs
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodecList.NativeMethodInfoPtr_get_Codecs_Public_get_Il2CppReferenceArray_1_Codec_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Codec>>(intPtr3) : null;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x0001CA90 File Offset: 0x0001AC90
		public unsafe int Count
		{
			[CallerCount(167)]
			[CachedScanResults(RefRangeStart = 726975, RefRangeEnd = 727142, XrefRangeStart = 726975, XrefRangeEnd = 727142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodecList.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0001CAE0 File Offset: 0x0001ACE0
		// Note: this type is marked as 'beforefieldinit'.
		static CodecList()
		{
			Il2CppClassPointerStore<CodecList>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "CodecList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodecList>.NativeClassPtr);
			CodecList.NativeFieldInfoPtr__codecs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodecList>.NativeClassPtr, "_codecs");
			CodecList.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Codec_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodecList>.NativeClassPtr, 100663947);
			CodecList.NativeMethodInfoPtr_FindCodec_Public_Codec_String_MediaApi_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodecList>.NativeClassPtr, 100663948);
			CodecList.NativeMethodInfoPtr_GetFirstWithMediaApi_Public_Codec_MediaApi_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodecList>.NativeClassPtr, 100663949);
			CodecList.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodecList>.NativeClassPtr, 100663950);
			CodecList.NativeMethodInfoPtr_get_Codecs_Public_get_Il2CppReferenceArray_1_Codec_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodecList>.NativeClassPtr, 100663951);
			CodecList.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodecList>.NativeClassPtr, 100663952);
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0000714F File Offset: 0x0000534F
		public CodecList(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x0001CB9C File Offset: 0x0001AD9C
		// (set) Token: 0x060005E7 RID: 1511 RVA: 0x0001CBD0 File Offset: 0x0001ADD0
		public unsafe Il2CppReferenceArray<Codec> _codecs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodecList.NativeFieldInfoPtr__codecs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Codec>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodecList.NativeFieldInfoPtr__codecs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004AB RID: 1195
		private static readonly IntPtr NativeFieldInfoPtr__codecs;

		// Token: 0x040004AC RID: 1196
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Codec_0;

		// Token: 0x040004AD RID: 1197
		private static readonly IntPtr NativeMethodInfoPtr_FindCodec_Public_Codec_String_MediaApi_0;

		// Token: 0x040004AE RID: 1198
		private static readonly IntPtr NativeMethodInfoPtr_GetFirstWithMediaApi_Public_Codec_MediaApi_0;

		// Token: 0x040004AF RID: 1199
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0;

		// Token: 0x040004B0 RID: 1200
		private static readonly IntPtr NativeMethodInfoPtr_get_Codecs_Public_get_Il2CppReferenceArray_1_Codec_0;

		// Token: 0x040004B1 RID: 1201
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;
	}
}
