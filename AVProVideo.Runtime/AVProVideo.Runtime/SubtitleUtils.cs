using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200008A RID: 138
	public class SubtitleUtils : Object
	{
		// Token: 0x06000971 RID: 2417 RVA: 0x000317D8 File Offset: 0x0002F9D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061105, XrefRangeEnd = 1061113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ParseTimeToSeconds(string text)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubtitleUtils.NativeMethodInfoPtr_ParseTimeToSeconds_Private_Static_Double_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x00031830 File Offset: 0x0002FA30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1061135, RefRangeEnd = 1061136, XrefRangeStart = 1061113, XrefRangeEnd = 1061135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<Subtitle> ParseSubtitlesSRT(string data)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubtitleUtils.NativeMethodInfoPtr_ParseSubtitlesSRT_Public_Static_List_1_Subtitle_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Subtitle>>(intPtr3) : null;
			}
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x00031890 File Offset: 0x0002FA90
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SubtitleUtils()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SubtitleUtils>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubtitleUtils.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x000318DC File Offset: 0x0002FADC
		// Note: this type is marked as 'beforefieldinit'.
		static SubtitleUtils()
		{
			Il2CppClassPointerStore<SubtitleUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "SubtitleUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SubtitleUtils>.NativeClassPtr);
			SubtitleUtils.NativeMethodInfoPtr_ParseTimeToSeconds_Private_Static_Double_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubtitleUtils>.NativeClassPtr, 100664570);
			SubtitleUtils.NativeMethodInfoPtr_ParseSubtitlesSRT_Public_Static_List_1_Subtitle_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubtitleUtils>.NativeClassPtr, 100664571);
			SubtitleUtils.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubtitleUtils>.NativeClassPtr, 100664572);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public SubtitleUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000884 RID: 2180
		private static readonly IntPtr NativeMethodInfoPtr_ParseTimeToSeconds_Private_Static_Double_String_0;

		// Token: 0x04000885 RID: 2181
		private static readonly IntPtr NativeMethodInfoPtr_ParseSubtitlesSRT_Public_Static_List_1_Subtitle_String_0;

		// Token: 0x04000886 RID: 2182
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
