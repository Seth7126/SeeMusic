using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000026 RID: 38
	[Serializable]
	public class TelemetryConfig : Object
	{
		// Token: 0x06000129 RID: 297 RVA: 0x000075DC File Offset: 0x000057DC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TelemetryConfig()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TelemetryConfig>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryConfig.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00007628 File Offset: 0x00005828
		// Note: this type is marked as 'beforefieldinit'.
		static TelemetryConfig()
		{
			Il2CppClassPointerStore<TelemetryConfig>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "TelemetryConfig");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TelemetryConfig>.NativeClassPtr);
			TelemetryConfig.NativeFieldInfoPtr_TargetUrl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryConfig>.NativeClassPtr, "TargetUrl");
			TelemetryConfig.NativeFieldInfoPtr_ServicePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryConfig>.NativeClassPtr, "ServicePath");
			TelemetryConfig.NativeFieldInfoPtr_PayloadExpirationSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryConfig>.NativeClassPtr, "PayloadExpirationSeconds");
			TelemetryConfig.NativeFieldInfoPtr_PayloadSendingMaxIntervalSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryConfig>.NativeClassPtr, "PayloadSendingMaxIntervalSeconds");
			TelemetryConfig.NativeFieldInfoPtr_SafetyPersistenceIntervalSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryConfig>.NativeClassPtr, "SafetyPersistenceIntervalSeconds");
			TelemetryConfig.NativeFieldInfoPtr_MaxMetricCountPerPayload = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryConfig>.NativeClassPtr, "MaxMetricCountPerPayload");
			TelemetryConfig.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryConfig>.NativeClassPtr, 100663407);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000022DB File Offset: 0x000004DB
		public TelemetryConfig(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600012C RID: 300 RVA: 0x000076E4 File Offset: 0x000058E4
		// (set) Token: 0x0600012D RID: 301 RVA: 0x0000770D File Offset: 0x0000590D
		public unsafe string TargetUrl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryConfig.NativeFieldInfoPtr_TargetUrl);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryConfig.NativeFieldInfoPtr_TargetUrl), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00007734 File Offset: 0x00005934
		// (set) Token: 0x0600012F RID: 303 RVA: 0x0000775D File Offset: 0x0000595D
		public unsafe string ServicePath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryConfig.NativeFieldInfoPtr_ServicePath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryConfig.NativeFieldInfoPtr_ServicePath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00007784 File Offset: 0x00005984
		// (set) Token: 0x06000131 RID: 305 RVA: 0x000077AC File Offset: 0x000059AC
		public unsafe double PayloadExpirationSeconds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryConfig.NativeFieldInfoPtr_PayloadExpirationSeconds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryConfig.NativeFieldInfoPtr_PayloadExpirationSeconds)) = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000132 RID: 306 RVA: 0x000077D0 File Offset: 0x000059D0
		// (set) Token: 0x06000133 RID: 307 RVA: 0x000077F8 File Offset: 0x000059F8
		public unsafe double PayloadSendingMaxIntervalSeconds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryConfig.NativeFieldInfoPtr_PayloadSendingMaxIntervalSeconds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryConfig.NativeFieldInfoPtr_PayloadSendingMaxIntervalSeconds)) = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000134 RID: 308 RVA: 0x0000781C File Offset: 0x00005A1C
		// (set) Token: 0x06000135 RID: 309 RVA: 0x00007844 File Offset: 0x00005A44
		public unsafe double SafetyPersistenceIntervalSeconds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryConfig.NativeFieldInfoPtr_SafetyPersistenceIntervalSeconds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryConfig.NativeFieldInfoPtr_SafetyPersistenceIntervalSeconds)) = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00007868 File Offset: 0x00005A68
		// (set) Token: 0x06000137 RID: 311 RVA: 0x00007890 File Offset: 0x00005A90
		public unsafe int MaxMetricCountPerPayload
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryConfig.NativeFieldInfoPtr_MaxMetricCountPerPayload);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryConfig.NativeFieldInfoPtr_MaxMetricCountPerPayload)) = value;
			}
		}

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeFieldInfoPtr_TargetUrl;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeFieldInfoPtr_ServicePath;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeFieldInfoPtr_PayloadExpirationSeconds;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeFieldInfoPtr_PayloadSendingMaxIntervalSeconds;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeFieldInfoPtr_SafetyPersistenceIntervalSeconds;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeFieldInfoPtr_MaxMetricCountPerPayload;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
