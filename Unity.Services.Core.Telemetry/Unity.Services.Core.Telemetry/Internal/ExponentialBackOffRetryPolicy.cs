using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x0200001C RID: 28
	public class ExponentialBackOffRetryPolicy : Object
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x0000620C File Offset: 0x0000440C
		public unsafe int MaxTryCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExponentialBackOffRetryPolicy.NativeMethodInfoPtr_get_MaxTryCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x0000625C File Offset: 0x0000445C
		public unsafe float BaseDelaySeconds
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExponentialBackOffRetryPolicy.NativeMethodInfoPtr_get_BaseDelaySeconds_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000062AC File Offset: 0x000044AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1168946, RefRangeEnd = 1168947, XrefRangeStart = 1168946, XrefRangeEnd = 1168946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanRetry(WebRequest webRequest, int sendCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(webRequest));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sendCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExponentialBackOffRetryPolicy.NativeMethodInfoPtr_CanRetry_Public_Boolean_WebRequest_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000632C File Offset: 0x0000452C
		[CallerCount(0)]
		public unsafe static bool IsTransientError(WebRequest webRequest)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(webRequest));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExponentialBackOffRetryPolicy.NativeMethodInfoPtr_IsTransientError_Public_Static_Boolean_WebRequest_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000638C File Offset: 0x0000458C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1168948, RefRangeEnd = 1168949, XrefRangeStart = 1168947, XrefRangeEnd = 1168948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetDelayBeforeSendingSeconds(int sendCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sendCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExponentialBackOffRetryPolicy.NativeMethodInfoPtr_GetDelayBeforeSendingSeconds_Public_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x000063F0 File Offset: 0x000045F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168949, XrefRangeEnd = 1168950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExponentialBackOffRetryPolicy()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExponentialBackOffRetryPolicy>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExponentialBackOffRetryPolicy.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000643C File Offset: 0x0000463C
		[CallerCount(0)]
		public unsafe static bool _IsTransientError_g__IsServerErrorCode_9_0(long responseCode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref responseCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExponentialBackOffRetryPolicy.NativeMethodInfoPtr__IsTransientError_g__IsServerErrorCode_9_0_Internal_Static_Boolean_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00006490 File Offset: 0x00004690
		// Note: this type is marked as 'beforefieldinit'.
		static ExponentialBackOffRetryPolicy()
		{
			Il2CppClassPointerStore<ExponentialBackOffRetryPolicy>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "ExponentialBackOffRetryPolicy");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExponentialBackOffRetryPolicy>.NativeClassPtr);
			ExponentialBackOffRetryPolicy.NativeFieldInfoPtr_m_MaxTryCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExponentialBackOffRetryPolicy>.NativeClassPtr, "m_MaxTryCount");
			ExponentialBackOffRetryPolicy.NativeFieldInfoPtr_m_BaseDelaySeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExponentialBackOffRetryPolicy>.NativeClassPtr, "m_BaseDelaySeconds");
			ExponentialBackOffRetryPolicy.NativeMethodInfoPtr_get_MaxTryCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExponentialBackOffRetryPolicy>.NativeClassPtr, 100663384);
			ExponentialBackOffRetryPolicy.NativeMethodInfoPtr_get_BaseDelaySeconds_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExponentialBackOffRetryPolicy>.NativeClassPtr, 100663385);
			ExponentialBackOffRetryPolicy.NativeMethodInfoPtr_CanRetry_Public_Boolean_WebRequest_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExponentialBackOffRetryPolicy>.NativeClassPtr, 100663386);
			ExponentialBackOffRetryPolicy.NativeMethodInfoPtr_IsTransientError_Public_Static_Boolean_WebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExponentialBackOffRetryPolicy>.NativeClassPtr, 100663387);
			ExponentialBackOffRetryPolicy.NativeMethodInfoPtr_GetDelayBeforeSendingSeconds_Public_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExponentialBackOffRetryPolicy>.NativeClassPtr, 100663388);
			ExponentialBackOffRetryPolicy.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExponentialBackOffRetryPolicy>.NativeClassPtr, 100663389);
			ExponentialBackOffRetryPolicy.NativeMethodInfoPtr__IsTransientError_g__IsServerErrorCode_9_0_Internal_Static_Boolean_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExponentialBackOffRetryPolicy>.NativeClassPtr, 100663390);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000022DB File Offset: 0x000004DB
		public ExponentialBackOffRetryPolicy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00006574 File Offset: 0x00004774
		// (set) Token: 0x060000EB RID: 235 RVA: 0x0000659C File Offset: 0x0000479C
		public unsafe int m_MaxTryCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialBackOffRetryPolicy.NativeFieldInfoPtr_m_MaxTryCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialBackOffRetryPolicy.NativeFieldInfoPtr_m_MaxTryCount)) = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000EC RID: 236 RVA: 0x000065C0 File Offset: 0x000047C0
		// (set) Token: 0x060000ED RID: 237 RVA: 0x000065E8 File Offset: 0x000047E8
		public unsafe float m_BaseDelaySeconds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialBackOffRetryPolicy.NativeFieldInfoPtr_m_BaseDelaySeconds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialBackOffRetryPolicy.NativeFieldInfoPtr_m_BaseDelaySeconds)) = value;
			}
		}

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxTryCount;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeFieldInfoPtr_m_BaseDelaySeconds;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxTryCount_Public_get_Int32_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseDelaySeconds_Public_get_Single_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_CanRetry_Public_Boolean_WebRequest_Int32_0;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr_IsTransientError_Public_Static_Boolean_WebRequest_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr_GetDelayBeforeSendingSeconds_Public_Single_Int32_0;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr__IsTransientError_g__IsServerErrorCode_9_0_Internal_Static_Boolean_Int64_0;
	}
}
