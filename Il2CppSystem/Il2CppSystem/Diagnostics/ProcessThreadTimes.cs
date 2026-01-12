using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000120 RID: 288
	public class ProcessThreadTimes : Object
	{
		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x060010B3 RID: 4275 RVA: 0x000568EC File Offset: 0x00054AEC
		public unsafe DateTime StartTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583035, XrefRangeEnd = 583039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThreadTimes.NativeMethodInfoPtr_get_StartTime_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x060010B4 RID: 4276 RVA: 0x0005693C File Offset: 0x00054B3C
		public unsafe DateTime ExitTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583039, XrefRangeEnd = 583043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThreadTimes.NativeMethodInfoPtr_get_ExitTime_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x060010B5 RID: 4277 RVA: 0x0005698C File Offset: 0x00054B8C
		public unsafe TimeSpan PrivilegedProcessorTime
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThreadTimes.NativeMethodInfoPtr_get_PrivilegedProcessorTime_Public_get_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x060010B6 RID: 4278 RVA: 0x000569DC File Offset: 0x00054BDC
		public unsafe TimeSpan UserProcessorTime
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThreadTimes.NativeMethodInfoPtr_get_UserProcessorTime_Public_get_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x00056A2C File Offset: 0x00054C2C
		public unsafe TimeSpan TotalProcessorTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThreadTimes.NativeMethodInfoPtr_get_TotalProcessorTime_Public_get_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x00056A7C File Offset: 0x00054C7C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProcessThreadTimes()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProcessThreadTimes>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThreadTimes.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x00056AC8 File Offset: 0x00054CC8
		// Note: this type is marked as 'beforefieldinit'.
		static ProcessThreadTimes()
		{
			Il2CppClassPointerStore<ProcessThreadTimes>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "ProcessThreadTimes");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProcessThreadTimes>.NativeClassPtr);
			ProcessThreadTimes.NativeFieldInfoPtr_create = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessThreadTimes>.NativeClassPtr, "create");
			ProcessThreadTimes.NativeFieldInfoPtr_exit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessThreadTimes>.NativeClassPtr, "exit");
			ProcessThreadTimes.NativeFieldInfoPtr_kernel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessThreadTimes>.NativeClassPtr, "kernel");
			ProcessThreadTimes.NativeFieldInfoPtr_user = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProcessThreadTimes>.NativeClassPtr, "user");
			ProcessThreadTimes.NativeMethodInfoPtr_get_StartTime_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThreadTimes>.NativeClassPtr, 100665410);
			ProcessThreadTimes.NativeMethodInfoPtr_get_ExitTime_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThreadTimes>.NativeClassPtr, 100665411);
			ProcessThreadTimes.NativeMethodInfoPtr_get_PrivilegedProcessorTime_Public_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThreadTimes>.NativeClassPtr, 100665412);
			ProcessThreadTimes.NativeMethodInfoPtr_get_UserProcessorTime_Public_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThreadTimes>.NativeClassPtr, 100665413);
			ProcessThreadTimes.NativeMethodInfoPtr_get_TotalProcessorTime_Public_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThreadTimes>.NativeClassPtr, 100665414);
			ProcessThreadTimes.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThreadTimes>.NativeClassPtr, 100665415);
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x0000257C File Offset: 0x0000077C
		public ProcessThreadTimes(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x060010BB RID: 4283 RVA: 0x00056BC0 File Offset: 0x00054DC0
		// (set) Token: 0x060010BC RID: 4284 RVA: 0x00056BE8 File Offset: 0x00054DE8
		public unsafe long create
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessThreadTimes.NativeFieldInfoPtr_create);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessThreadTimes.NativeFieldInfoPtr_create)) = value;
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x060010BD RID: 4285 RVA: 0x00056C0C File Offset: 0x00054E0C
		// (set) Token: 0x060010BE RID: 4286 RVA: 0x00056C34 File Offset: 0x00054E34
		public unsafe long exit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessThreadTimes.NativeFieldInfoPtr_exit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessThreadTimes.NativeFieldInfoPtr_exit)) = value;
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x060010BF RID: 4287 RVA: 0x00056C58 File Offset: 0x00054E58
		// (set) Token: 0x060010C0 RID: 4288 RVA: 0x00056C80 File Offset: 0x00054E80
		public unsafe long kernel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessThreadTimes.NativeFieldInfoPtr_kernel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessThreadTimes.NativeFieldInfoPtr_kernel)) = value;
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x00056CA4 File Offset: 0x00054EA4
		// (set) Token: 0x060010C2 RID: 4290 RVA: 0x00056CCC File Offset: 0x00054ECC
		public unsafe long user
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessThreadTimes.NativeFieldInfoPtr_user);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProcessThreadTimes.NativeFieldInfoPtr_user)) = value;
			}
		}

		// Token: 0x04000D1C RID: 3356
		private static readonly IntPtr NativeFieldInfoPtr_create;

		// Token: 0x04000D1D RID: 3357
		private static readonly IntPtr NativeFieldInfoPtr_exit;

		// Token: 0x04000D1E RID: 3358
		private static readonly IntPtr NativeFieldInfoPtr_kernel;

		// Token: 0x04000D1F RID: 3359
		private static readonly IntPtr NativeFieldInfoPtr_user;

		// Token: 0x04000D20 RID: 3360
		private static readonly IntPtr NativeMethodInfoPtr_get_StartTime_Public_get_DateTime_0;

		// Token: 0x04000D21 RID: 3361
		private static readonly IntPtr NativeMethodInfoPtr_get_ExitTime_Public_get_DateTime_0;

		// Token: 0x04000D22 RID: 3362
		private static readonly IntPtr NativeMethodInfoPtr_get_PrivilegedProcessorTime_Public_get_TimeSpan_0;

		// Token: 0x04000D23 RID: 3363
		private static readonly IntPtr NativeMethodInfoPtr_get_UserProcessorTime_Public_get_TimeSpan_0;

		// Token: 0x04000D24 RID: 3364
		private static readonly IntPtr NativeMethodInfoPtr_get_TotalProcessorTime_Public_get_TimeSpan_0;

		// Token: 0x04000D25 RID: 3365
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
