using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Security.X509
{
	// Token: 0x0200001B RID: 27
	public class X520 : Object
	{
		// Token: 0x06000205 RID: 517 RVA: 0x0000BD45 File Offset: 0x00009F45
		// Note: this type is marked as 'beforefieldinit'.
		static X520()
		{
			Il2CppClassPointerStore<X520>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.X509", "X520");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X520>.NativeClassPtr);
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00002190 File Offset: 0x00000390
		public X520(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0200001C RID: 28
		public class AttributeTypeAndValue : Object
		{
			// Token: 0x06000207 RID: 519 RVA: 0x0000BD6C File Offset: 0x00009F6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105387, XrefRangeEnd = 1105389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AttributeTypeAndValue(string oid, int upperBound)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X520.AttributeTypeAndValue>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(oid);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperBound;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.AttributeTypeAndValue.NativeMethodInfoPtr__ctor_Protected_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000208 RID: 520 RVA: 0x0000BDE4 File Offset: 0x00009FE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105389, XrefRangeEnd = 1105391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AttributeTypeAndValue(string oid, int upperBound, byte encoding)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X520.AttributeTypeAndValue>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(oid);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperBound;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref encoding;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.AttributeTypeAndValue.NativeMethodInfoPtr__ctor_Protected_Void_String_Int32_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000C8 RID: 200
			// (set) Token: 0x06000209 RID: 521 RVA: 0x0000BE6C File Offset: 0x0000A06C
			public unsafe string Value
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105391, XrefRangeEnd = 1105403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.AttributeTypeAndValue.NativeMethodInfoPtr_set_Value_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x0600020A RID: 522 RVA: 0x0000BEC8 File Offset: 0x0000A0C8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1105440, RefRangeEnd = 1105442, XrefRangeStart = 1105403, XrefRangeEnd = 1105440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ASN1 GetASN1(byte encoding)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref encoding;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.AttributeTypeAndValue.NativeMethodInfoPtr_GetASN1_Internal_ASN1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ASN1>(intPtr3) : null;
				}
			}

			// Token: 0x0600020B RID: 523 RVA: 0x0000BF30 File Offset: 0x0000A130
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105442, XrefRangeEnd = 1105443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ASN1 GetASN1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.AttributeTypeAndValue.NativeMethodInfoPtr_GetASN1_Internal_ASN1_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ASN1>(intPtr3) : null;
			}

			// Token: 0x0600020C RID: 524 RVA: 0x0000BF88 File Offset: 0x0000A188
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105443, XrefRangeEnd = 1105445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe byte SelectBestEncoding()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.AttributeTypeAndValue.NativeMethodInfoPtr_SelectBestEncoding_Private_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600020D RID: 525 RVA: 0x0000BFD8 File Offset: 0x0000A1D8
			// Note: this type is marked as 'beforefieldinit'.
			static AttributeTypeAndValue()
			{
				Il2CppClassPointerStore<X520.AttributeTypeAndValue>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<X520>.NativeClassPtr, "AttributeTypeAndValue");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X520.AttributeTypeAndValue>.NativeClassPtr);
				X520.AttributeTypeAndValue.NativeFieldInfoPtr_oid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X520.AttributeTypeAndValue>.NativeClassPtr, "oid");
				X520.AttributeTypeAndValue.NativeFieldInfoPtr_attrValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X520.AttributeTypeAndValue>.NativeClassPtr, "attrValue");
				X520.AttributeTypeAndValue.NativeFieldInfoPtr_upperBound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X520.AttributeTypeAndValue>.NativeClassPtr, "upperBound");
				X520.AttributeTypeAndValue.NativeFieldInfoPtr_encoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X520.AttributeTypeAndValue>.NativeClassPtr, "encoding");
				X520.AttributeTypeAndValue.NativeMethodInfoPtr__ctor_Protected_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.AttributeTypeAndValue>.NativeClassPtr, 100663528);
				X520.AttributeTypeAndValue.NativeMethodInfoPtr__ctor_Protected_Void_String_Int32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.AttributeTypeAndValue>.NativeClassPtr, 100663529);
				X520.AttributeTypeAndValue.NativeMethodInfoPtr_set_Value_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.AttributeTypeAndValue>.NativeClassPtr, 100663530);
				X520.AttributeTypeAndValue.NativeMethodInfoPtr_GetASN1_Internal_ASN1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.AttributeTypeAndValue>.NativeClassPtr, 100663531);
				X520.AttributeTypeAndValue.NativeMethodInfoPtr_GetASN1_Internal_ASN1_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.AttributeTypeAndValue>.NativeClassPtr, 100663532);
				X520.AttributeTypeAndValue.NativeMethodInfoPtr_SelectBestEncoding_Private_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.AttributeTypeAndValue>.NativeClassPtr, 100663533);
			}

			// Token: 0x0600020E RID: 526 RVA: 0x00002190 File Offset: 0x00000390
			public AttributeTypeAndValue(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x0600020F RID: 527 RVA: 0x0000C0CC File Offset: 0x0000A2CC
			// (set) Token: 0x06000210 RID: 528 RVA: 0x0000C0F5 File Offset: 0x0000A2F5
			public unsafe string oid
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X520.AttributeTypeAndValue.NativeFieldInfoPtr_oid);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X520.AttributeTypeAndValue.NativeFieldInfoPtr_oid), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000C5 RID: 197
			// (get) Token: 0x06000211 RID: 529 RVA: 0x0000C11C File Offset: 0x0000A31C
			// (set) Token: 0x06000212 RID: 530 RVA: 0x0000C145 File Offset: 0x0000A345
			public unsafe string attrValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X520.AttributeTypeAndValue.NativeFieldInfoPtr_attrValue);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X520.AttributeTypeAndValue.NativeFieldInfoPtr_attrValue), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x06000213 RID: 531 RVA: 0x0000C16C File Offset: 0x0000A36C
			// (set) Token: 0x06000214 RID: 532 RVA: 0x0000C194 File Offset: 0x0000A394
			public unsafe int upperBound
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X520.AttributeTypeAndValue.NativeFieldInfoPtr_upperBound);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X520.AttributeTypeAndValue.NativeFieldInfoPtr_upperBound)) = value;
				}
			}

			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x06000215 RID: 533 RVA: 0x0000C1B8 File Offset: 0x0000A3B8
			// (set) Token: 0x06000216 RID: 534 RVA: 0x0000C1E0 File Offset: 0x0000A3E0
			public unsafe byte encoding
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X520.AttributeTypeAndValue.NativeFieldInfoPtr_encoding);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X520.AttributeTypeAndValue.NativeFieldInfoPtr_encoding)) = value;
				}
			}

			// Token: 0x04000164 RID: 356
			private static readonly IntPtr NativeFieldInfoPtr_oid;

			// Token: 0x04000165 RID: 357
			private static readonly IntPtr NativeFieldInfoPtr_attrValue;

			// Token: 0x04000166 RID: 358
			private static readonly IntPtr NativeFieldInfoPtr_upperBound;

			// Token: 0x04000167 RID: 359
			private static readonly IntPtr NativeFieldInfoPtr_encoding;

			// Token: 0x04000168 RID: 360
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_String_Int32_0;

			// Token: 0x04000169 RID: 361
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_String_Int32_Byte_0;

			// Token: 0x0400016A RID: 362
			private static readonly IntPtr NativeMethodInfoPtr_set_Value_Public_set_Void_String_0;

			// Token: 0x0400016B RID: 363
			private static readonly IntPtr NativeMethodInfoPtr_GetASN1_Internal_ASN1_Byte_0;

			// Token: 0x0400016C RID: 364
			private static readonly IntPtr NativeMethodInfoPtr_GetASN1_Internal_ASN1_0;

			// Token: 0x0400016D RID: 365
			private static readonly IntPtr NativeMethodInfoPtr_SelectBestEncoding_Private_Byte_0;
		}

		// Token: 0x0200001D RID: 29
		public class CommonName : X520.AttributeTypeAndValue
		{
			// Token: 0x06000217 RID: 535 RVA: 0x0000C204 File Offset: 0x0000A404
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105445, XrefRangeEnd = 1105449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CommonName()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X520.CommonName>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.CommonName.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000218 RID: 536 RVA: 0x0000C24F File Offset: 0x0000A44F
			// Note: this type is marked as 'beforefieldinit'.
			static CommonName()
			{
				Il2CppClassPointerStore<X520.CommonName>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<X520>.NativeClassPtr, "CommonName");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X520.CommonName>.NativeClassPtr);
				X520.CommonName.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.CommonName>.NativeClassPtr, 100663534);
			}

			// Token: 0x06000219 RID: 537 RVA: 0x0000C283 File Offset: 0x0000A483
			public CommonName(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400016E RID: 366
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200001E RID: 30
		public class SerialNumber : X520.AttributeTypeAndValue
		{
			// Token: 0x0600021A RID: 538 RVA: 0x0000C28C File Offset: 0x0000A48C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105449, XrefRangeEnd = 1105453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SerialNumber()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X520.SerialNumber>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.SerialNumber.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600021B RID: 539 RVA: 0x0000C2D7 File Offset: 0x0000A4D7
			// Note: this type is marked as 'beforefieldinit'.
			static SerialNumber()
			{
				Il2CppClassPointerStore<X520.SerialNumber>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<X520>.NativeClassPtr, "SerialNumber");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X520.SerialNumber>.NativeClassPtr);
				X520.SerialNumber.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.SerialNumber>.NativeClassPtr, 100663535);
			}

			// Token: 0x0600021C RID: 540 RVA: 0x0000C283 File Offset: 0x0000A483
			public SerialNumber(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400016F RID: 367
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200001F RID: 31
		public class LocalityName : X520.AttributeTypeAndValue
		{
			// Token: 0x0600021D RID: 541 RVA: 0x0000C30C File Offset: 0x0000A50C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105453, XrefRangeEnd = 1105457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LocalityName()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X520.LocalityName>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.LocalityName.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600021E RID: 542 RVA: 0x0000C357 File Offset: 0x0000A557
			// Note: this type is marked as 'beforefieldinit'.
			static LocalityName()
			{
				Il2CppClassPointerStore<X520.LocalityName>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<X520>.NativeClassPtr, "LocalityName");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X520.LocalityName>.NativeClassPtr);
				X520.LocalityName.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.LocalityName>.NativeClassPtr, 100663536);
			}

			// Token: 0x0600021F RID: 543 RVA: 0x0000C283 File Offset: 0x0000A483
			public LocalityName(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000170 RID: 368
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000020 RID: 32
		public class StateOrProvinceName : X520.AttributeTypeAndValue
		{
			// Token: 0x06000220 RID: 544 RVA: 0x0000C38C File Offset: 0x0000A58C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105457, XrefRangeEnd = 1105461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StateOrProvinceName()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X520.StateOrProvinceName>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.StateOrProvinceName.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000221 RID: 545 RVA: 0x0000C3D7 File Offset: 0x0000A5D7
			// Note: this type is marked as 'beforefieldinit'.
			static StateOrProvinceName()
			{
				Il2CppClassPointerStore<X520.StateOrProvinceName>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<X520>.NativeClassPtr, "StateOrProvinceName");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X520.StateOrProvinceName>.NativeClassPtr);
				X520.StateOrProvinceName.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.StateOrProvinceName>.NativeClassPtr, 100663537);
			}

			// Token: 0x06000222 RID: 546 RVA: 0x0000C283 File Offset: 0x0000A483
			public StateOrProvinceName(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000171 RID: 369
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000021 RID: 33
		public class OrganizationName : X520.AttributeTypeAndValue
		{
			// Token: 0x06000223 RID: 547 RVA: 0x0000C40C File Offset: 0x0000A60C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105461, XrefRangeEnd = 1105465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OrganizationName()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X520.OrganizationName>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.OrganizationName.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000224 RID: 548 RVA: 0x0000C457 File Offset: 0x0000A657
			// Note: this type is marked as 'beforefieldinit'.
			static OrganizationName()
			{
				Il2CppClassPointerStore<X520.OrganizationName>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<X520>.NativeClassPtr, "OrganizationName");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X520.OrganizationName>.NativeClassPtr);
				X520.OrganizationName.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.OrganizationName>.NativeClassPtr, 100663538);
			}

			// Token: 0x06000225 RID: 549 RVA: 0x0000C283 File Offset: 0x0000A483
			public OrganizationName(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000172 RID: 370
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000022 RID: 34
		public class OrganizationalUnitName : X520.AttributeTypeAndValue
		{
			// Token: 0x06000226 RID: 550 RVA: 0x0000C48C File Offset: 0x0000A68C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105465, XrefRangeEnd = 1105469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OrganizationalUnitName()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X520.OrganizationalUnitName>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.OrganizationalUnitName.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000227 RID: 551 RVA: 0x0000C4D7 File Offset: 0x0000A6D7
			// Note: this type is marked as 'beforefieldinit'.
			static OrganizationalUnitName()
			{
				Il2CppClassPointerStore<X520.OrganizationalUnitName>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<X520>.NativeClassPtr, "OrganizationalUnitName");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X520.OrganizationalUnitName>.NativeClassPtr);
				X520.OrganizationalUnitName.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.OrganizationalUnitName>.NativeClassPtr, 100663539);
			}

			// Token: 0x06000228 RID: 552 RVA: 0x0000C283 File Offset: 0x0000A483
			public OrganizationalUnitName(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000173 RID: 371
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000023 RID: 35
		public class EmailAddress : X520.AttributeTypeAndValue
		{
			// Token: 0x06000229 RID: 553 RVA: 0x0000C50C File Offset: 0x0000A70C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105469, XrefRangeEnd = 1105473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EmailAddress()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X520.EmailAddress>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.EmailAddress.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600022A RID: 554 RVA: 0x0000C557 File Offset: 0x0000A757
			// Note: this type is marked as 'beforefieldinit'.
			static EmailAddress()
			{
				Il2CppClassPointerStore<X520.EmailAddress>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<X520>.NativeClassPtr, "EmailAddress");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X520.EmailAddress>.NativeClassPtr);
				X520.EmailAddress.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.EmailAddress>.NativeClassPtr, 100663540);
			}

			// Token: 0x0600022B RID: 555 RVA: 0x0000C283 File Offset: 0x0000A483
			public EmailAddress(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000174 RID: 372
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000024 RID: 36
		public class DomainComponent : X520.AttributeTypeAndValue
		{
			// Token: 0x0600022C RID: 556 RVA: 0x0000C58C File Offset: 0x0000A78C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105473, XrefRangeEnd = 1105477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DomainComponent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X520.DomainComponent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.DomainComponent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600022D RID: 557 RVA: 0x0000C5D7 File Offset: 0x0000A7D7
			// Note: this type is marked as 'beforefieldinit'.
			static DomainComponent()
			{
				Il2CppClassPointerStore<X520.DomainComponent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<X520>.NativeClassPtr, "DomainComponent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X520.DomainComponent>.NativeClassPtr);
				X520.DomainComponent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.DomainComponent>.NativeClassPtr, 100663541);
			}

			// Token: 0x0600022E RID: 558 RVA: 0x0000C283 File Offset: 0x0000A483
			public DomainComponent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000175 RID: 373
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000025 RID: 37
		public class UserId : X520.AttributeTypeAndValue
		{
			// Token: 0x0600022F RID: 559 RVA: 0x0000C60C File Offset: 0x0000A80C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105477, XrefRangeEnd = 1105481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UserId()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X520.UserId>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.UserId.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000230 RID: 560 RVA: 0x0000C657 File Offset: 0x0000A857
			// Note: this type is marked as 'beforefieldinit'.
			static UserId()
			{
				Il2CppClassPointerStore<X520.UserId>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<X520>.NativeClassPtr, "UserId");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X520.UserId>.NativeClassPtr);
				X520.UserId.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.UserId>.NativeClassPtr, 100663542);
			}

			// Token: 0x06000231 RID: 561 RVA: 0x0000C283 File Offset: 0x0000A483
			public UserId(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000176 RID: 374
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000026 RID: 38
		public class Oid : X520.AttributeTypeAndValue
		{
			// Token: 0x06000232 RID: 562 RVA: 0x0000C68C File Offset: 0x0000A88C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105481, XrefRangeEnd = 1105483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Oid(string oid)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X520.Oid>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(oid);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.Oid.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000233 RID: 563 RVA: 0x0000C6EE File Offset: 0x0000A8EE
			// Note: this type is marked as 'beforefieldinit'.
			static Oid()
			{
				Il2CppClassPointerStore<X520.Oid>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<X520>.NativeClassPtr, "Oid");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X520.Oid>.NativeClassPtr);
				X520.Oid.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.Oid>.NativeClassPtr, 100663543);
			}

			// Token: 0x06000234 RID: 564 RVA: 0x0000C283 File Offset: 0x0000A483
			public Oid(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000177 RID: 375
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
		}

		// Token: 0x02000027 RID: 39
		public class Title : X520.AttributeTypeAndValue
		{
			// Token: 0x06000235 RID: 565 RVA: 0x0000C724 File Offset: 0x0000A924
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105483, XrefRangeEnd = 1105487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Title()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X520.Title>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.Title.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000236 RID: 566 RVA: 0x0000C76F File Offset: 0x0000A96F
			// Note: this type is marked as 'beforefieldinit'.
			static Title()
			{
				Il2CppClassPointerStore<X520.Title>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<X520>.NativeClassPtr, "Title");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X520.Title>.NativeClassPtr);
				X520.Title.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.Title>.NativeClassPtr, 100663544);
			}

			// Token: 0x06000237 RID: 567 RVA: 0x0000C283 File Offset: 0x0000A483
			public Title(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000178 RID: 376
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000028 RID: 40
		public class CountryName : X520.AttributeTypeAndValue
		{
			// Token: 0x06000238 RID: 568 RVA: 0x0000C7A4 File Offset: 0x0000A9A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105487, XrefRangeEnd = 1105491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CountryName()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X520.CountryName>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.CountryName.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000239 RID: 569 RVA: 0x0000C7EF File Offset: 0x0000A9EF
			// Note: this type is marked as 'beforefieldinit'.
			static CountryName()
			{
				Il2CppClassPointerStore<X520.CountryName>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<X520>.NativeClassPtr, "CountryName");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X520.CountryName>.NativeClassPtr);
				X520.CountryName.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.CountryName>.NativeClassPtr, 100663545);
			}

			// Token: 0x0600023A RID: 570 RVA: 0x0000C283 File Offset: 0x0000A483
			public CountryName(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000179 RID: 377
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000029 RID: 41
		public class DnQualifier : X520.AttributeTypeAndValue
		{
			// Token: 0x0600023B RID: 571 RVA: 0x0000C824 File Offset: 0x0000AA24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105491, XrefRangeEnd = 1105495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DnQualifier()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X520.DnQualifier>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.DnQualifier.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600023C RID: 572 RVA: 0x0000C86F File Offset: 0x0000AA6F
			// Note: this type is marked as 'beforefieldinit'.
			static DnQualifier()
			{
				Il2CppClassPointerStore<X520.DnQualifier>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<X520>.NativeClassPtr, "DnQualifier");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X520.DnQualifier>.NativeClassPtr);
				X520.DnQualifier.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.DnQualifier>.NativeClassPtr, 100663546);
			}

			// Token: 0x0600023D RID: 573 RVA: 0x0000C283 File Offset: 0x0000A483
			public DnQualifier(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400017A RID: 378
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200002A RID: 42
		public class Surname : X520.AttributeTypeAndValue
		{
			// Token: 0x0600023E RID: 574 RVA: 0x0000C8A4 File Offset: 0x0000AAA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105495, XrefRangeEnd = 1105499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Surname()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X520.Surname>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.Surname.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600023F RID: 575 RVA: 0x0000C8EF File Offset: 0x0000AAEF
			// Note: this type is marked as 'beforefieldinit'.
			static Surname()
			{
				Il2CppClassPointerStore<X520.Surname>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<X520>.NativeClassPtr, "Surname");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X520.Surname>.NativeClassPtr);
				X520.Surname.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.Surname>.NativeClassPtr, 100663547);
			}

			// Token: 0x06000240 RID: 576 RVA: 0x0000C283 File Offset: 0x0000A483
			public Surname(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400017B RID: 379
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200002B RID: 43
		public class GivenName : X520.AttributeTypeAndValue
		{
			// Token: 0x06000241 RID: 577 RVA: 0x0000C924 File Offset: 0x0000AB24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105499, XrefRangeEnd = 1105503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GivenName()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X520.GivenName>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.GivenName.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000242 RID: 578 RVA: 0x0000C96F File Offset: 0x0000AB6F
			// Note: this type is marked as 'beforefieldinit'.
			static GivenName()
			{
				Il2CppClassPointerStore<X520.GivenName>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<X520>.NativeClassPtr, "GivenName");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X520.GivenName>.NativeClassPtr);
				X520.GivenName.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.GivenName>.NativeClassPtr, 100663548);
			}

			// Token: 0x06000243 RID: 579 RVA: 0x0000C283 File Offset: 0x0000A483
			public GivenName(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400017C RID: 380
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200002C RID: 44
		public class Initial : X520.AttributeTypeAndValue
		{
			// Token: 0x06000244 RID: 580 RVA: 0x0000C9A4 File Offset: 0x0000ABA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105503, XrefRangeEnd = 1105507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Initial()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X520.Initial>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X520.Initial.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000245 RID: 581 RVA: 0x0000C9EF File Offset: 0x0000ABEF
			// Note: this type is marked as 'beforefieldinit'.
			static Initial()
			{
				Il2CppClassPointerStore<X520.Initial>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<X520>.NativeClassPtr, "Initial");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X520.Initial>.NativeClassPtr);
				X520.Initial.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X520.Initial>.NativeClassPtr, 100663549);
			}

			// Token: 0x06000246 RID: 582 RVA: 0x0000C283 File Offset: 0x0000A483
			public Initial(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400017D RID: 381
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
