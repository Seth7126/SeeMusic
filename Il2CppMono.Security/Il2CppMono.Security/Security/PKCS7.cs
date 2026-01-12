using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMono.Security.X509;
using Il2CppSystem;
using Il2CppSystem.Collections;

namespace Il2CppMono.Security
{
	// Token: 0x02000006 RID: 6
	public sealed class PKCS7 : Object
	{
		// Token: 0x06000032 RID: 50 RVA: 0x000032D4 File Offset: 0x000014D4
		// Note: this type is marked as 'beforefieldinit'.
		static PKCS7()
		{
			Il2CppClassPointerStore<PKCS7>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security", "PKCS7");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PKCS7>.NativeClassPtr);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002190 File Offset: 0x00000390
		public PKCS7(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x02000007 RID: 7
		public class ContentInfo : Object
		{
			// Token: 0x06000034 RID: 52 RVA: 0x000032FC File Offset: 0x000014FC
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1101541, RefRangeEnd = 1101547, XrefRangeStart = 1101533, XrefRangeEnd = 1101541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ContentInfo()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PKCS7.ContentInfo>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.ContentInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000035 RID: 53 RVA: 0x00003348 File Offset: 0x00001548
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1101547, XrefRangeEnd = 1101549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ContentInfo(string oid)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PKCS7.ContentInfo>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(oid);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.ContentInfo.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000036 RID: 54 RVA: 0x000033AC File Offset: 0x000015AC
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1101555, RefRangeEnd = 1101561, XrefRangeStart = 1101549, XrefRangeEnd = 1101555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ContentInfo(Il2CppStructArray<byte> data)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PKCS7.ContentInfo>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.ContentInfo.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000037 RID: 55 RVA: 0x00003410 File Offset: 0x00001610
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1101569, RefRangeEnd = 1101573, XrefRangeStart = 1101561, XrefRangeEnd = 1101569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ContentInfo(ASN1 asn1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PKCS7.ContentInfo>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(asn1);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.ContentInfo.NativeMethodInfoPtr__ctor_Public_Void_ASN1_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x06000038 RID: 56 RVA: 0x00003474 File Offset: 0x00001674
			public unsafe ASN1 ASN1
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1101573, XrefRangeEnd = 1101574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.ContentInfo.NativeMethodInfoPtr_get_ASN1_Public_get_ASN1_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ASN1>(intPtr3) : null;
				}
			}

			// Token: 0x1700000C RID: 12
			// (get) Token: 0x06000039 RID: 57 RVA: 0x000034CC File Offset: 0x000016CC
			// (set) Token: 0x0600003A RID: 58 RVA: 0x00003524 File Offset: 0x00001724
			public unsafe ASN1 Content
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.ContentInfo.NativeMethodInfoPtr_get_Content_Public_get_ASN1_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ASN1>(intPtr3) : null;
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.ContentInfo.NativeMethodInfoPtr_set_Content_Public_set_Void_ASN1_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x0600003B RID: 59 RVA: 0x00003580 File Offset: 0x00001780
			// (set) Token: 0x0600003C RID: 60 RVA: 0x000035CC File Offset: 0x000017CC
			public unsafe string ContentType
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.ContentInfo.NativeMethodInfoPtr_get_ContentType_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.ContentInfo.NativeMethodInfoPtr_set_ContentType_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x0600003D RID: 61 RVA: 0x00003628 File Offset: 0x00001828
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1101593, RefRangeEnd = 1101599, XrefRangeStart = 1101574, XrefRangeEnd = 1101593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ASN1 GetASN1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.ContentInfo.NativeMethodInfoPtr_GetASN1_Internal_ASN1_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ASN1>(intPtr3) : null;
			}

			// Token: 0x0600003E RID: 62 RVA: 0x00003680 File Offset: 0x00001880
			// Note: this type is marked as 'beforefieldinit'.
			static ContentInfo()
			{
				Il2CppClassPointerStore<PKCS7.ContentInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PKCS7>.NativeClassPtr, "ContentInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PKCS7.ContentInfo>.NativeClassPtr);
				PKCS7.ContentInfo.NativeFieldInfoPtr_contentType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.ContentInfo>.NativeClassPtr, "contentType");
				PKCS7.ContentInfo.NativeFieldInfoPtr_content = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.ContentInfo>.NativeClassPtr, "content");
				PKCS7.ContentInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.ContentInfo>.NativeClassPtr, 100663331);
				PKCS7.ContentInfo.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.ContentInfo>.NativeClassPtr, 100663332);
				PKCS7.ContentInfo.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.ContentInfo>.NativeClassPtr, 100663333);
				PKCS7.ContentInfo.NativeMethodInfoPtr__ctor_Public_Void_ASN1_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.ContentInfo>.NativeClassPtr, 100663334);
				PKCS7.ContentInfo.NativeMethodInfoPtr_get_ASN1_Public_get_ASN1_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.ContentInfo>.NativeClassPtr, 100663335);
				PKCS7.ContentInfo.NativeMethodInfoPtr_get_Content_Public_get_ASN1_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.ContentInfo>.NativeClassPtr, 100663336);
				PKCS7.ContentInfo.NativeMethodInfoPtr_set_Content_Public_set_Void_ASN1_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.ContentInfo>.NativeClassPtr, 100663337);
				PKCS7.ContentInfo.NativeMethodInfoPtr_get_ContentType_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.ContentInfo>.NativeClassPtr, 100663338);
				PKCS7.ContentInfo.NativeMethodInfoPtr_set_ContentType_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.ContentInfo>.NativeClassPtr, 100663339);
				PKCS7.ContentInfo.NativeMethodInfoPtr_GetASN1_Internal_ASN1_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.ContentInfo>.NativeClassPtr, 100663340);
			}

			// Token: 0x0600003F RID: 63 RVA: 0x00002190 File Offset: 0x00000390
			public ContentInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000009 RID: 9
			// (get) Token: 0x06000040 RID: 64 RVA: 0x0000379C File Offset: 0x0000199C
			// (set) Token: 0x06000041 RID: 65 RVA: 0x000037C5 File Offset: 0x000019C5
			public unsafe string contentType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.ContentInfo.NativeFieldInfoPtr_contentType);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.ContentInfo.NativeFieldInfoPtr_contentType), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x06000042 RID: 66 RVA: 0x000037EC File Offset: 0x000019EC
			// (set) Token: 0x06000043 RID: 67 RVA: 0x00003820 File Offset: 0x00001A20
			public unsafe ASN1 content
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.ContentInfo.NativeFieldInfoPtr_content);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ASN1>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.ContentInfo.NativeFieldInfoPtr_content), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000026 RID: 38
			private static readonly IntPtr NativeFieldInfoPtr_contentType;

			// Token: 0x04000027 RID: 39
			private static readonly IntPtr NativeFieldInfoPtr_content;

			// Token: 0x04000028 RID: 40
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000029 RID: 41
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

			// Token: 0x0400002A RID: 42
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0;

			// Token: 0x0400002B RID: 43
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ASN1_0;

			// Token: 0x0400002C RID: 44
			private static readonly IntPtr NativeMethodInfoPtr_get_ASN1_Public_get_ASN1_0;

			// Token: 0x0400002D RID: 45
			private static readonly IntPtr NativeMethodInfoPtr_get_Content_Public_get_ASN1_0;

			// Token: 0x0400002E RID: 46
			private static readonly IntPtr NativeMethodInfoPtr_set_Content_Public_set_Void_ASN1_0;

			// Token: 0x0400002F RID: 47
			private static readonly IntPtr NativeMethodInfoPtr_get_ContentType_Public_get_String_0;

			// Token: 0x04000030 RID: 48
			private static readonly IntPtr NativeMethodInfoPtr_set_ContentType_Public_set_Void_String_0;

			// Token: 0x04000031 RID: 49
			private static readonly IntPtr NativeMethodInfoPtr_GetASN1_Internal_ASN1_0;
		}

		// Token: 0x02000008 RID: 8
		public class EncryptedData : Object
		{
			// Token: 0x06000044 RID: 68 RVA: 0x00003848 File Offset: 0x00001A48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1101599, XrefRangeEnd = 1101600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EncryptedData()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PKCS7.EncryptedData>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.EncryptedData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000045 RID: 69 RVA: 0x00003894 File Offset: 0x00001A94
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1101670, RefRangeEnd = 1101671, XrefRangeStart = 1101600, XrefRangeEnd = 1101670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EncryptedData(ASN1 asn1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PKCS7.EncryptedData>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(asn1);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.EncryptedData.NativeMethodInfoPtr__ctor_Public_Void_ASN1_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000012 RID: 18
			// (get) Token: 0x06000046 RID: 70 RVA: 0x000038F8 File Offset: 0x00001AF8
			public unsafe PKCS7.ContentInfo EncryptionAlgorithm
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.EncryptedData.NativeMethodInfoPtr_get_EncryptionAlgorithm_Public_get_ContentInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<PKCS7.ContentInfo>(intPtr3) : null;
				}
			}

			// Token: 0x17000013 RID: 19
			// (get) Token: 0x06000047 RID: 71 RVA: 0x00003950 File Offset: 0x00001B50
			public unsafe Il2CppStructArray<byte> EncryptedContent
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1101671, XrefRangeEnd = 1101674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.EncryptedData.NativeMethodInfoPtr_get_EncryptedContent_Public_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
				}
			}

			// Token: 0x06000048 RID: 72 RVA: 0x000039A8 File Offset: 0x00001BA8
			// Note: this type is marked as 'beforefieldinit'.
			static EncryptedData()
			{
				Il2CppClassPointerStore<PKCS7.EncryptedData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PKCS7>.NativeClassPtr, "EncryptedData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PKCS7.EncryptedData>.NativeClassPtr);
				PKCS7.EncryptedData.NativeFieldInfoPtr__version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.EncryptedData>.NativeClassPtr, "_version");
				PKCS7.EncryptedData.NativeFieldInfoPtr__content = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.EncryptedData>.NativeClassPtr, "_content");
				PKCS7.EncryptedData.NativeFieldInfoPtr__encryptionAlgorithm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.EncryptedData>.NativeClassPtr, "_encryptionAlgorithm");
				PKCS7.EncryptedData.NativeFieldInfoPtr__encrypted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.EncryptedData>.NativeClassPtr, "_encrypted");
				PKCS7.EncryptedData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.EncryptedData>.NativeClassPtr, 100663341);
				PKCS7.EncryptedData.NativeMethodInfoPtr__ctor_Public_Void_ASN1_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.EncryptedData>.NativeClassPtr, 100663342);
				PKCS7.EncryptedData.NativeMethodInfoPtr_get_EncryptionAlgorithm_Public_get_ContentInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.EncryptedData>.NativeClassPtr, 100663343);
				PKCS7.EncryptedData.NativeMethodInfoPtr_get_EncryptedContent_Public_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.EncryptedData>.NativeClassPtr, 100663344);
			}

			// Token: 0x06000049 RID: 73 RVA: 0x00002190 File Offset: 0x00000390
			public EncryptedData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700000E RID: 14
			// (get) Token: 0x0600004A RID: 74 RVA: 0x00003A74 File Offset: 0x00001C74
			// (set) Token: 0x0600004B RID: 75 RVA: 0x00003A9C File Offset: 0x00001C9C
			public unsafe byte _version
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.EncryptedData.NativeFieldInfoPtr__version);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.EncryptedData.NativeFieldInfoPtr__version)) = value;
				}
			}

			// Token: 0x1700000F RID: 15
			// (get) Token: 0x0600004C RID: 76 RVA: 0x00003AC0 File Offset: 0x00001CC0
			// (set) Token: 0x0600004D RID: 77 RVA: 0x00003AF4 File Offset: 0x00001CF4
			public unsafe PKCS7.ContentInfo _content
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.EncryptedData.NativeFieldInfoPtr__content);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PKCS7.ContentInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.EncryptedData.NativeFieldInfoPtr__content), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x0600004E RID: 78 RVA: 0x00003B1C File Offset: 0x00001D1C
			// (set) Token: 0x0600004F RID: 79 RVA: 0x00003B50 File Offset: 0x00001D50
			public unsafe PKCS7.ContentInfo _encryptionAlgorithm
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.EncryptedData.NativeFieldInfoPtr__encryptionAlgorithm);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PKCS7.ContentInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.EncryptedData.NativeFieldInfoPtr__encryptionAlgorithm), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x06000050 RID: 80 RVA: 0x00003B78 File Offset: 0x00001D78
			// (set) Token: 0x06000051 RID: 81 RVA: 0x00003BAC File Offset: 0x00001DAC
			public unsafe Il2CppStructArray<byte> _encrypted
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.EncryptedData.NativeFieldInfoPtr__encrypted);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.EncryptedData.NativeFieldInfoPtr__encrypted), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000032 RID: 50
			private static readonly IntPtr NativeFieldInfoPtr__version;

			// Token: 0x04000033 RID: 51
			private static readonly IntPtr NativeFieldInfoPtr__content;

			// Token: 0x04000034 RID: 52
			private static readonly IntPtr NativeFieldInfoPtr__encryptionAlgorithm;

			// Token: 0x04000035 RID: 53
			private static readonly IntPtr NativeFieldInfoPtr__encrypted;

			// Token: 0x04000036 RID: 54
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000037 RID: 55
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ASN1_0;

			// Token: 0x04000038 RID: 56
			private static readonly IntPtr NativeMethodInfoPtr_get_EncryptionAlgorithm_Public_get_ContentInfo_0;

			// Token: 0x04000039 RID: 57
			private static readonly IntPtr NativeMethodInfoPtr_get_EncryptedContent_Public_get_Il2CppStructArray_1_Byte_0;
		}

		// Token: 0x02000009 RID: 9
		public class SignedData : Object
		{
			// Token: 0x06000052 RID: 82 RVA: 0x00003BD4 File Offset: 0x00001DD4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1101771, RefRangeEnd = 1101772, XrefRangeStart = 1101674, XrefRangeEnd = 1101771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SignedData(ASN1 asn1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PKCS7.SignedData>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(asn1);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.SignedData.NativeMethodInfoPtr__ctor_Public_Void_ASN1_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x06000053 RID: 83 RVA: 0x00003C38 File Offset: 0x00001E38
			public unsafe X509CertificateCollection Certificates
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.SignedData.NativeMethodInfoPtr_get_Certificates_Public_get_X509CertificateCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509CertificateCollection>(intPtr3) : null;
				}
			}

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x06000054 RID: 84 RVA: 0x00003C90 File Offset: 0x00001E90
			public unsafe PKCS7.ContentInfo ContentInfo
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.SignedData.NativeMethodInfoPtr_get_ContentInfo_Public_get_ContentInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<PKCS7.ContentInfo>(intPtr3) : null;
				}
			}

			// Token: 0x1700001D RID: 29
			// (set) Token: 0x06000055 RID: 85 RVA: 0x00003CE8 File Offset: 0x00001EE8
			public unsafe string HashName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1101772, XrefRangeEnd = 1101775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.SignedData.NativeMethodInfoPtr_set_HashName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x06000056 RID: 86 RVA: 0x00003D44 File Offset: 0x00001F44
			public unsafe PKCS7.SignerInfo SignerInfo
			{
				[CallerCount(12)]
				[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.SignedData.NativeMethodInfoPtr_get_SignerInfo_Public_get_SignerInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<PKCS7.SignerInfo>(intPtr3) : null;
				}
			}

			// Token: 0x06000057 RID: 87 RVA: 0x00003D9C File Offset: 0x00001F9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1101775, XrefRangeEnd = 1101790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string OidToName(string oid)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(oid);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.SignedData.NativeMethodInfoPtr_OidToName_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000058 RID: 88 RVA: 0x00003E00 File Offset: 0x00002000
			// Note: this type is marked as 'beforefieldinit'.
			static SignedData()
			{
				Il2CppClassPointerStore<PKCS7.SignedData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PKCS7>.NativeClassPtr, "SignedData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PKCS7.SignedData>.NativeClassPtr);
				PKCS7.SignedData.NativeFieldInfoPtr_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.SignedData>.NativeClassPtr, "version");
				PKCS7.SignedData.NativeFieldInfoPtr_hashAlgorithm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.SignedData>.NativeClassPtr, "hashAlgorithm");
				PKCS7.SignedData.NativeFieldInfoPtr_contentInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.SignedData>.NativeClassPtr, "contentInfo");
				PKCS7.SignedData.NativeFieldInfoPtr_certs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.SignedData>.NativeClassPtr, "certs");
				PKCS7.SignedData.NativeFieldInfoPtr_crls = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.SignedData>.NativeClassPtr, "crls");
				PKCS7.SignedData.NativeFieldInfoPtr_signerInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.SignedData>.NativeClassPtr, "signerInfo");
				PKCS7.SignedData.NativeFieldInfoPtr_mda = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.SignedData>.NativeClassPtr, "mda");
				PKCS7.SignedData.NativeMethodInfoPtr__ctor_Public_Void_ASN1_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.SignedData>.NativeClassPtr, 100663345);
				PKCS7.SignedData.NativeMethodInfoPtr_get_Certificates_Public_get_X509CertificateCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.SignedData>.NativeClassPtr, 100663346);
				PKCS7.SignedData.NativeMethodInfoPtr_get_ContentInfo_Public_get_ContentInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.SignedData>.NativeClassPtr, 100663347);
				PKCS7.SignedData.NativeMethodInfoPtr_set_HashName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.SignedData>.NativeClassPtr, 100663348);
				PKCS7.SignedData.NativeMethodInfoPtr_get_SignerInfo_Public_get_SignerInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.SignedData>.NativeClassPtr, 100663349);
				PKCS7.SignedData.NativeMethodInfoPtr_OidToName_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.SignedData>.NativeClassPtr, 100663350);
			}

			// Token: 0x06000059 RID: 89 RVA: 0x00002190 File Offset: 0x00000390
			public SignedData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x0600005A RID: 90 RVA: 0x00003F30 File Offset: 0x00002130
			// (set) Token: 0x0600005B RID: 91 RVA: 0x00003F58 File Offset: 0x00002158
			public unsafe byte version
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignedData.NativeFieldInfoPtr_version);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignedData.NativeFieldInfoPtr_version)) = value;
				}
			}

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x0600005C RID: 92 RVA: 0x00003F7C File Offset: 0x0000217C
			// (set) Token: 0x0600005D RID: 93 RVA: 0x00003FA5 File Offset: 0x000021A5
			public unsafe string hashAlgorithm
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignedData.NativeFieldInfoPtr_hashAlgorithm);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignedData.NativeFieldInfoPtr_hashAlgorithm), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x0600005E RID: 94 RVA: 0x00003FCC File Offset: 0x000021CC
			// (set) Token: 0x0600005F RID: 95 RVA: 0x00004000 File Offset: 0x00002200
			public unsafe PKCS7.ContentInfo contentInfo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignedData.NativeFieldInfoPtr_contentInfo);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PKCS7.ContentInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignedData.NativeFieldInfoPtr_contentInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x06000060 RID: 96 RVA: 0x00004028 File Offset: 0x00002228
			// (set) Token: 0x06000061 RID: 97 RVA: 0x0000405C File Offset: 0x0000225C
			public unsafe X509CertificateCollection certs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignedData.NativeFieldInfoPtr_certs);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509CertificateCollection>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignedData.NativeFieldInfoPtr_certs), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x06000062 RID: 98 RVA: 0x00004084 File Offset: 0x00002284
			// (set) Token: 0x06000063 RID: 99 RVA: 0x000040B8 File Offset: 0x000022B8
			public unsafe ArrayList crls
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignedData.NativeFieldInfoPtr_crls);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignedData.NativeFieldInfoPtr_crls), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x06000064 RID: 100 RVA: 0x000040E0 File Offset: 0x000022E0
			// (set) Token: 0x06000065 RID: 101 RVA: 0x00004114 File Offset: 0x00002314
			public unsafe PKCS7.SignerInfo signerInfo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignedData.NativeFieldInfoPtr_signerInfo);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PKCS7.SignerInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignedData.NativeFieldInfoPtr_signerInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x06000066 RID: 102 RVA: 0x0000413C File Offset: 0x0000233C
			// (set) Token: 0x06000067 RID: 103 RVA: 0x00004164 File Offset: 0x00002364
			public unsafe bool mda
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignedData.NativeFieldInfoPtr_mda);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignedData.NativeFieldInfoPtr_mda)) = value;
				}
			}

			// Token: 0x0400003A RID: 58
			private static readonly IntPtr NativeFieldInfoPtr_version;

			// Token: 0x0400003B RID: 59
			private static readonly IntPtr NativeFieldInfoPtr_hashAlgorithm;

			// Token: 0x0400003C RID: 60
			private static readonly IntPtr NativeFieldInfoPtr_contentInfo;

			// Token: 0x0400003D RID: 61
			private static readonly IntPtr NativeFieldInfoPtr_certs;

			// Token: 0x0400003E RID: 62
			private static readonly IntPtr NativeFieldInfoPtr_crls;

			// Token: 0x0400003F RID: 63
			private static readonly IntPtr NativeFieldInfoPtr_signerInfo;

			// Token: 0x04000040 RID: 64
			private static readonly IntPtr NativeFieldInfoPtr_mda;

			// Token: 0x04000041 RID: 65
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ASN1_0;

			// Token: 0x04000042 RID: 66
			private static readonly IntPtr NativeMethodInfoPtr_get_Certificates_Public_get_X509CertificateCollection_0;

			// Token: 0x04000043 RID: 67
			private static readonly IntPtr NativeMethodInfoPtr_get_ContentInfo_Public_get_ContentInfo_0;

			// Token: 0x04000044 RID: 68
			private static readonly IntPtr NativeMethodInfoPtr_set_HashName_Public_set_Void_String_0;

			// Token: 0x04000045 RID: 69
			private static readonly IntPtr NativeMethodInfoPtr_get_SignerInfo_Public_get_SignerInfo_0;

			// Token: 0x04000046 RID: 70
			private static readonly IntPtr NativeMethodInfoPtr_OidToName_Internal_String_String_0;
		}

		// Token: 0x0200000A RID: 10
		public class SignerInfo : Object
		{
			// Token: 0x06000068 RID: 104 RVA: 0x00004188 File Offset: 0x00002388
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1101801, RefRangeEnd = 1101803, XrefRangeStart = 1101790, XrefRangeEnd = 1101801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SignerInfo()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.SignerInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000069 RID: 105 RVA: 0x000041D4 File Offset: 0x000023D4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1101843, RefRangeEnd = 1101845, XrefRangeStart = 1101803, XrefRangeEnd = 1101843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SignerInfo(ASN1 asn1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(asn1);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.SignerInfo.NativeMethodInfoPtr__ctor_Public_Void_ASN1_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x0600006A RID: 106 RVA: 0x00004238 File Offset: 0x00002438
			public unsafe string IssuerName
			{
				[CallerCount(12)]
				[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.SignerInfo.NativeMethodInfoPtr_get_IssuerName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x0600006B RID: 107 RVA: 0x00004284 File Offset: 0x00002484
			public unsafe Il2CppStructArray<byte> SerialNumber
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 1101848, RefRangeEnd = 1101850, XrefRangeStart = 1101845, XrefRangeEnd = 1101848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.SignerInfo.NativeMethodInfoPtr_get_SerialNumber_Public_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
				}
			}

			// Token: 0x17000029 RID: 41
			// (get) Token: 0x0600006C RID: 108 RVA: 0x000042DC File Offset: 0x000024DC
			public unsafe ArrayList AuthenticatedAttributes
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.SignerInfo.NativeMethodInfoPtr_get_AuthenticatedAttributes_Public_get_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
				}
			}

			// Token: 0x1700002A RID: 42
			// (get) Token: 0x0600006D RID: 109 RVA: 0x00004334 File Offset: 0x00002534
			// (set) Token: 0x0600006E RID: 110 RVA: 0x00004380 File Offset: 0x00002580
			public unsafe string HashName
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.SignerInfo.NativeMethodInfoPtr_get_HashName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.SignerInfo.NativeMethodInfoPtr_set_HashName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700002B RID: 43
			// (get) Token: 0x0600006F RID: 111 RVA: 0x000043DC File Offset: 0x000025DC
			public unsafe Il2CppStructArray<byte> Signature
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 1101853, RefRangeEnd = 1101855, XrefRangeStart = 1101850, XrefRangeEnd = 1101853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.SignerInfo.NativeMethodInfoPtr_get_Signature_Public_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
				}
			}

			// Token: 0x1700002C RID: 44
			// (get) Token: 0x06000070 RID: 112 RVA: 0x00004434 File Offset: 0x00002634
			public unsafe ArrayList UnauthenticatedAttributes
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.SignerInfo.NativeMethodInfoPtr_get_UnauthenticatedAttributes_Public_get_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
				}
			}

			// Token: 0x1700002D RID: 45
			// (get) Token: 0x06000071 RID: 113 RVA: 0x0000448C File Offset: 0x0000268C
			public unsafe byte Version
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PKCS7.SignerInfo.NativeMethodInfoPtr_get_Version_Public_get_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000072 RID: 114 RVA: 0x000044DC File Offset: 0x000026DC
			// Note: this type is marked as 'beforefieldinit'.
			static SignerInfo()
			{
				Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PKCS7>.NativeClassPtr, "SignerInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr);
				PKCS7.SignerInfo.NativeFieldInfoPtr_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr, "version");
				PKCS7.SignerInfo.NativeFieldInfoPtr_hashAlgorithm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr, "hashAlgorithm");
				PKCS7.SignerInfo.NativeFieldInfoPtr_authenticatedAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr, "authenticatedAttributes");
				PKCS7.SignerInfo.NativeFieldInfoPtr_unauthenticatedAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr, "unauthenticatedAttributes");
				PKCS7.SignerInfo.NativeFieldInfoPtr_signature = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr, "signature");
				PKCS7.SignerInfo.NativeFieldInfoPtr_issuer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr, "issuer");
				PKCS7.SignerInfo.NativeFieldInfoPtr_serial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr, "serial");
				PKCS7.SignerInfo.NativeFieldInfoPtr_ski = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr, "ski");
				PKCS7.SignerInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr, 100663351);
				PKCS7.SignerInfo.NativeMethodInfoPtr__ctor_Public_Void_ASN1_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr, 100663352);
				PKCS7.SignerInfo.NativeMethodInfoPtr_get_IssuerName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr, 100663353);
				PKCS7.SignerInfo.NativeMethodInfoPtr_get_SerialNumber_Public_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr, 100663354);
				PKCS7.SignerInfo.NativeMethodInfoPtr_get_AuthenticatedAttributes_Public_get_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr, 100663355);
				PKCS7.SignerInfo.NativeMethodInfoPtr_get_HashName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr, 100663356);
				PKCS7.SignerInfo.NativeMethodInfoPtr_set_HashName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr, 100663357);
				PKCS7.SignerInfo.NativeMethodInfoPtr_get_Signature_Public_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr, 100663358);
				PKCS7.SignerInfo.NativeMethodInfoPtr_get_UnauthenticatedAttributes_Public_get_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr, 100663359);
				PKCS7.SignerInfo.NativeMethodInfoPtr_get_Version_Public_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PKCS7.SignerInfo>.NativeClassPtr, 100663360);
			}

			// Token: 0x06000073 RID: 115 RVA: 0x00002190 File Offset: 0x00000390
			public SignerInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x06000074 RID: 116 RVA: 0x00004670 File Offset: 0x00002870
			// (set) Token: 0x06000075 RID: 117 RVA: 0x00004698 File Offset: 0x00002898
			public unsafe byte version
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignerInfo.NativeFieldInfoPtr_version);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignerInfo.NativeFieldInfoPtr_version)) = value;
				}
			}

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x06000076 RID: 118 RVA: 0x000046BC File Offset: 0x000028BC
			// (set) Token: 0x06000077 RID: 119 RVA: 0x000046E5 File Offset: 0x000028E5
			public unsafe string hashAlgorithm
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignerInfo.NativeFieldInfoPtr_hashAlgorithm);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignerInfo.NativeFieldInfoPtr_hashAlgorithm), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x06000078 RID: 120 RVA: 0x0000470C File Offset: 0x0000290C
			// (set) Token: 0x06000079 RID: 121 RVA: 0x00004740 File Offset: 0x00002940
			public unsafe ArrayList authenticatedAttributes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignerInfo.NativeFieldInfoPtr_authenticatedAttributes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignerInfo.NativeFieldInfoPtr_authenticatedAttributes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x0600007A RID: 122 RVA: 0x00004768 File Offset: 0x00002968
			// (set) Token: 0x0600007B RID: 123 RVA: 0x0000479C File Offset: 0x0000299C
			public unsafe ArrayList unauthenticatedAttributes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignerInfo.NativeFieldInfoPtr_unauthenticatedAttributes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignerInfo.NativeFieldInfoPtr_unauthenticatedAttributes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x0600007C RID: 124 RVA: 0x000047C4 File Offset: 0x000029C4
			// (set) Token: 0x0600007D RID: 125 RVA: 0x000047F8 File Offset: 0x000029F8
			public unsafe Il2CppStructArray<byte> signature
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignerInfo.NativeFieldInfoPtr_signature);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignerInfo.NativeFieldInfoPtr_signature), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x0600007E RID: 126 RVA: 0x00004820 File Offset: 0x00002A20
			// (set) Token: 0x0600007F RID: 127 RVA: 0x00004849 File Offset: 0x00002A49
			public unsafe string issuer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignerInfo.NativeFieldInfoPtr_issuer);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignerInfo.NativeFieldInfoPtr_issuer), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x06000080 RID: 128 RVA: 0x00004870 File Offset: 0x00002A70
			// (set) Token: 0x06000081 RID: 129 RVA: 0x000048A4 File Offset: 0x00002AA4
			public unsafe Il2CppStructArray<byte> serial
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignerInfo.NativeFieldInfoPtr_serial);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignerInfo.NativeFieldInfoPtr_serial), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000026 RID: 38
			// (get) Token: 0x06000082 RID: 130 RVA: 0x000048CC File Offset: 0x00002ACC
			// (set) Token: 0x06000083 RID: 131 RVA: 0x00004900 File Offset: 0x00002B00
			public unsafe Il2CppStructArray<byte> ski
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignerInfo.NativeFieldInfoPtr_ski);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PKCS7.SignerInfo.NativeFieldInfoPtr_ski), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000047 RID: 71
			private static readonly IntPtr NativeFieldInfoPtr_version;

			// Token: 0x04000048 RID: 72
			private static readonly IntPtr NativeFieldInfoPtr_hashAlgorithm;

			// Token: 0x04000049 RID: 73
			private static readonly IntPtr NativeFieldInfoPtr_authenticatedAttributes;

			// Token: 0x0400004A RID: 74
			private static readonly IntPtr NativeFieldInfoPtr_unauthenticatedAttributes;

			// Token: 0x0400004B RID: 75
			private static readonly IntPtr NativeFieldInfoPtr_signature;

			// Token: 0x0400004C RID: 76
			private static readonly IntPtr NativeFieldInfoPtr_issuer;

			// Token: 0x0400004D RID: 77
			private static readonly IntPtr NativeFieldInfoPtr_serial;

			// Token: 0x0400004E RID: 78
			private static readonly IntPtr NativeFieldInfoPtr_ski;

			// Token: 0x0400004F RID: 79
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000050 RID: 80
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ASN1_0;

			// Token: 0x04000051 RID: 81
			private static readonly IntPtr NativeMethodInfoPtr_get_IssuerName_Public_get_String_0;

			// Token: 0x04000052 RID: 82
			private static readonly IntPtr NativeMethodInfoPtr_get_SerialNumber_Public_get_Il2CppStructArray_1_Byte_0;

			// Token: 0x04000053 RID: 83
			private static readonly IntPtr NativeMethodInfoPtr_get_AuthenticatedAttributes_Public_get_ArrayList_0;

			// Token: 0x04000054 RID: 84
			private static readonly IntPtr NativeMethodInfoPtr_get_HashName_Public_get_String_0;

			// Token: 0x04000055 RID: 85
			private static readonly IntPtr NativeMethodInfoPtr_set_HashName_Public_set_Void_String_0;

			// Token: 0x04000056 RID: 86
			private static readonly IntPtr NativeMethodInfoPtr_get_Signature_Public_get_Il2CppStructArray_1_Byte_0;

			// Token: 0x04000057 RID: 87
			private static readonly IntPtr NativeMethodInfoPtr_get_UnauthenticatedAttributes_Public_get_ArrayList_0;

			// Token: 0x04000058 RID: 88
			private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_get_Byte_0;
		}
	}
}
