using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Text
{
	// Token: 0x02000357 RID: 855
	public class EncodingProvider : Object
	{
		// Token: 0x0600283B RID: 10299 RVA: 0x000E6188 File Offset: 0x000E4388
		[CallerCount(0)]
		public unsafe virtual Encoding GetEncoding(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EncodingProvider.NativeMethodInfoPtr_GetEncoding_Public_Abstract_Virtual_New_Encoding_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x0600283C RID: 10300 RVA: 0x000E6200 File Offset: 0x000E4400
		[CallerCount(0)]
		public unsafe virtual Encoding GetEncoding(int codepage)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codepage;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EncodingProvider.NativeMethodInfoPtr_GetEncoding_Public_Abstract_Virtual_New_Encoding_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x0600283D RID: 10301 RVA: 0x000E6274 File Offset: 0x000E4474
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1303540, XrefRangeEnd = 1303544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Encoding GetEncoding(int codepage, EncoderFallback encoderFallback, DecoderFallback decoderFallback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codepage;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoderFallback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(decoderFallback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EncodingProvider.NativeMethodInfoPtr_GetEncoding_Public_Virtual_New_Encoding_Int32_EncoderFallback_DecoderFallback_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
		}

		// Token: 0x0600283E RID: 10302 RVA: 0x000E6318 File Offset: 0x000E4518
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1303554, RefRangeEnd = 1303555, XrefRangeStart = 1303544, XrefRangeEnd = 1303554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Encoding GetEncodingFromProvider(int codepage)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codepage;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncodingProvider.NativeMethodInfoPtr_GetEncodingFromProvider_Internal_Static_Encoding_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x0600283F RID: 10303 RVA: 0x000E6374 File Offset: 0x000E4574
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1303565, RefRangeEnd = 1303567, XrefRangeStart = 1303555, XrefRangeEnd = 1303565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Encoding GetEncodingFromProvider(string encodingName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(encodingName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncodingProvider.NativeMethodInfoPtr_GetEncodingFromProvider_Internal_Static_Encoding_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x06002840 RID: 10304 RVA: 0x000E63D4 File Offset: 0x000E45D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1303577, RefRangeEnd = 1303578, XrefRangeStart = 1303567, XrefRangeEnd = 1303577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Encoding GetEncodingFromProvider(int codepage, EncoderFallback enc, DecoderFallback dec)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codepage;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(enc);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dec);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncodingProvider.NativeMethodInfoPtr_GetEncodingFromProvider_Internal_Static_Encoding_Int32_EncoderFallback_DecoderFallback_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
		}

		// Token: 0x06002841 RID: 10305 RVA: 0x000E6460 File Offset: 0x000E4660
		// Note: this type is marked as 'beforefieldinit'.
		static EncodingProvider()
		{
			Il2CppClassPointerStore<EncodingProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Text", "EncodingProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EncodingProvider>.NativeClassPtr);
			EncodingProvider.NativeFieldInfoPtr_s_InternalSyncObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncodingProvider>.NativeClassPtr, "s_InternalSyncObject");
			EncodingProvider.NativeFieldInfoPtr_s_providers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncodingProvider>.NativeClassPtr, "s_providers");
			EncodingProvider.NativeMethodInfoPtr_GetEncoding_Public_Abstract_Virtual_New_Encoding_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncodingProvider>.NativeClassPtr, 100669104);
			EncodingProvider.NativeMethodInfoPtr_GetEncoding_Public_Abstract_Virtual_New_Encoding_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncodingProvider>.NativeClassPtr, 100669105);
			EncodingProvider.NativeMethodInfoPtr_GetEncoding_Public_Virtual_New_Encoding_Int32_EncoderFallback_DecoderFallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncodingProvider>.NativeClassPtr, 100669106);
			EncodingProvider.NativeMethodInfoPtr_GetEncodingFromProvider_Internal_Static_Encoding_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncodingProvider>.NativeClassPtr, 100669107);
			EncodingProvider.NativeMethodInfoPtr_GetEncodingFromProvider_Internal_Static_Encoding_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncodingProvider>.NativeClassPtr, 100669108);
			EncodingProvider.NativeMethodInfoPtr_GetEncodingFromProvider_Internal_Static_Encoding_Int32_EncoderFallback_DecoderFallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncodingProvider>.NativeClassPtr, 100669109);
		}

		// Token: 0x06002842 RID: 10306 RVA: 0x0000215C File Offset: 0x0000035C
		public EncodingProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06002843 RID: 10307 RVA: 0x000E6530 File Offset: 0x000E4730
		// (set) Token: 0x06002844 RID: 10308 RVA: 0x000E655B File Offset: 0x000E475B
		public unsafe static Object s_InternalSyncObject
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EncodingProvider.NativeFieldInfoPtr_s_InternalSyncObject, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EncodingProvider.NativeFieldInfoPtr_s_InternalSyncObject, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06002845 RID: 10309 RVA: 0x000E6570 File Offset: 0x000E4770
		// (set) Token: 0x06002846 RID: 10310 RVA: 0x000E659B File Offset: 0x000E479B
		public unsafe static Il2CppReferenceArray<EncodingProvider> s_providers
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EncodingProvider.NativeFieldInfoPtr_s_providers, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<EncodingProvider>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EncodingProvider.NativeFieldInfoPtr_s_providers, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400245A RID: 9306
		private static readonly IntPtr NativeFieldInfoPtr_s_InternalSyncObject;

		// Token: 0x0400245B RID: 9307
		private static readonly IntPtr NativeFieldInfoPtr_s_providers;

		// Token: 0x0400245C RID: 9308
		private static readonly IntPtr NativeMethodInfoPtr_GetEncoding_Public_Abstract_Virtual_New_Encoding_String_0;

		// Token: 0x0400245D RID: 9309
		private static readonly IntPtr NativeMethodInfoPtr_GetEncoding_Public_Abstract_Virtual_New_Encoding_Int32_0;

		// Token: 0x0400245E RID: 9310
		private static readonly IntPtr NativeMethodInfoPtr_GetEncoding_Public_Virtual_New_Encoding_Int32_EncoderFallback_DecoderFallback_0;

		// Token: 0x0400245F RID: 9311
		private static readonly IntPtr NativeMethodInfoPtr_GetEncodingFromProvider_Internal_Static_Encoding_Int32_0;

		// Token: 0x04002460 RID: 9312
		private static readonly IntPtr NativeMethodInfoPtr_GetEncodingFromProvider_Internal_Static_Encoding_String_0;

		// Token: 0x04002461 RID: 9313
		private static readonly IntPtr NativeMethodInfoPtr_GetEncodingFromProvider_Internal_Static_Encoding_Int32_EncoderFallback_DecoderFallback_0;
	}
}
