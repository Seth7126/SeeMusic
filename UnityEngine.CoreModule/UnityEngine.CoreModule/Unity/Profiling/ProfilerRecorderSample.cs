using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Profiling
{
	// Token: 0x0200000E RID: 14
	[StructLayout(2)]
	public struct ProfilerRecorderSample
	{
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002ABC File Offset: 0x00000CBC
		public unsafe long Count
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorderSample.NativeMethodInfoPtr_get_Count_Public_get_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002B00 File Offset: 0x00000D00
		// Note: this type is marked as 'beforefieldinit'.
		static ProfilerRecorderSample()
		{
			Il2CppClassPointerStore<ProfilerRecorderSample>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Profiling", "ProfilerRecorderSample");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProfilerRecorderSample>.NativeClassPtr);
			ProfilerRecorderSample.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilerRecorderSample>.NativeClassPtr, "value");
			ProfilerRecorderSample.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilerRecorderSample>.NativeClassPtr, "count");
			ProfilerRecorderSample.NativeFieldInfoPtr_refValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilerRecorderSample>.NativeClassPtr, "refValue");
			ProfilerRecorderSample.NativeMethodInfoPtr_get_Count_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorderSample>.NativeClassPtr, 100663315);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002B80 File Offset: 0x00000D80
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProfilerRecorderSample>.NativeClassPtr, ref this));
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002B92 File Offset: 0x00000D92
		public long Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeFieldInfoPtr_value;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeFieldInfoPtr_count;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeFieldInfoPtr_refValue;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int64_0;

		// Token: 0x04000034 RID: 52
		[FieldOffset(0)]
		public long value;

		// Token: 0x04000035 RID: 53
		[FieldOffset(8)]
		public long count;

		// Token: 0x04000036 RID: 54
		[FieldOffset(16)]
		public long refValue;
	}
}
