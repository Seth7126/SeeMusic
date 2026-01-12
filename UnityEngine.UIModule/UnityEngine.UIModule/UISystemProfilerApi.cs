using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000022 RID: 34
	public static class UISystemProfilerApi : Object
	{
		// Token: 0x060000DB RID: 219 RVA: 0x0000593C File Offset: 0x00003B3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1176662, RefRangeEnd = 1176664, XrefRangeStart = 1176660, XrefRangeEnd = 1176662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginSample(UISystemProfilerApi.SampleType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UISystemProfilerApi.NativeMethodInfoPtr_BeginSample_Public_Static_Void_SampleType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00005984 File Offset: 0x00003B84
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1176666, RefRangeEnd = 1176668, XrefRangeStart = 1176664, XrefRangeEnd = 1176666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndSample(UISystemProfilerApi.SampleType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UISystemProfilerApi.NativeMethodInfoPtr_EndSample_Public_Static_Void_SampleType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000059CC File Offset: 0x00003BCC
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1176670, RefRangeEnd = 1176685, XrefRangeStart = 1176668, XrefRangeEnd = 1176670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddMarker(string name, Object obj)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UISystemProfilerApi.NativeMethodInfoPtr_AddMarker_Public_Static_Void_String_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00005A30 File Offset: 0x00003C30
		// Note: this type is marked as 'beforefieldinit'.
		static UISystemProfilerApi()
		{
			Il2CppClassPointerStore<UISystemProfilerApi>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIModule.dll", "UnityEngine", "UISystemProfilerApi");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UISystemProfilerApi>.NativeClassPtr);
			UISystemProfilerApi.NativeMethodInfoPtr_BeginSample_Public_Static_Void_SampleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISystemProfilerApi>.NativeClassPtr, 100663402);
			UISystemProfilerApi.NativeMethodInfoPtr_EndSample_Public_Static_Void_SampleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISystemProfilerApi>.NativeClassPtr, 100663403);
			UISystemProfilerApi.NativeMethodInfoPtr_AddMarker_Public_Static_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UISystemProfilerApi>.NativeClassPtr, 100663404);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000041F8 File Offset: 0x000023F8
		public UISystemProfilerApi(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_BeginSample_Public_Static_Void_SampleType_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_EndSample_Public_Static_Void_SampleType_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_AddMarker_Public_Static_Void_String_Object_0;

		// Token: 0x02000023 RID: 35
		public enum SampleType
		{
			// Token: 0x04000097 RID: 151
			Layout,
			// Token: 0x04000098 RID: 152
			Render
		}
	}
}
