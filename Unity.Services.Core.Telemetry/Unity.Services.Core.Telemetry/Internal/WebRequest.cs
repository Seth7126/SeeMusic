using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000025 RID: 37
	public sealed class WebRequest : ValueType
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600011D RID: 285 RVA: 0x000073A4 File Offset: 0x000055A4
		public unsafe bool IsSuccess
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 934306, RefRangeEnd = 934311, XrefRangeStart = 934306, XrefRangeEnd = 934311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.NativeMethodInfoPtr_get_IsSuccess_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000073FC File Offset: 0x000055FC
		// Note: this type is marked as 'beforefieldinit'.
		static WebRequest()
		{
			Il2CppClassPointerStore<WebRequest>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "WebRequest");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebRequest>.NativeClassPtr);
			WebRequest.NativeFieldInfoPtr_Result = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, "Result");
			WebRequest.NativeFieldInfoPtr_ErrorMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, "ErrorMessage");
			WebRequest.NativeFieldInfoPtr_ErrorBody = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, "ErrorBody");
			WebRequest.NativeFieldInfoPtr_ResponseCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, "ResponseCode");
			WebRequest.NativeMethodInfoPtr_get_IsSuccess_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100663406);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00003C67 File Offset: 0x00001E67
		public WebRequest(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00007490 File Offset: 0x00005690
		public WebRequest()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebRequest>.NativeClassPtr))
		{
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000121 RID: 289 RVA: 0x000074A4 File Offset: 0x000056A4
		// (set) Token: 0x06000122 RID: 290 RVA: 0x000074CC File Offset: 0x000056CC
		public unsafe WebRequestResult Result
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.NativeFieldInfoPtr_Result);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.NativeFieldInfoPtr_Result)) = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000123 RID: 291 RVA: 0x000074F0 File Offset: 0x000056F0
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00007519 File Offset: 0x00005719
		public unsafe string ErrorMessage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.NativeFieldInfoPtr_ErrorMessage);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.NativeFieldInfoPtr_ErrorMessage), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00007540 File Offset: 0x00005740
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00007569 File Offset: 0x00005769
		public unsafe string ErrorBody
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.NativeFieldInfoPtr_ErrorBody);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.NativeFieldInfoPtr_ErrorBody), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00007590 File Offset: 0x00005790
		// (set) Token: 0x06000128 RID: 296 RVA: 0x000075B8 File Offset: 0x000057B8
		public unsafe long ResponseCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.NativeFieldInfoPtr_ResponseCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.NativeFieldInfoPtr_ResponseCode)) = value;
			}
		}

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeFieldInfoPtr_Result;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeFieldInfoPtr_ErrorMessage;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeFieldInfoPtr_ErrorBody;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeFieldInfoPtr_ResponseCode;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSuccess_Public_get_Boolean_0;
	}
}
