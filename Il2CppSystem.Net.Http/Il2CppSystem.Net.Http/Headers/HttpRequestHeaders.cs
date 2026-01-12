using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net.Http.Headers
{
	// Token: 0x0200003D RID: 61
	public sealed class HttpRequestHeaders : HttpHeaders
	{
		// Token: 0x06000309 RID: 777 RVA: 0x00010F20 File Offset: 0x0000F120
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130180, XrefRangeEnd = 1130184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpRequestHeaders()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpRequestHeaders>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpRequestHeaders.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000F1 RID: 241
		// (set) Token: 0x0600030A RID: 778 RVA: 0x00010F6C File Offset: 0x0000F16C
		public unsafe AuthenticationHeaderValue Authorization
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1130189, RefRangeEnd = 1130193, XrefRangeStart = 1130184, XrefRangeEnd = 1130189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpRequestHeaders.NativeMethodInfoPtr_set_Authorization_Public_set_Void_AuthenticationHeaderValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600030B RID: 779 RVA: 0x00010FC8 File Offset: 0x0000F1C8
		public unsafe HttpHeaderValueCollection<string> Connection
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130193, XrefRangeEnd = 1130198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpRequestHeaders.NativeMethodInfoPtr_get_Connection_Public_get_HttpHeaderValueCollection_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HttpHeaderValueCollection<string>>(intPtr3) : null;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600030C RID: 780 RVA: 0x00011020 File Offset: 0x0000F220
		public unsafe Nullable<bool> ConnectionClose
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130198, XrefRangeEnd = 1130227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpRequestHeaders.NativeMethodInfoPtr_get_ConnectionClose_Public_get_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<bool>(intPtr);
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0001106C File Offset: 0x0000F26C
		public unsafe Nullable<bool> ExpectContinue
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130227, XrefRangeEnd = 1130254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpRequestHeaders.NativeMethodInfoPtr_get_ExpectContinue_Public_get_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<bool>(intPtr);
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600030E RID: 782 RVA: 0x000110B8 File Offset: 0x0000F2B8
		public unsafe string Host
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1130259, RefRangeEnd = 1130260, XrefRangeStart = 1130254, XrefRangeEnd = 1130259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpRequestHeaders.NativeMethodInfoPtr_get_Host_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000F6 RID: 246
		// (set) Token: 0x0600030F RID: 783 RVA: 0x00011104 File Offset: 0x0000F304
		public unsafe Nullable<DateTimeOffset> IfModifiedSince
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1130269, RefRangeEnd = 1130270, XrefRangeStart = 1130260, XrefRangeEnd = 1130269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpRequestHeaders.NativeMethodInfoPtr_set_IfModifiedSince_Public_set_Void_Nullable_1_DateTimeOffset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000310 RID: 784 RVA: 0x00011164 File Offset: 0x0000F364
		public unsafe HttpHeaderValueCollection<TransferCodingHeaderValue> TransferEncoding
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130270, XrefRangeEnd = 1130275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpRequestHeaders.NativeMethodInfoPtr_get_TransferEncoding_Public_get_HttpHeaderValueCollection_1_TransferCodingHeaderValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HttpHeaderValueCollection<TransferCodingHeaderValue>>(intPtr3) : null;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000311 RID: 785 RVA: 0x000111BC File Offset: 0x0000F3BC
		public unsafe Nullable<bool> TransferEncodingChunked
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130275, XrefRangeEnd = 1130302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpRequestHeaders.NativeMethodInfoPtr_get_TransferEncodingChunked_Public_get_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<bool>(intPtr);
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000312 RID: 786 RVA: 0x00011208 File Offset: 0x0000F408
		public unsafe HttpHeaderValueCollection<ProductInfoHeaderValue> UserAgent
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1130307, RefRangeEnd = 1130308, XrefRangeStart = 1130302, XrefRangeEnd = 1130307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpRequestHeaders.NativeMethodInfoPtr_get_UserAgent_Public_get_HttpHeaderValueCollection_1_ProductInfoHeaderValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HttpHeaderValueCollection<ProductInfoHeaderValue>>(intPtr3) : null;
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00011260 File Offset: 0x0000F460
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1130326, RefRangeEnd = 1130327, XrefRangeStart = 1130308, XrefRangeEnd = 1130326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddHeaders(HttpRequestHeaders headers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(headers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpRequestHeaders.NativeMethodInfoPtr_AddHeaders_Internal_Void_HttpRequestHeaders_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000314 RID: 788 RVA: 0x000112BC File Offset: 0x0000F4BC
		// Note: this type is marked as 'beforefieldinit'.
		static HttpRequestHeaders()
		{
			Il2CppClassPointerStore<HttpRequestHeaders>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http.Headers", "HttpRequestHeaders");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpRequestHeaders>.NativeClassPtr);
			HttpRequestHeaders.NativeFieldInfoPtr_expectContinue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpRequestHeaders>.NativeClassPtr, "expectContinue");
			HttpRequestHeaders.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpRequestHeaders>.NativeClassPtr, 100663620);
			HttpRequestHeaders.NativeMethodInfoPtr_set_Authorization_Public_set_Void_AuthenticationHeaderValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpRequestHeaders>.NativeClassPtr, 100663621);
			HttpRequestHeaders.NativeMethodInfoPtr_get_Connection_Public_get_HttpHeaderValueCollection_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpRequestHeaders>.NativeClassPtr, 100663622);
			HttpRequestHeaders.NativeMethodInfoPtr_get_ConnectionClose_Public_get_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpRequestHeaders>.NativeClassPtr, 100663623);
			HttpRequestHeaders.NativeMethodInfoPtr_get_ExpectContinue_Public_get_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpRequestHeaders>.NativeClassPtr, 100663624);
			HttpRequestHeaders.NativeMethodInfoPtr_get_Host_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpRequestHeaders>.NativeClassPtr, 100663625);
			HttpRequestHeaders.NativeMethodInfoPtr_set_IfModifiedSince_Public_set_Void_Nullable_1_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpRequestHeaders>.NativeClassPtr, 100663626);
			HttpRequestHeaders.NativeMethodInfoPtr_get_TransferEncoding_Public_get_HttpHeaderValueCollection_1_TransferCodingHeaderValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpRequestHeaders>.NativeClassPtr, 100663627);
			HttpRequestHeaders.NativeMethodInfoPtr_get_TransferEncodingChunked_Public_get_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpRequestHeaders>.NativeClassPtr, 100663628);
			HttpRequestHeaders.NativeMethodInfoPtr_get_UserAgent_Public_get_HttpHeaderValueCollection_1_ProductInfoHeaderValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpRequestHeaders>.NativeClassPtr, 100663629);
			HttpRequestHeaders.NativeMethodInfoPtr_AddHeaders_Internal_Void_HttpRequestHeaders_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpRequestHeaders>.NativeClassPtr, 100663630);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0000EE0C File Offset: 0x0000D00C
		public HttpRequestHeaders(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000316 RID: 790 RVA: 0x000113DC File Offset: 0x0000F5DC
		// (set) Token: 0x06000317 RID: 791 RVA: 0x0001140E File Offset: 0x0000F60E
		public Nullable<bool> expectContinue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpRequestHeaders.NativeFieldInfoPtr_expectContinue);
				return new Nullable<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpRequestHeaders.NativeFieldInfoPtr_expectContinue), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000205 RID: 517
		private static readonly IntPtr NativeFieldInfoPtr_expectContinue;

		// Token: 0x04000206 RID: 518
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000207 RID: 519
		private static readonly IntPtr NativeMethodInfoPtr_set_Authorization_Public_set_Void_AuthenticationHeaderValue_0;

		// Token: 0x04000208 RID: 520
		private static readonly IntPtr NativeMethodInfoPtr_get_Connection_Public_get_HttpHeaderValueCollection_1_String_0;

		// Token: 0x04000209 RID: 521
		private static readonly IntPtr NativeMethodInfoPtr_get_ConnectionClose_Public_get_Nullable_1_Boolean_0;

		// Token: 0x0400020A RID: 522
		private static readonly IntPtr NativeMethodInfoPtr_get_ExpectContinue_Public_get_Nullable_1_Boolean_0;

		// Token: 0x0400020B RID: 523
		private static readonly IntPtr NativeMethodInfoPtr_get_Host_Public_get_String_0;

		// Token: 0x0400020C RID: 524
		private static readonly IntPtr NativeMethodInfoPtr_set_IfModifiedSince_Public_set_Void_Nullable_1_DateTimeOffset_0;

		// Token: 0x0400020D RID: 525
		private static readonly IntPtr NativeMethodInfoPtr_get_TransferEncoding_Public_get_HttpHeaderValueCollection_1_TransferCodingHeaderValue_0;

		// Token: 0x0400020E RID: 526
		private static readonly IntPtr NativeMethodInfoPtr_get_TransferEncodingChunked_Public_get_Nullable_1_Boolean_0;

		// Token: 0x0400020F RID: 527
		private static readonly IntPtr NativeMethodInfoPtr_get_UserAgent_Public_get_HttpHeaderValueCollection_1_ProductInfoHeaderValue_0;

		// Token: 0x04000210 RID: 528
		private static readonly IntPtr NativeMethodInfoPtr_AddHeaders_Internal_Void_HttpRequestHeaders_0;

		// Token: 0x0200003E RID: 62
		[ObfuscatedName("System.Net.Http.Headers.HttpRequestHeaders/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique : Object
		{
			// Token: 0x06000318 RID: 792 RVA: 0x00011444 File Offset: 0x0000F644
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000319 RID: 793 RVA: 0x00011490 File Offset: 0x0000F690
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130169, XrefRangeEnd = 1130172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _get_ConnectionClose_b__19_0(string l)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(l);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeMethodInfoPtr__get_ConnectionClose_b__19_0_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600031A RID: 794 RVA: 0x000114F8 File Offset: 0x0000F6F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130172, XrefRangeEnd = 1130176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _get_ExpectContinue_b__29_0(TransferCodingHeaderValue l)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(l);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeMethodInfoPtr__get_ExpectContinue_b__29_0_Internal_Boolean_TransferCodingHeaderValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600031B RID: 795 RVA: 0x00011560 File Offset: 0x0000F760
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130176, XrefRangeEnd = 1130180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _get_TransferEncodingChunked_b__71_0(TransferCodingHeaderValue l)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(l);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeMethodInfoPtr__get_TransferEncodingChunked_b__71_0_Internal_Boolean_TransferCodingHeaderValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600031C RID: 796 RVA: 0x000115C8 File Offset: 0x0000F7C8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique()
			{
				Il2CppClassPointerStore<HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpRequestHeaders>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique>.NativeClassPtr);
				HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique>.NativeClassPtr, "<>9");
				HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeFieldInfoPtr___9__19_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique>.NativeClassPtr, "<>9__19_0");
				HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeFieldInfoPtr___9__29_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique>.NativeClassPtr, "<>9__29_0");
				HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeFieldInfoPtr___9__71_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique>.NativeClassPtr, "<>9__71_0");
				HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique>.NativeClassPtr, 100663632);
				HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeMethodInfoPtr__get_ConnectionClose_b__19_0_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique>.NativeClassPtr, 100663633);
				HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeMethodInfoPtr__get_ExpectContinue_b__29_0_Internal_Boolean_TransferCodingHeaderValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique>.NativeClassPtr, 100663634);
				HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeMethodInfoPtr__get_TransferEncodingChunked_b__71_0_Internal_Boolean_TransferCodingHeaderValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique>.NativeClassPtr, 100663635);
			}

			// Token: 0x0600031D RID: 797 RVA: 0x00002823 File Offset: 0x00000A23
			public ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000FA RID: 250
			// (get) Token: 0x0600031E RID: 798 RVA: 0x00011694 File Offset: 0x0000F894
			// (set) Token: 0x0600031F RID: 799 RVA: 0x000116BF File Offset: 0x0000F8BF
			public unsafe static HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000FB RID: 251
			// (get) Token: 0x06000320 RID: 800 RVA: 0x000116D4 File Offset: 0x0000F8D4
			// (set) Token: 0x06000321 RID: 801 RVA: 0x000116FF File Offset: 0x0000F8FF
			public unsafe static Predicate<string> __9__19_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeFieldInfoPtr___9__19_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeFieldInfoPtr___9__19_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000FC RID: 252
			// (get) Token: 0x06000322 RID: 802 RVA: 0x00011714 File Offset: 0x0000F914
			// (set) Token: 0x06000323 RID: 803 RVA: 0x0001173F File Offset: 0x0000F93F
			public unsafe static Predicate<TransferCodingHeaderValue> __9__29_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeFieldInfoPtr___9__29_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<TransferCodingHeaderValue>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeFieldInfoPtr___9__29_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000FD RID: 253
			// (get) Token: 0x06000324 RID: 804 RVA: 0x00011754 File Offset: 0x0000F954
			// (set) Token: 0x06000325 RID: 805 RVA: 0x0001177F File Offset: 0x0000F97F
			public unsafe static Predicate<TransferCodingHeaderValue> __9__71_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeFieldInfoPtr___9__71_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<TransferCodingHeaderValue>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(HttpRequestHeaders.ObjectCompilerGeneratedNPrivateSealedObPr1StTrPr1TrPr1Unique.NativeFieldInfoPtr___9__71_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000211 RID: 529
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000212 RID: 530
			private static readonly IntPtr NativeFieldInfoPtr___9__19_0;

			// Token: 0x04000213 RID: 531
			private static readonly IntPtr NativeFieldInfoPtr___9__29_0;

			// Token: 0x04000214 RID: 532
			private static readonly IntPtr NativeFieldInfoPtr___9__71_0;

			// Token: 0x04000215 RID: 533
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000216 RID: 534
			private static readonly IntPtr NativeMethodInfoPtr__get_ConnectionClose_b__19_0_Internal_Boolean_String_0;

			// Token: 0x04000217 RID: 535
			private static readonly IntPtr NativeMethodInfoPtr__get_ExpectContinue_b__29_0_Internal_Boolean_TransferCodingHeaderValue_0;

			// Token: 0x04000218 RID: 536
			private static readonly IntPtr NativeMethodInfoPtr__get_TransferEncodingChunked_b__71_0_Internal_Boolean_TransferCodingHeaderValue_0;
		}
	}
}
