using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Jobs.LowLevel.Unsafe
{
	// Token: 0x0200004C RID: 76
	[StructLayout(2)]
	public struct JobRanges
	{
		// Token: 0x06000156 RID: 342 RVA: 0x0000594C File Offset: 0x00003B4C
		// Note: this type is marked as 'beforefieldinit'.
		static JobRanges()
		{
			Il2CppClassPointerStore<JobRanges>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Jobs.LowLevel.Unsafe", "JobRanges");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JobRanges>.NativeClassPtr);
			JobRanges.NativeFieldInfoPtr_BatchSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JobRanges>.NativeClassPtr, "BatchSize");
			JobRanges.NativeFieldInfoPtr_NumJobs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JobRanges>.NativeClassPtr, "NumJobs");
			JobRanges.NativeFieldInfoPtr_TotalIterationCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JobRanges>.NativeClassPtr, "TotalIterationCount");
			JobRanges.NativeFieldInfoPtr_NumPhases = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JobRanges>.NativeClassPtr, "NumPhases");
			JobRanges.NativeFieldInfoPtr_StartEndIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JobRanges>.NativeClassPtr, "StartEndIndex");
			JobRanges.NativeFieldInfoPtr_PhaseData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JobRanges>.NativeClassPtr, "PhaseData");
		}

		// Token: 0x06000157 RID: 343 RVA: 0x000059F4 File Offset: 0x00003BF4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<JobRanges>.NativeClassPtr, ref this));
		}

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeFieldInfoPtr_BatchSize;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeFieldInfoPtr_NumJobs;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeFieldInfoPtr_TotalIterationCount;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeFieldInfoPtr_NumPhases;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeFieldInfoPtr_StartEndIndex;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeFieldInfoPtr_PhaseData;

		// Token: 0x040000E1 RID: 225
		[FieldOffset(0)]
		public int BatchSize;

		// Token: 0x040000E2 RID: 226
		[FieldOffset(4)]
		public int NumJobs;

		// Token: 0x040000E3 RID: 227
		[FieldOffset(8)]
		public int TotalIterationCount;

		// Token: 0x040000E4 RID: 228
		[FieldOffset(12)]
		public int NumPhases;

		// Token: 0x040000E5 RID: 229
		[FieldOffset(16)]
		public IntPtr StartEndIndex;

		// Token: 0x040000E6 RID: 230
		[FieldOffset(24)]
		public IntPtr PhaseData;
	}
}
