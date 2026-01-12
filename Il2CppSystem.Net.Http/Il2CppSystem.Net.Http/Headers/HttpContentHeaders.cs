using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net.Http.Headers
{
	// Token: 0x02000032 RID: 50
	public sealed class HttpContentHeaders : HttpHeaders
	{
		// Token: 0x060002A5 RID: 677 RVA: 0x0000EC14 File Offset: 0x0000CE14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129692, XrefRangeEnd = 1129697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpContentHeaders(HttpContent content)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpContentHeaders>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContentHeaders.NativeMethodInfoPtr__ctor_Internal_Void_HttpContent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x0000EC78 File Offset: 0x0000CE78
		public unsafe Nullable<long> ContentLength
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1129709, RefRangeEnd = 1129711, XrefRangeStart = 1129697, XrefRangeEnd = 1129709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContentHeaders.NativeMethodInfoPtr_get_ContentLength_Public_get_Nullable_1_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<long>(intPtr);
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000ECC4 File Offset: 0x0000CEC4
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x0000ED1C File Offset: 0x0000CF1C
		public unsafe MediaTypeHeaderValue ContentType
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1129716, RefRangeEnd = 1129718, XrefRangeStart = 1129711, XrefRangeEnd = 1129716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContentHeaders.NativeMethodInfoPtr_get_ContentType_Public_get_MediaTypeHeaderValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaTypeHeaderValue>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1129723, RefRangeEnd = 1129725, XrefRangeStart = 1129718, XrefRangeEnd = 1129723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContentHeaders.NativeMethodInfoPtr_set_ContentType_Public_set_Void_MediaTypeHeaderValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000ED78 File Offset: 0x0000CF78
		// Note: this type is marked as 'beforefieldinit'.
		static HttpContentHeaders()
		{
			Il2CppClassPointerStore<HttpContentHeaders>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http.Headers", "HttpContentHeaders");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpContentHeaders>.NativeClassPtr);
			HttpContentHeaders.NativeFieldInfoPtr_content = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContentHeaders>.NativeClassPtr, "content");
			HttpContentHeaders.NativeMethodInfoPtr__ctor_Internal_Void_HttpContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContentHeaders>.NativeClassPtr, 100663568);
			HttpContentHeaders.NativeMethodInfoPtr_get_ContentLength_Public_get_Nullable_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContentHeaders>.NativeClassPtr, 100663569);
			HttpContentHeaders.NativeMethodInfoPtr_get_ContentType_Public_get_MediaTypeHeaderValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContentHeaders>.NativeClassPtr, 100663570);
			HttpContentHeaders.NativeMethodInfoPtr_set_ContentType_Public_set_Void_MediaTypeHeaderValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContentHeaders>.NativeClassPtr, 100663571);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000EE0C File Offset: 0x0000D00C
		public HttpContentHeaders(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000EE18 File Offset: 0x0000D018
		// (set) Token: 0x060002AC RID: 684 RVA: 0x0000EE4C File Offset: 0x0000D04C
		public unsafe HttpContent content
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContentHeaders.NativeFieldInfoPtr_content);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpContent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContentHeaders.NativeFieldInfoPtr_content), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001B7 RID: 439
		private static readonly IntPtr NativeFieldInfoPtr_content;

		// Token: 0x040001B8 RID: 440
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_HttpContent_0;

		// Token: 0x040001B9 RID: 441
		private static readonly IntPtr NativeMethodInfoPtr_get_ContentLength_Public_get_Nullable_1_Int64_0;

		// Token: 0x040001BA RID: 442
		private static readonly IntPtr NativeMethodInfoPtr_get_ContentType_Public_get_MediaTypeHeaderValue_0;

		// Token: 0x040001BB RID: 443
		private static readonly IntPtr NativeMethodInfoPtr_set_ContentType_Public_set_Void_MediaTypeHeaderValue_0;
	}
}
