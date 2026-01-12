using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Globalization;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Text
{
	// Token: 0x0200036B RID: 875
	[Serializable]
	public class Encoding : Object
	{
		// Token: 0x060029CB RID: 10699 RVA: 0x000F018C File Offset: 0x000EE38C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1308495, RefRangeEnd = 1308507, XrefRangeStart = 1308494, XrefRangeEnd = 1308495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Encoding()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Encoding>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060029CC RID: 10700 RVA: 0x000F01D8 File Offset: 0x000EE3D8
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 1308515, RefRangeEnd = 1308539, XrefRangeStart = 1308507, XrefRangeEnd = 1308515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Encoding(int codePage)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Encoding>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codePage;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr__ctor_Protected_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060029CD RID: 10701 RVA: 0x000F0238 File Offset: 0x000EE438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308539, XrefRangeEnd = 1308550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetDefaultFallbacks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_SetDefaultFallbacks_Internal_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060029CE RID: 10702 RVA: 0x000F0288 File Offset: 0x000EE488
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308550, XrefRangeEnd = 1308552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserializing()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_OnDeserializing_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060029CF RID: 10703 RVA: 0x000F02CC File Offset: 0x000EE4CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308552, XrefRangeEnd = 1308553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserialized()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_OnDeserialized_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060029D0 RID: 10704 RVA: 0x000F0310 File Offset: 0x000EE510
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserializing(StreamingContext ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ctx));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_OnDeserializing_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060029D1 RID: 10705 RVA: 0x000F0370 File Offset: 0x000EE570
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserialized(StreamingContext ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ctx));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060029D2 RID: 10706 RVA: 0x000F03D0 File Offset: 0x000EE5D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSerializing(StreamingContext ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ctx));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_OnSerializing_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060029D3 RID: 10707 RVA: 0x000F0430 File Offset: 0x000EE630
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1308600, RefRangeEnd = 1308601, XrefRangeStart = 1308553, XrefRangeEnd = 1308600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeserializeEncoding(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_DeserializeEncoding_Internal_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060029D4 RID: 10708 RVA: 0x000F04A8 File Offset: 0x000EE6A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1308629, RefRangeEnd = 1308630, XrefRangeStart = 1308601, XrefRangeEnd = 1308629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SerializeEncoding(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_SerializeEncoding_Internal_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x060029D5 RID: 10709 RVA: 0x000F0520 File Offset: 0x000EE720
		public unsafe static Object InternalSyncObject
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308630, XrefRangeEnd = 1308639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_get_InternalSyncObject_Private_Static_get_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060029D6 RID: 10710 RVA: 0x000F0568 File Offset: 0x000EE768
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1308814, RefRangeEnd = 1308821, XrefRangeStart = 1308639, XrefRangeEnd = 1308814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Encoding GetEncoding(int codepage)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codepage;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_GetEncoding_Public_Static_Encoding_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x060029D7 RID: 10711 RVA: 0x000F05C4 File Offset: 0x000EE7C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308821, XrefRangeEnd = 1308830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Encoding GetEncoding(int codepage, EncoderFallback encoderFallback, DecoderFallback decoderFallback)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codepage;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoderFallback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(decoderFallback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_GetEncoding_Public_Static_Encoding_Int32_EncoderFallback_DecoderFallback_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
		}

		// Token: 0x060029D8 RID: 10712 RVA: 0x000F0650 File Offset: 0x000EE850
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1308839, RefRangeEnd = 1308851, XrefRangeStart = 1308830, XrefRangeEnd = 1308839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Encoding GetEncoding(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_GetEncoding_Public_Static_Encoding_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x060029D9 RID: 10713 RVA: 0x000F06B0 File Offset: 0x000EE8B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308851, XrefRangeEnd = 1308855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppStructArray<byte> GetPreamble()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetPreamble_Public_Virtual_New_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x060029DA RID: 10714 RVA: 0x000F0714 File Offset: 0x000EE914
		public unsafe virtual ReadOnlySpan<byte> Preamble
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308855, XrefRangeEnd = 1308858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_get_Preamble_Public_Virtual_New_get_ReadOnlySpan_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ReadOnlySpan<byte>(intPtr);
			}
		}

		// Token: 0x060029DB RID: 10715 RVA: 0x000F076C File Offset: 0x000EE96C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1308863, RefRangeEnd = 1308865, XrefRangeStart = 1308858, XrefRangeEnd = 1308863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetDataItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_GetDataItem_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x060029DC RID: 10716 RVA: 0x000F07B0 File Offset: 0x000EE9B0
		public unsafe virtual string EncodingName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308865, XrefRangeEnd = 1308866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_get_EncodingName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x060029DD RID: 10717 RVA: 0x000F0808 File Offset: 0x000EEA08
		public unsafe virtual string HeaderName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308866, XrefRangeEnd = 1308869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_get_HeaderName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x060029DE RID: 10718 RVA: 0x000F0860 File Offset: 0x000EEA60
		public unsafe virtual string WebName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308869, XrefRangeEnd = 1308872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_get_WebName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x060029DF RID: 10719 RVA: 0x000F08B8 File Offset: 0x000EEAB8
		// (set) Token: 0x060029E0 RID: 10720 RVA: 0x000F0910 File Offset: 0x000EEB10
		public unsafe EncoderFallback EncoderFallback
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_get_EncoderFallback_Public_get_EncoderFallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EncoderFallback>(intPtr3) : null;
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1308888, RefRangeEnd = 1308893, XrefRangeStart = 1308872, XrefRangeEnd = 1308888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_set_EncoderFallback_Public_set_Void_EncoderFallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x060029E1 RID: 10721 RVA: 0x000F096C File Offset: 0x000EEB6C
		// (set) Token: 0x060029E2 RID: 10722 RVA: 0x000F09C4 File Offset: 0x000EEBC4
		public unsafe DecoderFallback DecoderFallback
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_get_DecoderFallback_Public_get_DecoderFallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DecoderFallback>(intPtr3) : null;
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1308909, RefRangeEnd = 1308913, XrefRangeStart = 1308893, XrefRangeEnd = 1308909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_set_DecoderFallback_Public_set_Void_DecoderFallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060029E3 RID: 10723 RVA: 0x000F0A20 File Offset: 0x000EEC20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308913, XrefRangeEnd = 1308916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_Clone_Public_Virtual_New_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x060029E4 RID: 10724 RVA: 0x000F0A84 File Offset: 0x000EEC84
		public unsafe bool IsReadOnly
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_get_IsReadOnly_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x060029E5 RID: 10725 RVA: 0x000F0AD4 File Offset: 0x000EECD4
		public unsafe static Encoding prop_Encoding_0
		{
			[CallerCount(56)]
			[CachedScanResults(RefRangeStart = 1308929, RefRangeEnd = 1308985, XrefRangeStart = 1308916, XrefRangeEnd = 1308929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_get_ASCII_Public_Static_get_Encoding_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x060029E6 RID: 10726 RVA: 0x000F0B1C File Offset: 0x000EED1C
		public unsafe static Encoding Latin1
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308985, XrefRangeEnd = 1308998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_get_Latin1_Private_Static_get_Encoding_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x060029E7 RID: 10727 RVA: 0x000F0B64 File Offset: 0x000EED64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308998, XrefRangeEnd = 1308999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetByteCount(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetByteCount_Public_Virtual_New_Int32_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060029E8 RID: 10728 RVA: 0x000F0BD8 File Offset: 0x000EEDD8
		[CallerCount(0)]
		public unsafe virtual int GetByteCount(Il2CppStructArray<char> chars, int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetByteCount_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Char_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029E9 RID: 10729 RVA: 0x000F0C70 File Offset: 0x000EEE70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308999, XrefRangeEnd = 1309002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetByteCount(char* chars, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetByteCount_Public_Virtual_New_Int32_ptr_Char_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029EA RID: 10730 RVA: 0x000F0CF8 File Offset: 0x000EEEF8
		[CallerCount(0)]
		public unsafe virtual int GetByteCount(char* chars, int count, EncoderNLS encoder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetByteCount_Internal_Virtual_New_Int32_ptr_Char_Int32_EncoderNLS_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029EB RID: 10731 RVA: 0x000F0D98 File Offset: 0x000EEF98
		[CallerCount(0)]
		public unsafe virtual Il2CppStructArray<byte> GetBytes(Il2CppStructArray<char> chars)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetBytes_Public_Virtual_New_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Char_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060029EC RID: 10732 RVA: 0x000F0E10 File Offset: 0x000EF010
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309002, XrefRangeEnd = 1309005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppStructArray<byte> GetBytes(Il2CppStructArray<char> chars, int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetBytes_Public_Virtual_New_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Char_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x060029ED RID: 10733 RVA: 0x000F0EB0 File Offset: 0x000EF0B0
		[CallerCount(0)]
		public unsafe virtual int GetBytes(Il2CppStructArray<char> chars, int charIndex, int charCount, Il2CppStructArray<byte> bytes, int byteIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetBytes_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Char_Int32_Int32_Il2CppStructArray_1_Byte_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029EE RID: 10734 RVA: 0x000F0F74 File Offset: 0x000EF174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309005, XrefRangeEnd = 1309008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppStructArray<byte> GetBytes(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetBytes_Public_Virtual_New_Il2CppStructArray_1_Byte_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060029EF RID: 10735 RVA: 0x000F0FEC File Offset: 0x000EF1EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309008, XrefRangeEnd = 1309016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetBytes(string s, int charIndex, int charCount, Il2CppStructArray<byte> bytes, int byteIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetBytes_Public_Virtual_New_Int32_String_Int32_Int32_Il2CppStructArray_1_Byte_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029F0 RID: 10736 RVA: 0x000F10B0 File Offset: 0x000EF2B0
		[CallerCount(0)]
		public unsafe virtual int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS encoder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetBytes_Internal_Virtual_New_Int32_ptr_Char_Int32_ptr_Byte_Int32_EncoderNLS_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029F1 RID: 10737 RVA: 0x000F1178 File Offset: 0x000EF378
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309016, XrefRangeEnd = 1309022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetBytes(char* chars, int charCount, byte* bytes, int byteCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetBytes_Public_Virtual_New_Int32_ptr_Char_Int32_ptr_Byte_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029F2 RID: 10738 RVA: 0x000F1228 File Offset: 0x000EF428
		[CallerCount(0)]
		public unsafe virtual int GetCharCount(Il2CppStructArray<byte> bytes, int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetCharCount_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029F3 RID: 10739 RVA: 0x000F12C0 File Offset: 0x000EF4C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309022, XrefRangeEnd = 1309025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetCharCount(byte* bytes, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetCharCount_Public_Virtual_New_Int32_ptr_Byte_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029F4 RID: 10740 RVA: 0x000F1348 File Offset: 0x000EF548
		[CallerCount(0)]
		public unsafe virtual int GetCharCount(byte* bytes, int count, DecoderNLS decoder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(decoder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetCharCount_Internal_Virtual_New_Int32_ptr_Byte_Int32_DecoderNLS_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029F5 RID: 10741 RVA: 0x000F13E8 File Offset: 0x000EF5E8
		[CallerCount(0)]
		public unsafe virtual Il2CppStructArray<char> GetChars(Il2CppStructArray<byte> bytes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetChars_Public_Virtual_New_Il2CppStructArray_1_Char_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
			}
		}

		// Token: 0x060029F6 RID: 10742 RVA: 0x000F1460 File Offset: 0x000EF660
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309025, XrefRangeEnd = 1309028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppStructArray<char> GetChars(Il2CppStructArray<byte> bytes, int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetChars_Public_Virtual_New_Il2CppStructArray_1_Char_Il2CppStructArray_1_Byte_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
		}

		// Token: 0x060029F7 RID: 10743 RVA: 0x000F1500 File Offset: 0x000EF700
		[CallerCount(0)]
		public unsafe virtual int GetChars(Il2CppStructArray<byte> bytes, int byteIndex, int byteCount, Il2CppStructArray<char> chars, int charIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chars);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetChars_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Char_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029F8 RID: 10744 RVA: 0x000F15C4 File Offset: 0x000EF7C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309028, XrefRangeEnd = 1309034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetChars(byte* bytes, int byteCount, char* chars, int charCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chars);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetChars_Public_Virtual_New_Int32_ptr_Byte_Int32_ptr_Char_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029F9 RID: 10745 RVA: 0x000F1674 File Offset: 0x000EF874
		[CallerCount(0)]
		public unsafe virtual int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS decoder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chars);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(decoder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetChars_Internal_Virtual_New_Int32_ptr_Byte_Int32_ptr_Char_Int32_DecoderNLS_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029FA RID: 10746 RVA: 0x000F173C File Offset: 0x000EF93C
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1309053, RefRangeEnd = 1309069, XrefRangeStart = 1309034, XrefRangeEnd = 1309053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetString(byte* bytes, int byteCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_GetString_Public_String_ptr_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060029FB RID: 10747 RVA: 0x000F17B4 File Offset: 0x000EF9B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1309091, RefRangeEnd = 1309092, XrefRangeStart = 1309069, XrefRangeEnd = 1309091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetString(ReadOnlySpan<byte> bytes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(bytes));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_GetString_Public_String_ReadOnlySpan_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x060029FC RID: 10748 RVA: 0x000F181C File Offset: 0x000EFA1C
		public unsafe virtual int CodePage
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_get_CodePage_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060029FD RID: 10749 RVA: 0x000F1878 File Offset: 0x000EFA78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309092, XrefRangeEnd = 1309097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Decoder GetDecoder()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetDecoder_Public_Virtual_New_Decoder_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Decoder>(intPtr3) : null;
		}

		// Token: 0x060029FE RID: 10750 RVA: 0x000F18DC File Offset: 0x000EFADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309097, XrefRangeEnd = 1309101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Encoding CreateDefaultEncoding()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_CreateDefaultEncoding_Private_Static_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
		}

		// Token: 0x060029FF RID: 10751 RVA: 0x000F1924 File Offset: 0x000EFB24
		[CallerCount(0)]
		public unsafe void setReadOnly(bool value = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_setReadOnly_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06002A00 RID: 10752 RVA: 0x000F1978 File Offset: 0x000EFB78
		public unsafe static Encoding Default
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 1309114, RefRangeEnd = 1309124, XrefRangeStart = 1309101, XrefRangeEnd = 1309114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_get_Default_Public_Static_get_Encoding_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x000F19C0 File Offset: 0x000EFBC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309124, XrefRangeEnd = 1309129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Encoder GetEncoder()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetEncoder_Public_Virtual_New_Encoder_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoder>(intPtr3) : null;
		}

		// Token: 0x06002A02 RID: 10754 RVA: 0x000F1A24 File Offset: 0x000EFC24
		[CallerCount(0)]
		public unsafe virtual int GetMaxByteCount(int charCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref charCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetMaxByteCount_Public_Abstract_Virtual_New_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002A03 RID: 10755 RVA: 0x000F1A94 File Offset: 0x000EFC94
		[CallerCount(0)]
		public unsafe virtual int GetMaxCharCount(int byteCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref byteCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetMaxCharCount_Public_Abstract_Virtual_New_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002A04 RID: 10756 RVA: 0x000F1B04 File Offset: 0x000EFD04
		[CallerCount(0)]
		public unsafe virtual string GetString(Il2CppStructArray<byte> bytes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetString_Public_Virtual_New_String_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002A05 RID: 10757 RVA: 0x000F1B74 File Offset: 0x000EFD74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309129, XrefRangeEnd = 1309130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetString(Il2CppStructArray<byte> bytes, int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetString_Public_Virtual_New_String_Il2CppStructArray_1_Byte_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06002A06 RID: 10758 RVA: 0x000F1C08 File Offset: 0x000EFE08
		public unsafe static Encoding Unicode
		{
			[CallerCount(35)]
			[CachedScanResults(RefRangeStart = 1309143, RefRangeEnd = 1309178, XrefRangeStart = 1309130, XrefRangeEnd = 1309143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_get_Unicode_Public_Static_get_Encoding_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06002A07 RID: 10759 RVA: 0x000F1C50 File Offset: 0x000EFE50
		public unsafe static Encoding BigEndianUnicode
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1309191, RefRangeEnd = 1309199, XrefRangeStart = 1309178, XrefRangeEnd = 1309191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_get_BigEndianUnicode_Public_Static_get_Encoding_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06002A08 RID: 10760 RVA: 0x000F1C98 File Offset: 0x000EFE98
		public unsafe static Encoding UTF7
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1309212, RefRangeEnd = 1309213, XrefRangeStart = 1309199, XrefRangeEnd = 1309212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_get_UTF7_Public_Static_get_Encoding_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06002A09 RID: 10761 RVA: 0x000F1CE0 File Offset: 0x000EFEE0
		public unsafe static Encoding UTF8
		{
			[CallerCount(242)]
			[CachedScanResults(RefRangeStart = 1309226, RefRangeEnd = 1309468, XrefRangeStart = 1309213, XrefRangeEnd = 1309226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_get_UTF8_Public_Static_get_Encoding_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06002A0A RID: 10762 RVA: 0x000F1D28 File Offset: 0x000EFF28
		public unsafe static Encoding UTF32
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1309481, RefRangeEnd = 1309488, XrefRangeStart = 1309468, XrefRangeEnd = 1309481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_get_UTF32_Public_Static_get_Encoding_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x06002A0B RID: 10763 RVA: 0x000F1D70 File Offset: 0x000EFF70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309488, XrefRangeEnd = 1309490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002A0C RID: 10764 RVA: 0x000F1DE4 File Offset: 0x000EFFE4
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A0D RID: 10765 RVA: 0x000F1E40 File Offset: 0x000F0040
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309490, XrefRangeEnd = 1309494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppStructArray<char> GetBestFitUnicodeToBytesData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetBestFitUnicodeToBytesData_Internal_Virtual_New_Il2CppStructArray_1_Char_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
		}

		// Token: 0x06002A0E RID: 10766 RVA: 0x000F1EA4 File Offset: 0x000F00A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309494, XrefRangeEnd = 1309498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppStructArray<char> GetBestFitBytesToUnicodeData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.NativeMethodInfoPtr_GetBestFitBytesToUnicodeData_Internal_Virtual_New_Il2CppStructArray_1_Char_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
		}

		// Token: 0x06002A0F RID: 10767 RVA: 0x000F1F08 File Offset: 0x000F0108
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1309519, RefRangeEnd = 1309520, XrefRangeStart = 1309498, XrefRangeEnd = 1309519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowBytesOverflow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_ThrowBytesOverflow_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A10 RID: 10768 RVA: 0x000F1F4C File Offset: 0x000F014C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1309530, RefRangeEnd = 1309538, XrefRangeStart = 1309520, XrefRangeEnd = 1309530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowBytesOverflow(EncoderNLS encoder, bool nothingEncoded)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(encoder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nothingEncoded;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_ThrowBytesOverflow_Internal_Void_EncoderNLS_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A11 RID: 10769 RVA: 0x000F1FB8 File Offset: 0x000F01B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1309559, RefRangeEnd = 1309560, XrefRangeStart = 1309538, XrefRangeEnd = 1309559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowCharsOverflow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_ThrowCharsOverflow_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A12 RID: 10770 RVA: 0x000F1FFC File Offset: 0x000F01FC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1309570, RefRangeEnd = 1309577, XrefRangeStart = 1309560, XrefRangeEnd = 1309570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowCharsOverflow(DecoderNLS decoder, bool nothingDecoded)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(decoder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nothingDecoded;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.NativeMethodInfoPtr_ThrowCharsOverflow_Internal_Void_DecoderNLS_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A13 RID: 10771 RVA: 0x000F2068 File Offset: 0x000F0268
		// Note: this type is marked as 'beforefieldinit'.
		static Encoding()
		{
			Il2CppClassPointerStore<Encoding>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Text", "Encoding");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Encoding>.NativeClassPtr);
			Encoding.NativeFieldInfoPtr_defaultEncoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "defaultEncoding");
			Encoding.NativeFieldInfoPtr_unicodeEncoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "unicodeEncoding");
			Encoding.NativeFieldInfoPtr_bigEndianUnicode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "bigEndianUnicode");
			Encoding.NativeFieldInfoPtr_utf7Encoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "utf7Encoding");
			Encoding.NativeFieldInfoPtr_utf8Encoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "utf8Encoding");
			Encoding.NativeFieldInfoPtr_utf32Encoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "utf32Encoding");
			Encoding.NativeFieldInfoPtr_asciiEncoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "asciiEncoding");
			Encoding.NativeFieldInfoPtr_latin1Encoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "latin1Encoding");
			Encoding.NativeFieldInfoPtr_encodings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "encodings");
			Encoding.NativeFieldInfoPtr_m_codePage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "m_codePage");
			Encoding.NativeFieldInfoPtr_dataItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "dataItem");
			Encoding.NativeFieldInfoPtr_m_deserializedFromEverett = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "m_deserializedFromEverett");
			Encoding.NativeFieldInfoPtr_m_isReadOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "m_isReadOnly");
			Encoding.NativeFieldInfoPtr_encoderFallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "encoderFallback");
			Encoding.NativeFieldInfoPtr_decoderFallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "decoderFallback");
			Encoding.NativeFieldInfoPtr_s_InternalSyncObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "s_InternalSyncObject");
			Encoding.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669353);
			Encoding.NativeMethodInfoPtr__ctor_Protected_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669354);
			Encoding.NativeMethodInfoPtr_SetDefaultFallbacks_Internal_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669355);
			Encoding.NativeMethodInfoPtr_OnDeserializing_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669356);
			Encoding.NativeMethodInfoPtr_OnDeserialized_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669357);
			Encoding.NativeMethodInfoPtr_OnDeserializing_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669358);
			Encoding.NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669359);
			Encoding.NativeMethodInfoPtr_OnSerializing_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669360);
			Encoding.NativeMethodInfoPtr_DeserializeEncoding_Internal_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669361);
			Encoding.NativeMethodInfoPtr_SerializeEncoding_Internal_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669362);
			Encoding.NativeMethodInfoPtr_get_InternalSyncObject_Private_Static_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669363);
			Encoding.NativeMethodInfoPtr_GetEncoding_Public_Static_Encoding_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669364);
			Encoding.NativeMethodInfoPtr_GetEncoding_Public_Static_Encoding_Int32_EncoderFallback_DecoderFallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669365);
			Encoding.NativeMethodInfoPtr_GetEncoding_Public_Static_Encoding_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669366);
			Encoding.NativeMethodInfoPtr_GetPreamble_Public_Virtual_New_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669367);
			Encoding.NativeMethodInfoPtr_get_Preamble_Public_Virtual_New_get_ReadOnlySpan_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669368);
			Encoding.NativeMethodInfoPtr_GetDataItem_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669369);
			Encoding.NativeMethodInfoPtr_get_EncodingName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669370);
			Encoding.NativeMethodInfoPtr_get_HeaderName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669371);
			Encoding.NativeMethodInfoPtr_get_WebName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669372);
			Encoding.NativeMethodInfoPtr_get_EncoderFallback_Public_get_EncoderFallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669373);
			Encoding.NativeMethodInfoPtr_set_EncoderFallback_Public_set_Void_EncoderFallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669374);
			Encoding.NativeMethodInfoPtr_get_DecoderFallback_Public_get_DecoderFallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669375);
			Encoding.NativeMethodInfoPtr_set_DecoderFallback_Public_set_Void_DecoderFallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669376);
			Encoding.NativeMethodInfoPtr_Clone_Public_Virtual_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669377);
			Encoding.NativeMethodInfoPtr_get_IsReadOnly_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669378);
			Encoding.NativeMethodInfoPtr_get_ASCII_Public_Static_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669379);
			Encoding.NativeMethodInfoPtr_get_Latin1_Private_Static_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669380);
			Encoding.NativeMethodInfoPtr_GetByteCount_Public_Virtual_New_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669381);
			Encoding.NativeMethodInfoPtr_GetByteCount_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669382);
			Encoding.NativeMethodInfoPtr_GetByteCount_Public_Virtual_New_Int32_ptr_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669383);
			Encoding.NativeMethodInfoPtr_GetByteCount_Internal_Virtual_New_Int32_ptr_Char_Int32_EncoderNLS_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669384);
			Encoding.NativeMethodInfoPtr_GetBytes_Public_Virtual_New_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669385);
			Encoding.NativeMethodInfoPtr_GetBytes_Public_Virtual_New_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669386);
			Encoding.NativeMethodInfoPtr_GetBytes_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Char_Int32_Int32_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669387);
			Encoding.NativeMethodInfoPtr_GetBytes_Public_Virtual_New_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669388);
			Encoding.NativeMethodInfoPtr_GetBytes_Public_Virtual_New_Int32_String_Int32_Int32_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669389);
			Encoding.NativeMethodInfoPtr_GetBytes_Internal_Virtual_New_Int32_ptr_Char_Int32_ptr_Byte_Int32_EncoderNLS_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669390);
			Encoding.NativeMethodInfoPtr_GetBytes_Public_Virtual_New_Int32_ptr_Char_Int32_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669391);
			Encoding.NativeMethodInfoPtr_GetCharCount_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669392);
			Encoding.NativeMethodInfoPtr_GetCharCount_Public_Virtual_New_Int32_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669393);
			Encoding.NativeMethodInfoPtr_GetCharCount_Internal_Virtual_New_Int32_ptr_Byte_Int32_DecoderNLS_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669394);
			Encoding.NativeMethodInfoPtr_GetChars_Public_Virtual_New_Il2CppStructArray_1_Char_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669395);
			Encoding.NativeMethodInfoPtr_GetChars_Public_Virtual_New_Il2CppStructArray_1_Char_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669396);
			Encoding.NativeMethodInfoPtr_GetChars_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669397);
			Encoding.NativeMethodInfoPtr_GetChars_Public_Virtual_New_Int32_ptr_Byte_Int32_ptr_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669398);
			Encoding.NativeMethodInfoPtr_GetChars_Internal_Virtual_New_Int32_ptr_Byte_Int32_ptr_Char_Int32_DecoderNLS_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669399);
			Encoding.NativeMethodInfoPtr_GetString_Public_String_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669400);
			Encoding.NativeMethodInfoPtr_GetString_Public_String_ReadOnlySpan_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669401);
			Encoding.NativeMethodInfoPtr_get_CodePage_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669402);
			Encoding.NativeMethodInfoPtr_GetDecoder_Public_Virtual_New_Decoder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669403);
			Encoding.NativeMethodInfoPtr_CreateDefaultEncoding_Private_Static_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669404);
			Encoding.NativeMethodInfoPtr_setReadOnly_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669405);
			Encoding.NativeMethodInfoPtr_get_Default_Public_Static_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669406);
			Encoding.NativeMethodInfoPtr_GetEncoder_Public_Virtual_New_Encoder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669407);
			Encoding.NativeMethodInfoPtr_GetMaxByteCount_Public_Abstract_Virtual_New_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669408);
			Encoding.NativeMethodInfoPtr_GetMaxCharCount_Public_Abstract_Virtual_New_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669409);
			Encoding.NativeMethodInfoPtr_GetString_Public_Virtual_New_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669410);
			Encoding.NativeMethodInfoPtr_GetString_Public_Virtual_New_String_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669411);
			Encoding.NativeMethodInfoPtr_get_Unicode_Public_Static_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669412);
			Encoding.NativeMethodInfoPtr_get_BigEndianUnicode_Public_Static_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669413);
			Encoding.NativeMethodInfoPtr_get_UTF7_Public_Static_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669414);
			Encoding.NativeMethodInfoPtr_get_UTF8_Public_Static_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669415);
			Encoding.NativeMethodInfoPtr_get_UTF32_Public_Static_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669416);
			Encoding.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669417);
			Encoding.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669418);
			Encoding.NativeMethodInfoPtr_GetBestFitUnicodeToBytesData_Internal_Virtual_New_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669419);
			Encoding.NativeMethodInfoPtr_GetBestFitBytesToUnicodeData_Internal_Virtual_New_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669420);
			Encoding.NativeMethodInfoPtr_ThrowBytesOverflow_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669421);
			Encoding.NativeMethodInfoPtr_ThrowBytesOverflow_Internal_Void_EncoderNLS_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669422);
			Encoding.NativeMethodInfoPtr_ThrowCharsOverflow_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669423);
			Encoding.NativeMethodInfoPtr_ThrowCharsOverflow_Internal_Void_DecoderNLS_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding>.NativeClassPtr, 100669424);
		}

		// Token: 0x06002A14 RID: 10772 RVA: 0x0000215C File Offset: 0x0000035C
		public Encoding(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06002A15 RID: 10773 RVA: 0x000F2778 File Offset: 0x000F0978
		// (set) Token: 0x06002A16 RID: 10774 RVA: 0x000F27A3 File Offset: 0x000F09A3
		public unsafe static Encoding defaultEncoding
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Encoding.NativeFieldInfoPtr_defaultEncoding, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Encoding.NativeFieldInfoPtr_defaultEncoding, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06002A17 RID: 10775 RVA: 0x000F27B8 File Offset: 0x000F09B8
		// (set) Token: 0x06002A18 RID: 10776 RVA: 0x000F27E3 File Offset: 0x000F09E3
		public unsafe static Encoding unicodeEncoding
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Encoding.NativeFieldInfoPtr_unicodeEncoding, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Encoding.NativeFieldInfoPtr_unicodeEncoding, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06002A19 RID: 10777 RVA: 0x000F27F8 File Offset: 0x000F09F8
		// (set) Token: 0x06002A1A RID: 10778 RVA: 0x000F2823 File Offset: 0x000F0A23
		public unsafe static Encoding bigEndianUnicode
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Encoding.NativeFieldInfoPtr_bigEndianUnicode, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Encoding.NativeFieldInfoPtr_bigEndianUnicode, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06002A1B RID: 10779 RVA: 0x000F2838 File Offset: 0x000F0A38
		// (set) Token: 0x06002A1C RID: 10780 RVA: 0x000F2863 File Offset: 0x000F0A63
		public unsafe static Encoding utf7Encoding
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Encoding.NativeFieldInfoPtr_utf7Encoding, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Encoding.NativeFieldInfoPtr_utf7Encoding, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06002A1D RID: 10781 RVA: 0x000F2878 File Offset: 0x000F0A78
		// (set) Token: 0x06002A1E RID: 10782 RVA: 0x000F28A3 File Offset: 0x000F0AA3
		public unsafe static Encoding utf8Encoding
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Encoding.NativeFieldInfoPtr_utf8Encoding, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Encoding.NativeFieldInfoPtr_utf8Encoding, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06002A1F RID: 10783 RVA: 0x000F28B8 File Offset: 0x000F0AB8
		// (set) Token: 0x06002A20 RID: 10784 RVA: 0x000F28E3 File Offset: 0x000F0AE3
		public unsafe static Encoding utf32Encoding
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Encoding.NativeFieldInfoPtr_utf32Encoding, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Encoding.NativeFieldInfoPtr_utf32Encoding, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06002A21 RID: 10785 RVA: 0x000F28F8 File Offset: 0x000F0AF8
		// (set) Token: 0x06002A22 RID: 10786 RVA: 0x000F2923 File Offset: 0x000F0B23
		public unsafe static Encoding asciiEncoding
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Encoding.NativeFieldInfoPtr_asciiEncoding, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Encoding.NativeFieldInfoPtr_asciiEncoding, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06002A23 RID: 10787 RVA: 0x000F2938 File Offset: 0x000F0B38
		// (set) Token: 0x06002A24 RID: 10788 RVA: 0x000F2963 File Offset: 0x000F0B63
		public unsafe static Encoding latin1Encoding
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Encoding.NativeFieldInfoPtr_latin1Encoding, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Encoding.NativeFieldInfoPtr_latin1Encoding, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06002A25 RID: 10789 RVA: 0x000F2978 File Offset: 0x000F0B78
		// (set) Token: 0x06002A26 RID: 10790 RVA: 0x000F29A3 File Offset: 0x000F0BA3
		public unsafe static Dictionary<int, Encoding> encodings
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Encoding.NativeFieldInfoPtr_encodings, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, Encoding>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Encoding.NativeFieldInfoPtr_encodings, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06002A27 RID: 10791 RVA: 0x000F29B8 File Offset: 0x000F0BB8
		// (set) Token: 0x06002A28 RID: 10792 RVA: 0x000F29E0 File Offset: 0x000F0BE0
		public unsafe int m_codePage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.NativeFieldInfoPtr_m_codePage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.NativeFieldInfoPtr_m_codePage)) = value;
			}
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06002A29 RID: 10793 RVA: 0x000F2A04 File Offset: 0x000F0C04
		// (set) Token: 0x06002A2A RID: 10794 RVA: 0x000F2A38 File Offset: 0x000F0C38
		public unsafe CodePageDataItem dataItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.NativeFieldInfoPtr_dataItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodePageDataItem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.NativeFieldInfoPtr_dataItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06002A2B RID: 10795 RVA: 0x000F2A60 File Offset: 0x000F0C60
		// (set) Token: 0x06002A2C RID: 10796 RVA: 0x000F2A88 File Offset: 0x000F0C88
		public unsafe bool m_deserializedFromEverett
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.NativeFieldInfoPtr_m_deserializedFromEverett);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.NativeFieldInfoPtr_m_deserializedFromEverett)) = value;
			}
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06002A2D RID: 10797 RVA: 0x000F2AAC File Offset: 0x000F0CAC
		// (set) Token: 0x06002A2E RID: 10798 RVA: 0x000F2AD4 File Offset: 0x000F0CD4
		public unsafe bool m_isReadOnly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.NativeFieldInfoPtr_m_isReadOnly);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.NativeFieldInfoPtr_m_isReadOnly)) = value;
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06002A2F RID: 10799 RVA: 0x000F2AF8 File Offset: 0x000F0CF8
		// (set) Token: 0x06002A30 RID: 10800 RVA: 0x000F2B2C File Offset: 0x000F0D2C
		public unsafe EncoderFallback encoderFallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.NativeFieldInfoPtr_encoderFallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EncoderFallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.NativeFieldInfoPtr_encoderFallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06002A31 RID: 10801 RVA: 0x000F2B54 File Offset: 0x000F0D54
		// (set) Token: 0x06002A32 RID: 10802 RVA: 0x000F2B88 File Offset: 0x000F0D88
		public unsafe DecoderFallback decoderFallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.NativeFieldInfoPtr_decoderFallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecoderFallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.NativeFieldInfoPtr_decoderFallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06002A33 RID: 10803 RVA: 0x000F2BB0 File Offset: 0x000F0DB0
		// (set) Token: 0x06002A34 RID: 10804 RVA: 0x000F2BDB File Offset: 0x000F0DDB
		public unsafe static Object s_InternalSyncObject
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Encoding.NativeFieldInfoPtr_s_InternalSyncObject, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Encoding.NativeFieldInfoPtr_s_InternalSyncObject, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400258E RID: 9614
		private static readonly IntPtr NativeFieldInfoPtr_defaultEncoding;

		// Token: 0x0400258F RID: 9615
		private static readonly IntPtr NativeFieldInfoPtr_unicodeEncoding;

		// Token: 0x04002590 RID: 9616
		private static readonly IntPtr NativeFieldInfoPtr_bigEndianUnicode;

		// Token: 0x04002591 RID: 9617
		private static readonly IntPtr NativeFieldInfoPtr_utf7Encoding;

		// Token: 0x04002592 RID: 9618
		private static readonly IntPtr NativeFieldInfoPtr_utf8Encoding;

		// Token: 0x04002593 RID: 9619
		private static readonly IntPtr NativeFieldInfoPtr_utf32Encoding;

		// Token: 0x04002594 RID: 9620
		private static readonly IntPtr NativeFieldInfoPtr_asciiEncoding;

		// Token: 0x04002595 RID: 9621
		private static readonly IntPtr NativeFieldInfoPtr_latin1Encoding;

		// Token: 0x04002596 RID: 9622
		private static readonly IntPtr NativeFieldInfoPtr_encodings;

		// Token: 0x04002597 RID: 9623
		private static readonly IntPtr NativeFieldInfoPtr_m_codePage;

		// Token: 0x04002598 RID: 9624
		private static readonly IntPtr NativeFieldInfoPtr_dataItem;

		// Token: 0x04002599 RID: 9625
		private static readonly IntPtr NativeFieldInfoPtr_m_deserializedFromEverett;

		// Token: 0x0400259A RID: 9626
		private static readonly IntPtr NativeFieldInfoPtr_m_isReadOnly;

		// Token: 0x0400259B RID: 9627
		private static readonly IntPtr NativeFieldInfoPtr_encoderFallback;

		// Token: 0x0400259C RID: 9628
		private static readonly IntPtr NativeFieldInfoPtr_decoderFallback;

		// Token: 0x0400259D RID: 9629
		private static readonly IntPtr NativeFieldInfoPtr_s_InternalSyncObject;

		// Token: 0x0400259E RID: 9630
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0400259F RID: 9631
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Int32_0;

		// Token: 0x040025A0 RID: 9632
		private static readonly IntPtr NativeMethodInfoPtr_SetDefaultFallbacks_Internal_Virtual_New_Void_0;

		// Token: 0x040025A1 RID: 9633
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserializing_Internal_Void_0;

		// Token: 0x040025A2 RID: 9634
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserialized_Internal_Void_0;

		// Token: 0x040025A3 RID: 9635
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserializing_Private_Void_StreamingContext_0;

		// Token: 0x040025A4 RID: 9636
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0;

		// Token: 0x040025A5 RID: 9637
		private static readonly IntPtr NativeMethodInfoPtr_OnSerializing_Private_Void_StreamingContext_0;

		// Token: 0x040025A6 RID: 9638
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeEncoding_Internal_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040025A7 RID: 9639
		private static readonly IntPtr NativeMethodInfoPtr_SerializeEncoding_Internal_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040025A8 RID: 9640
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalSyncObject_Private_Static_get_Object_0;

		// Token: 0x040025A9 RID: 9641
		private static readonly IntPtr NativeMethodInfoPtr_GetEncoding_Public_Static_Encoding_Int32_0;

		// Token: 0x040025AA RID: 9642
		private static readonly IntPtr NativeMethodInfoPtr_GetEncoding_Public_Static_Encoding_Int32_EncoderFallback_DecoderFallback_0;

		// Token: 0x040025AB RID: 9643
		private static readonly IntPtr NativeMethodInfoPtr_GetEncoding_Public_Static_Encoding_String_0;

		// Token: 0x040025AC RID: 9644
		private static readonly IntPtr NativeMethodInfoPtr_GetPreamble_Public_Virtual_New_Il2CppStructArray_1_Byte_0;

		// Token: 0x040025AD RID: 9645
		private static readonly IntPtr NativeMethodInfoPtr_get_Preamble_Public_Virtual_New_get_ReadOnlySpan_1_Byte_0;

		// Token: 0x040025AE RID: 9646
		private static readonly IntPtr NativeMethodInfoPtr_GetDataItem_Private_Void_0;

		// Token: 0x040025AF RID: 9647
		private static readonly IntPtr NativeMethodInfoPtr_get_EncodingName_Public_Virtual_New_get_String_0;

		// Token: 0x040025B0 RID: 9648
		private static readonly IntPtr NativeMethodInfoPtr_get_HeaderName_Public_Virtual_New_get_String_0;

		// Token: 0x040025B1 RID: 9649
		private static readonly IntPtr NativeMethodInfoPtr_get_WebName_Public_Virtual_New_get_String_0;

		// Token: 0x040025B2 RID: 9650
		private static readonly IntPtr NativeMethodInfoPtr_get_EncoderFallback_Public_get_EncoderFallback_0;

		// Token: 0x040025B3 RID: 9651
		private static readonly IntPtr NativeMethodInfoPtr_set_EncoderFallback_Public_set_Void_EncoderFallback_0;

		// Token: 0x040025B4 RID: 9652
		private static readonly IntPtr NativeMethodInfoPtr_get_DecoderFallback_Public_get_DecoderFallback_0;

		// Token: 0x040025B5 RID: 9653
		private static readonly IntPtr NativeMethodInfoPtr_set_DecoderFallback_Public_set_Void_DecoderFallback_0;

		// Token: 0x040025B6 RID: 9654
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_New_Object_0;

		// Token: 0x040025B7 RID: 9655
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReadOnly_Public_get_Boolean_0;

		// Token: 0x040025B8 RID: 9656
		private static readonly IntPtr NativeMethodInfoPtr_get_ASCII_Public_Static_get_Encoding_0;

		// Token: 0x040025B9 RID: 9657
		private static readonly IntPtr NativeMethodInfoPtr_get_Latin1_Private_Static_get_Encoding_0;

		// Token: 0x040025BA RID: 9658
		private static readonly IntPtr NativeMethodInfoPtr_GetByteCount_Public_Virtual_New_Int32_String_0;

		// Token: 0x040025BB RID: 9659
		private static readonly IntPtr NativeMethodInfoPtr_GetByteCount_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x040025BC RID: 9660
		private static readonly IntPtr NativeMethodInfoPtr_GetByteCount_Public_Virtual_New_Int32_ptr_Char_Int32_0;

		// Token: 0x040025BD RID: 9661
		private static readonly IntPtr NativeMethodInfoPtr_GetByteCount_Internal_Virtual_New_Int32_ptr_Char_Int32_EncoderNLS_0;

		// Token: 0x040025BE RID: 9662
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Virtual_New_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Char_0;

		// Token: 0x040025BF RID: 9663
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Virtual_New_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x040025C0 RID: 9664
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Char_Int32_Int32_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040025C1 RID: 9665
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Virtual_New_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x040025C2 RID: 9666
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Virtual_New_Int32_String_Int32_Int32_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040025C3 RID: 9667
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Internal_Virtual_New_Int32_ptr_Char_Int32_ptr_Byte_Int32_EncoderNLS_0;

		// Token: 0x040025C4 RID: 9668
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Virtual_New_Int32_ptr_Char_Int32_ptr_Byte_Int32_0;

		// Token: 0x040025C5 RID: 9669
		private static readonly IntPtr NativeMethodInfoPtr_GetCharCount_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x040025C6 RID: 9670
		private static readonly IntPtr NativeMethodInfoPtr_GetCharCount_Public_Virtual_New_Int32_ptr_Byte_Int32_0;

		// Token: 0x040025C7 RID: 9671
		private static readonly IntPtr NativeMethodInfoPtr_GetCharCount_Internal_Virtual_New_Int32_ptr_Byte_Int32_DecoderNLS_0;

		// Token: 0x040025C8 RID: 9672
		private static readonly IntPtr NativeMethodInfoPtr_GetChars_Public_Virtual_New_Il2CppStructArray_1_Char_Il2CppStructArray_1_Byte_0;

		// Token: 0x040025C9 RID: 9673
		private static readonly IntPtr NativeMethodInfoPtr_GetChars_Public_Virtual_New_Il2CppStructArray_1_Char_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x040025CA RID: 9674
		private static readonly IntPtr NativeMethodInfoPtr_GetChars_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Char_Int32_0;

		// Token: 0x040025CB RID: 9675
		private static readonly IntPtr NativeMethodInfoPtr_GetChars_Public_Virtual_New_Int32_ptr_Byte_Int32_ptr_Char_Int32_0;

		// Token: 0x040025CC RID: 9676
		private static readonly IntPtr NativeMethodInfoPtr_GetChars_Internal_Virtual_New_Int32_ptr_Byte_Int32_ptr_Char_Int32_DecoderNLS_0;

		// Token: 0x040025CD RID: 9677
		private static readonly IntPtr NativeMethodInfoPtr_GetString_Public_String_ptr_Byte_Int32_0;

		// Token: 0x040025CE RID: 9678
		private static readonly IntPtr NativeMethodInfoPtr_GetString_Public_String_ReadOnlySpan_1_Byte_0;

		// Token: 0x040025CF RID: 9679
		private static readonly IntPtr NativeMethodInfoPtr_get_CodePage_Public_Virtual_New_get_Int32_0;

		// Token: 0x040025D0 RID: 9680
		private static readonly IntPtr NativeMethodInfoPtr_GetDecoder_Public_Virtual_New_Decoder_0;

		// Token: 0x040025D1 RID: 9681
		private static readonly IntPtr NativeMethodInfoPtr_CreateDefaultEncoding_Private_Static_Encoding_0;

		// Token: 0x040025D2 RID: 9682
		private static readonly IntPtr NativeMethodInfoPtr_setReadOnly_Internal_Void_Boolean_0;

		// Token: 0x040025D3 RID: 9683
		private static readonly IntPtr NativeMethodInfoPtr_get_Default_Public_Static_get_Encoding_0;

		// Token: 0x040025D4 RID: 9684
		private static readonly IntPtr NativeMethodInfoPtr_GetEncoder_Public_Virtual_New_Encoder_0;

		// Token: 0x040025D5 RID: 9685
		private static readonly IntPtr NativeMethodInfoPtr_GetMaxByteCount_Public_Abstract_Virtual_New_Int32_Int32_0;

		// Token: 0x040025D6 RID: 9686
		private static readonly IntPtr NativeMethodInfoPtr_GetMaxCharCount_Public_Abstract_Virtual_New_Int32_Int32_0;

		// Token: 0x040025D7 RID: 9687
		private static readonly IntPtr NativeMethodInfoPtr_GetString_Public_Virtual_New_String_Il2CppStructArray_1_Byte_0;

		// Token: 0x040025D8 RID: 9688
		private static readonly IntPtr NativeMethodInfoPtr_GetString_Public_Virtual_New_String_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x040025D9 RID: 9689
		private static readonly IntPtr NativeMethodInfoPtr_get_Unicode_Public_Static_get_Encoding_0;

		// Token: 0x040025DA RID: 9690
		private static readonly IntPtr NativeMethodInfoPtr_get_BigEndianUnicode_Public_Static_get_Encoding_0;

		// Token: 0x040025DB RID: 9691
		private static readonly IntPtr NativeMethodInfoPtr_get_UTF7_Public_Static_get_Encoding_0;

		// Token: 0x040025DC RID: 9692
		private static readonly IntPtr NativeMethodInfoPtr_get_UTF8_Public_Static_get_Encoding_0;

		// Token: 0x040025DD RID: 9693
		private static readonly IntPtr NativeMethodInfoPtr_get_UTF32_Public_Static_get_Encoding_0;

		// Token: 0x040025DE RID: 9694
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040025DF RID: 9695
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040025E0 RID: 9696
		private static readonly IntPtr NativeMethodInfoPtr_GetBestFitUnicodeToBytesData_Internal_Virtual_New_Il2CppStructArray_1_Char_0;

		// Token: 0x040025E1 RID: 9697
		private static readonly IntPtr NativeMethodInfoPtr_GetBestFitBytesToUnicodeData_Internal_Virtual_New_Il2CppStructArray_1_Char_0;

		// Token: 0x040025E2 RID: 9698
		private static readonly IntPtr NativeMethodInfoPtr_ThrowBytesOverflow_Internal_Void_0;

		// Token: 0x040025E3 RID: 9699
		private static readonly IntPtr NativeMethodInfoPtr_ThrowBytesOverflow_Internal_Void_EncoderNLS_Boolean_0;

		// Token: 0x040025E4 RID: 9700
		private static readonly IntPtr NativeMethodInfoPtr_ThrowCharsOverflow_Internal_Void_0;

		// Token: 0x040025E5 RID: 9701
		private static readonly IntPtr NativeMethodInfoPtr_ThrowCharsOverflow_Internal_Void_DecoderNLS_Boolean_0;

		// Token: 0x0200036C RID: 876
		[Serializable]
		public class DefaultEncoder : Encoder
		{
			// Token: 0x06002A35 RID: 10805 RVA: 0x000F2BF0 File Offset: 0x000F0DF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308310, XrefRangeEnd = 1308312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DefaultEncoder(Encoding encoding)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Encoding.DefaultEncoder>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(encoding);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.DefaultEncoder.NativeMethodInfoPtr__ctor_Public_Void_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002A36 RID: 10806 RVA: 0x000F2C54 File Offset: 0x000F0E54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308312, XrefRangeEnd = 1308350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DefaultEncoder(SerializationInfo info, StreamingContext context)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Encoding.DefaultEncoder>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.DefaultEncoder.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002A37 RID: 10807 RVA: 0x000F2CD4 File Offset: 0x000F0ED4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308350, XrefRangeEnd = 1308353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual Object GetRealObject(StreamingContext context)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.DefaultEncoder.NativeMethodInfoPtr_GetRealObject_Public_Virtual_Final_New_Object_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06002A38 RID: 10808 RVA: 0x000F2D48 File Offset: 0x000F0F48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308353, XrefRangeEnd = 1308363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo info, StreamingContext context)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.DefaultEncoder.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002A39 RID: 10809 RVA: 0x000F2DC0 File Offset: 0x000F0FC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308363, XrefRangeEnd = 1308364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetByteCount(Il2CppStructArray<char> chars, int index, int count, bool flush)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flush;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.DefaultEncoder.NativeMethodInfoPtr_GetByteCount_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002A3A RID: 10810 RVA: 0x000F2E6C File Offset: 0x000F106C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308364, XrefRangeEnd = 1308365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetByteCount(char* chars, int count, bool flush)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flush;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.DefaultEncoder.NativeMethodInfoPtr_GetByteCount_Public_Virtual_Int32_ptr_Char_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002A3B RID: 10811 RVA: 0x000F2F04 File Offset: 0x000F1104
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308365, XrefRangeEnd = 1308366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetBytes(Il2CppStructArray<char> chars, int charIndex, int charCount, Il2CppStructArray<byte> bytes, int byteIndex, bool flush)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charIndex;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bytes);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteIndex;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flush;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.DefaultEncoder.NativeMethodInfoPtr_GetBytes_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_Il2CppStructArray_1_Byte_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002A3C RID: 10812 RVA: 0x000F2FDC File Offset: 0x000F11DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308366, XrefRangeEnd = 1308367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, bool flush)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bytes);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteCount;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flush;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.DefaultEncoder.NativeMethodInfoPtr_GetBytes_Public_Virtual_Int32_ptr_Char_Int32_ptr_Byte_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002A3D RID: 10813 RVA: 0x000F30A0 File Offset: 0x000F12A0
			// Note: this type is marked as 'beforefieldinit'.
			static DefaultEncoder()
			{
				Il2CppClassPointerStore<Encoding.DefaultEncoder>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "DefaultEncoder");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Encoding.DefaultEncoder>.NativeClassPtr);
				Encoding.DefaultEncoder.NativeFieldInfoPtr_m_encoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.DefaultEncoder>.NativeClassPtr, "m_encoding");
				Encoding.DefaultEncoder.NativeFieldInfoPtr_m_hasInitializedEncoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.DefaultEncoder>.NativeClassPtr, "m_hasInitializedEncoding");
				Encoding.DefaultEncoder.NativeFieldInfoPtr_charLeftOver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.DefaultEncoder>.NativeClassPtr, "charLeftOver");
				Encoding.DefaultEncoder.NativeMethodInfoPtr__ctor_Public_Void_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.DefaultEncoder>.NativeClassPtr, 100669425);
				Encoding.DefaultEncoder.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.DefaultEncoder>.NativeClassPtr, 100669426);
				Encoding.DefaultEncoder.NativeMethodInfoPtr_GetRealObject_Public_Virtual_Final_New_Object_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.DefaultEncoder>.NativeClassPtr, 100669427);
				Encoding.DefaultEncoder.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.DefaultEncoder>.NativeClassPtr, 100669428);
				Encoding.DefaultEncoder.NativeMethodInfoPtr_GetByteCount_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.DefaultEncoder>.NativeClassPtr, 100669429);
				Encoding.DefaultEncoder.NativeMethodInfoPtr_GetByteCount_Public_Virtual_Int32_ptr_Char_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.DefaultEncoder>.NativeClassPtr, 100669430);
				Encoding.DefaultEncoder.NativeMethodInfoPtr_GetBytes_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_Il2CppStructArray_1_Byte_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.DefaultEncoder>.NativeClassPtr, 100669431);
				Encoding.DefaultEncoder.NativeMethodInfoPtr_GetBytes_Public_Virtual_Int32_ptr_Char_Int32_ptr_Byte_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.DefaultEncoder>.NativeClassPtr, 100669432);
			}

			// Token: 0x06002A3E RID: 10814 RVA: 0x000E4D78 File Offset: 0x000E2F78
			public DefaultEncoder(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000892 RID: 2194
			// (get) Token: 0x06002A3F RID: 10815 RVA: 0x000F31A8 File Offset: 0x000F13A8
			// (set) Token: 0x06002A40 RID: 10816 RVA: 0x000F31DC File Offset: 0x000F13DC
			public unsafe Encoding m_encoding
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.DefaultEncoder.NativeFieldInfoPtr_m_encoding);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.DefaultEncoder.NativeFieldInfoPtr_m_encoding), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000893 RID: 2195
			// (get) Token: 0x06002A41 RID: 10817 RVA: 0x000F3204 File Offset: 0x000F1404
			// (set) Token: 0x06002A42 RID: 10818 RVA: 0x000F322C File Offset: 0x000F142C
			public unsafe bool m_hasInitializedEncoding
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.DefaultEncoder.NativeFieldInfoPtr_m_hasInitializedEncoding);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.DefaultEncoder.NativeFieldInfoPtr_m_hasInitializedEncoding)) = value;
				}
			}

			// Token: 0x17000894 RID: 2196
			// (get) Token: 0x06002A43 RID: 10819 RVA: 0x000F3250 File Offset: 0x000F1450
			// (set) Token: 0x06002A44 RID: 10820 RVA: 0x000F3278 File Offset: 0x000F1478
			public unsafe char charLeftOver
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.DefaultEncoder.NativeFieldInfoPtr_charLeftOver);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.DefaultEncoder.NativeFieldInfoPtr_charLeftOver)) = value;
				}
			}

			// Token: 0x040025E6 RID: 9702
			private static readonly IntPtr NativeFieldInfoPtr_m_encoding;

			// Token: 0x040025E7 RID: 9703
			private static readonly IntPtr NativeFieldInfoPtr_m_hasInitializedEncoding;

			// Token: 0x040025E8 RID: 9704
			private static readonly IntPtr NativeFieldInfoPtr_charLeftOver;

			// Token: 0x040025E9 RID: 9705
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Encoding_0;

			// Token: 0x040025EA RID: 9706
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0;

			// Token: 0x040025EB RID: 9707
			private static readonly IntPtr NativeMethodInfoPtr_GetRealObject_Public_Virtual_Final_New_Object_StreamingContext_0;

			// Token: 0x040025EC RID: 9708
			private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

			// Token: 0x040025ED RID: 9709
			private static readonly IntPtr NativeMethodInfoPtr_GetByteCount_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_Boolean_0;

			// Token: 0x040025EE RID: 9710
			private static readonly IntPtr NativeMethodInfoPtr_GetByteCount_Public_Virtual_Int32_ptr_Char_Int32_Boolean_0;

			// Token: 0x040025EF RID: 9711
			private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_Il2CppStructArray_1_Byte_Int32_Boolean_0;

			// Token: 0x040025F0 RID: 9712
			private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Virtual_Int32_ptr_Char_Int32_ptr_Byte_Int32_Boolean_0;
		}

		// Token: 0x0200036D RID: 877
		[Serializable]
		public class DefaultDecoder : Decoder
		{
			// Token: 0x06002A45 RID: 10821 RVA: 0x000F329C File Offset: 0x000F149C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DefaultDecoder(Encoding encoding)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Encoding.DefaultDecoder>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(encoding);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.DefaultDecoder.NativeMethodInfoPtr__ctor_Public_Void_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002A46 RID: 10822 RVA: 0x000F3300 File Offset: 0x000F1500
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308367, XrefRangeEnd = 1308397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DefaultDecoder(SerializationInfo info, StreamingContext context)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Encoding.DefaultDecoder>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.DefaultDecoder.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002A47 RID: 10823 RVA: 0x000F3380 File Offset: 0x000F1580
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308397, XrefRangeEnd = 1308398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual Object GetRealObject(StreamingContext context)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.DefaultDecoder.NativeMethodInfoPtr_GetRealObject_Public_Virtual_Final_New_Object_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06002A48 RID: 10824 RVA: 0x000F33F4 File Offset: 0x000F15F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308398, XrefRangeEnd = 1308408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo info, StreamingContext context)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.DefaultDecoder.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002A49 RID: 10825 RVA: 0x000F346C File Offset: 0x000F166C
			[CallerCount(0)]
			public unsafe override int GetCharCount(Il2CppStructArray<byte> bytes, int index, int count)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.DefaultDecoder.NativeMethodInfoPtr_GetCharCount_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002A4A RID: 10826 RVA: 0x000F3504 File Offset: 0x000F1704
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308408, XrefRangeEnd = 1308409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetCharCount(Il2CppStructArray<byte> bytes, int index, int count, bool flush)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flush;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.DefaultDecoder.NativeMethodInfoPtr_GetCharCount_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002A4B RID: 10827 RVA: 0x000F35B0 File Offset: 0x000F17B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308409, XrefRangeEnd = 1308410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetCharCount(byte* bytes, int count, bool flush)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flush;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.DefaultDecoder.NativeMethodInfoPtr_GetCharCount_Public_Virtual_Int32_ptr_Byte_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002A4C RID: 10828 RVA: 0x000F3648 File Offset: 0x000F1848
			[CallerCount(0)]
			public unsafe override int GetChars(Il2CppStructArray<byte> bytes, int byteIndex, int byteCount, Il2CppStructArray<char> chars, int charIndex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteIndex;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chars);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.DefaultDecoder.NativeMethodInfoPtr_GetChars_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Char_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002A4D RID: 10829 RVA: 0x000F370C File Offset: 0x000F190C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308410, XrefRangeEnd = 1308411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetChars(Il2CppStructArray<byte> bytes, int byteIndex, int byteCount, Il2CppStructArray<char> chars, int charIndex, bool flush)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteIndex;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chars);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charIndex;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flush;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.DefaultDecoder.NativeMethodInfoPtr_GetChars_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Char_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002A4E RID: 10830 RVA: 0x000F37E4 File Offset: 0x000F19E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308411, XrefRangeEnd = 1308412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, bool flush)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chars);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charCount;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flush;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Encoding.DefaultDecoder.NativeMethodInfoPtr_GetChars_Public_Virtual_Int32_ptr_Byte_Int32_ptr_Char_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002A4F RID: 10831 RVA: 0x000F38A8 File Offset: 0x000F1AA8
			// Note: this type is marked as 'beforefieldinit'.
			static DefaultDecoder()
			{
				Il2CppClassPointerStore<Encoding.DefaultDecoder>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "DefaultDecoder");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Encoding.DefaultDecoder>.NativeClassPtr);
				Encoding.DefaultDecoder.NativeFieldInfoPtr_m_encoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.DefaultDecoder>.NativeClassPtr, "m_encoding");
				Encoding.DefaultDecoder.NativeFieldInfoPtr_m_hasInitializedEncoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.DefaultDecoder>.NativeClassPtr, "m_hasInitializedEncoding");
				Encoding.DefaultDecoder.NativeMethodInfoPtr__ctor_Public_Void_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.DefaultDecoder>.NativeClassPtr, 100669433);
				Encoding.DefaultDecoder.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.DefaultDecoder>.NativeClassPtr, 100669434);
				Encoding.DefaultDecoder.NativeMethodInfoPtr_GetRealObject_Public_Virtual_Final_New_Object_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.DefaultDecoder>.NativeClassPtr, 100669435);
				Encoding.DefaultDecoder.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.DefaultDecoder>.NativeClassPtr, 100669436);
				Encoding.DefaultDecoder.NativeMethodInfoPtr_GetCharCount_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.DefaultDecoder>.NativeClassPtr, 100669437);
				Encoding.DefaultDecoder.NativeMethodInfoPtr_GetCharCount_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.DefaultDecoder>.NativeClassPtr, 100669438);
				Encoding.DefaultDecoder.NativeMethodInfoPtr_GetCharCount_Public_Virtual_Int32_ptr_Byte_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.DefaultDecoder>.NativeClassPtr, 100669439);
				Encoding.DefaultDecoder.NativeMethodInfoPtr_GetChars_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.DefaultDecoder>.NativeClassPtr, 100669440);
				Encoding.DefaultDecoder.NativeMethodInfoPtr_GetChars_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Char_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.DefaultDecoder>.NativeClassPtr, 100669441);
				Encoding.DefaultDecoder.NativeMethodInfoPtr_GetChars_Public_Virtual_Int32_ptr_Byte_Int32_ptr_Char_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.DefaultDecoder>.NativeClassPtr, 100669442);
			}

			// Token: 0x06002A50 RID: 10832 RVA: 0x000E1464 File Offset: 0x000DF664
			public DefaultDecoder(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000895 RID: 2197
			// (get) Token: 0x06002A51 RID: 10833 RVA: 0x000F39C4 File Offset: 0x000F1BC4
			// (set) Token: 0x06002A52 RID: 10834 RVA: 0x000F39F8 File Offset: 0x000F1BF8
			public unsafe Encoding m_encoding
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.DefaultDecoder.NativeFieldInfoPtr_m_encoding);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.DefaultDecoder.NativeFieldInfoPtr_m_encoding), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000896 RID: 2198
			// (get) Token: 0x06002A53 RID: 10835 RVA: 0x000F3A20 File Offset: 0x000F1C20
			// (set) Token: 0x06002A54 RID: 10836 RVA: 0x000F3A48 File Offset: 0x000F1C48
			public unsafe bool m_hasInitializedEncoding
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.DefaultDecoder.NativeFieldInfoPtr_m_hasInitializedEncoding);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.DefaultDecoder.NativeFieldInfoPtr_m_hasInitializedEncoding)) = value;
				}
			}

			// Token: 0x040025F1 RID: 9713
			private static readonly IntPtr NativeFieldInfoPtr_m_encoding;

			// Token: 0x040025F2 RID: 9714
			private static readonly IntPtr NativeFieldInfoPtr_m_hasInitializedEncoding;

			// Token: 0x040025F3 RID: 9715
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Encoding_0;

			// Token: 0x040025F4 RID: 9716
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0;

			// Token: 0x040025F5 RID: 9717
			private static readonly IntPtr NativeMethodInfoPtr_GetRealObject_Public_Virtual_Final_New_Object_StreamingContext_0;

			// Token: 0x040025F6 RID: 9718
			private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

			// Token: 0x040025F7 RID: 9719
			private static readonly IntPtr NativeMethodInfoPtr_GetCharCount_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0;

			// Token: 0x040025F8 RID: 9720
			private static readonly IntPtr NativeMethodInfoPtr_GetCharCount_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Boolean_0;

			// Token: 0x040025F9 RID: 9721
			private static readonly IntPtr NativeMethodInfoPtr_GetCharCount_Public_Virtual_Int32_ptr_Byte_Int32_Boolean_0;

			// Token: 0x040025FA RID: 9722
			private static readonly IntPtr NativeMethodInfoPtr_GetChars_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Char_Int32_0;

			// Token: 0x040025FB RID: 9723
			private static readonly IntPtr NativeMethodInfoPtr_GetChars_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Char_Int32_Boolean_0;

			// Token: 0x040025FC RID: 9724
			private static readonly IntPtr NativeMethodInfoPtr_GetChars_Public_Virtual_Int32_ptr_Byte_Int32_ptr_Char_Int32_Boolean_0;
		}

		// Token: 0x0200036E RID: 878
		public class EncodingCharBuffer : Object
		{
			// Token: 0x06002A55 RID: 10837 RVA: 0x000F3A6C File Offset: 0x000F1C6C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1308420, RefRangeEnd = 1308421, XrefRangeStart = 1308412, XrefRangeEnd = 1308420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EncodingCharBuffer(Encoding enc, DecoderNLS decoder, char* charStart, int charCount, byte* byteStart, int byteCount)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(enc);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(decoder);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(charStart);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charCount;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(byteStart);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingCharBuffer.NativeMethodInfoPtr__ctor_Internal_Void_Encoding_DecoderNLS_ptr_Char_Int32_ptr_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002A56 RID: 10838 RVA: 0x000F3B3C File Offset: 0x000F1D3C
			[CallerCount(0)]
			public unsafe bool AddChar(char ch, int numBytes)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref ch;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numBytes;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingCharBuffer.NativeMethodInfoPtr_AddChar_Internal_Boolean_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002A57 RID: 10839 RVA: 0x000F3BB4 File Offset: 0x000F1DB4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1308421, RefRangeEnd = 1308423, XrefRangeStart = 1308421, XrefRangeEnd = 1308421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool AddChar(char ch)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref ch;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingCharBuffer.NativeMethodInfoPtr_AddChar_Internal_Boolean_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002A58 RID: 10840 RVA: 0x000F3C18 File Offset: 0x000F1E18
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1308423, RefRangeEnd = 1308424, XrefRangeStart = 1308423, XrefRangeEnd = 1308423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void AdjustBytes(int count)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref count;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingCharBuffer.NativeMethodInfoPtr_AdjustBytes_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x170008A1 RID: 2209
			// (get) Token: 0x06002A59 RID: 10841 RVA: 0x000F3C6C File Offset: 0x000F1E6C
			public unsafe bool MoreData
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1308424, RefRangeEnd = 1308425, XrefRangeStart = 1308424, XrefRangeEnd = 1308424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingCharBuffer.NativeMethodInfoPtr_get_MoreData_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002A5A RID: 10842 RVA: 0x000F3CBC File Offset: 0x000F1EBC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1308425, RefRangeEnd = 1308426, XrefRangeStart = 1308425, XrefRangeEnd = 1308425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe byte GetNextByte()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingCharBuffer.NativeMethodInfoPtr_GetNextByte_Internal_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170008A2 RID: 2210
			// (get) Token: 0x06002A5B RID: 10843 RVA: 0x000F3D0C File Offset: 0x000F1F0C
			public unsafe int BytesUsed
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1308426, RefRangeEnd = 1308427, XrefRangeStart = 1308426, XrefRangeEnd = 1308426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingCharBuffer.NativeMethodInfoPtr_get_BytesUsed_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002A5C RID: 10844 RVA: 0x000F3D5C File Offset: 0x000F1F5C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1308433, RefRangeEnd = 1308434, XrefRangeStart = 1308427, XrefRangeEnd = 1308433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Fallback(byte fallbackByte)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref fallbackByte;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingCharBuffer.NativeMethodInfoPtr_Fallback_Internal_Boolean_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002A5D RID: 10845 RVA: 0x000F3DC0 File Offset: 0x000F1FC0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1308435, RefRangeEnd = 1308436, XrefRangeStart = 1308434, XrefRangeEnd = 1308435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Fallback(Il2CppStructArray<byte> byteBuffer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(byteBuffer);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingCharBuffer.NativeMethodInfoPtr_Fallback_Internal_Boolean_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170008A3 RID: 2211
			// (get) Token: 0x06002A5E RID: 10846 RVA: 0x000F3E28 File Offset: 0x000F2028
			public unsafe int Count
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingCharBuffer.NativeMethodInfoPtr_get_Count_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002A5F RID: 10847 RVA: 0x000F3E78 File Offset: 0x000F2078
			// Note: this type is marked as 'beforefieldinit'.
			static EncodingCharBuffer()
			{
				Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "EncodingCharBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr);
				Encoding.EncodingCharBuffer.NativeFieldInfoPtr_chars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, "chars");
				Encoding.EncodingCharBuffer.NativeFieldInfoPtr_charStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, "charStart");
				Encoding.EncodingCharBuffer.NativeFieldInfoPtr_charEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, "charEnd");
				Encoding.EncodingCharBuffer.NativeFieldInfoPtr_charCountResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, "charCountResult");
				Encoding.EncodingCharBuffer.NativeFieldInfoPtr_enc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, "enc");
				Encoding.EncodingCharBuffer.NativeFieldInfoPtr_decoder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, "decoder");
				Encoding.EncodingCharBuffer.NativeFieldInfoPtr_byteStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, "byteStart");
				Encoding.EncodingCharBuffer.NativeFieldInfoPtr_byteEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, "byteEnd");
				Encoding.EncodingCharBuffer.NativeFieldInfoPtr_bytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, "bytes");
				Encoding.EncodingCharBuffer.NativeFieldInfoPtr_fallbackBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, "fallbackBuffer");
				Encoding.EncodingCharBuffer.NativeMethodInfoPtr__ctor_Internal_Void_Encoding_DecoderNLS_ptr_Char_Int32_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, 100669443);
				Encoding.EncodingCharBuffer.NativeMethodInfoPtr_AddChar_Internal_Boolean_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, 100669444);
				Encoding.EncodingCharBuffer.NativeMethodInfoPtr_AddChar_Internal_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, 100669445);
				Encoding.EncodingCharBuffer.NativeMethodInfoPtr_AdjustBytes_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, 100669446);
				Encoding.EncodingCharBuffer.NativeMethodInfoPtr_get_MoreData_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, 100669447);
				Encoding.EncodingCharBuffer.NativeMethodInfoPtr_GetNextByte_Internal_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, 100669448);
				Encoding.EncodingCharBuffer.NativeMethodInfoPtr_get_BytesUsed_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, 100669449);
				Encoding.EncodingCharBuffer.NativeMethodInfoPtr_Fallback_Internal_Boolean_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, 100669450);
				Encoding.EncodingCharBuffer.NativeMethodInfoPtr_Fallback_Internal_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, 100669451);
				Encoding.EncodingCharBuffer.NativeMethodInfoPtr_get_Count_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingCharBuffer>.NativeClassPtr, 100669452);
			}

			// Token: 0x06002A60 RID: 10848 RVA: 0x0000215C File Offset: 0x0000035C
			public EncodingCharBuffer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000897 RID: 2199
			// (get) Token: 0x06002A61 RID: 10849 RVA: 0x000F4034 File Offset: 0x000F2234
			// (set) Token: 0x06002A62 RID: 10850 RVA: 0x000F4068 File Offset: 0x000F2268
			public unsafe char* chars
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_chars);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<char*>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_chars), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000898 RID: 2200
			// (get) Token: 0x06002A63 RID: 10851 RVA: 0x000F4090 File Offset: 0x000F2290
			// (set) Token: 0x06002A64 RID: 10852 RVA: 0x000F40C4 File Offset: 0x000F22C4
			public unsafe char* charStart
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_charStart);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<char*>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_charStart), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000899 RID: 2201
			// (get) Token: 0x06002A65 RID: 10853 RVA: 0x000F40EC File Offset: 0x000F22EC
			// (set) Token: 0x06002A66 RID: 10854 RVA: 0x000F4120 File Offset: 0x000F2320
			public unsafe char* charEnd
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_charEnd);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<char*>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_charEnd), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700089A RID: 2202
			// (get) Token: 0x06002A67 RID: 10855 RVA: 0x000F4148 File Offset: 0x000F2348
			// (set) Token: 0x06002A68 RID: 10856 RVA: 0x000F4170 File Offset: 0x000F2370
			public unsafe int charCountResult
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_charCountResult);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_charCountResult)) = value;
				}
			}

			// Token: 0x1700089B RID: 2203
			// (get) Token: 0x06002A69 RID: 10857 RVA: 0x000F4194 File Offset: 0x000F2394
			// (set) Token: 0x06002A6A RID: 10858 RVA: 0x000F41C8 File Offset: 0x000F23C8
			public unsafe Encoding enc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_enc);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_enc), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700089C RID: 2204
			// (get) Token: 0x06002A6B RID: 10859 RVA: 0x000F41F0 File Offset: 0x000F23F0
			// (set) Token: 0x06002A6C RID: 10860 RVA: 0x000F4224 File Offset: 0x000F2424
			public unsafe DecoderNLS decoder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_decoder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecoderNLS>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_decoder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700089D RID: 2205
			// (get) Token: 0x06002A6D RID: 10861 RVA: 0x000F424C File Offset: 0x000F244C
			// (set) Token: 0x06002A6E RID: 10862 RVA: 0x000F4280 File Offset: 0x000F2480
			public unsafe byte* byteStart
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_byteStart);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_byteStart), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700089E RID: 2206
			// (get) Token: 0x06002A6F RID: 10863 RVA: 0x000F42A8 File Offset: 0x000F24A8
			// (set) Token: 0x06002A70 RID: 10864 RVA: 0x000F42DC File Offset: 0x000F24DC
			public unsafe byte* byteEnd
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_byteEnd);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_byteEnd), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700089F RID: 2207
			// (get) Token: 0x06002A71 RID: 10865 RVA: 0x000F4304 File Offset: 0x000F2504
			// (set) Token: 0x06002A72 RID: 10866 RVA: 0x000F4338 File Offset: 0x000F2538
			public unsafe byte* bytes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_bytes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_bytes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008A0 RID: 2208
			// (get) Token: 0x06002A73 RID: 10867 RVA: 0x000F4360 File Offset: 0x000F2560
			// (set) Token: 0x06002A74 RID: 10868 RVA: 0x000F4394 File Offset: 0x000F2594
			public unsafe DecoderFallbackBuffer fallbackBuffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_fallbackBuffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecoderFallbackBuffer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingCharBuffer.NativeFieldInfoPtr_fallbackBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040025FD RID: 9725
			private static readonly IntPtr NativeFieldInfoPtr_chars;

			// Token: 0x040025FE RID: 9726
			private static readonly IntPtr NativeFieldInfoPtr_charStart;

			// Token: 0x040025FF RID: 9727
			private static readonly IntPtr NativeFieldInfoPtr_charEnd;

			// Token: 0x04002600 RID: 9728
			private static readonly IntPtr NativeFieldInfoPtr_charCountResult;

			// Token: 0x04002601 RID: 9729
			private static readonly IntPtr NativeFieldInfoPtr_enc;

			// Token: 0x04002602 RID: 9730
			private static readonly IntPtr NativeFieldInfoPtr_decoder;

			// Token: 0x04002603 RID: 9731
			private static readonly IntPtr NativeFieldInfoPtr_byteStart;

			// Token: 0x04002604 RID: 9732
			private static readonly IntPtr NativeFieldInfoPtr_byteEnd;

			// Token: 0x04002605 RID: 9733
			private static readonly IntPtr NativeFieldInfoPtr_bytes;

			// Token: 0x04002606 RID: 9734
			private static readonly IntPtr NativeFieldInfoPtr_fallbackBuffer;

			// Token: 0x04002607 RID: 9735
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Encoding_DecoderNLS_ptr_Char_Int32_ptr_Byte_Int32_0;

			// Token: 0x04002608 RID: 9736
			private static readonly IntPtr NativeMethodInfoPtr_AddChar_Internal_Boolean_Char_Int32_0;

			// Token: 0x04002609 RID: 9737
			private static readonly IntPtr NativeMethodInfoPtr_AddChar_Internal_Boolean_Char_0;

			// Token: 0x0400260A RID: 9738
			private static readonly IntPtr NativeMethodInfoPtr_AdjustBytes_Internal_Void_Int32_0;

			// Token: 0x0400260B RID: 9739
			private static readonly IntPtr NativeMethodInfoPtr_get_MoreData_Internal_get_Boolean_0;

			// Token: 0x0400260C RID: 9740
			private static readonly IntPtr NativeMethodInfoPtr_GetNextByte_Internal_Byte_0;

			// Token: 0x0400260D RID: 9741
			private static readonly IntPtr NativeMethodInfoPtr_get_BytesUsed_Internal_get_Int32_0;

			// Token: 0x0400260E RID: 9742
			private static readonly IntPtr NativeMethodInfoPtr_Fallback_Internal_Boolean_Byte_0;

			// Token: 0x0400260F RID: 9743
			private static readonly IntPtr NativeMethodInfoPtr_Fallback_Internal_Boolean_Il2CppStructArray_1_Byte_0;

			// Token: 0x04002610 RID: 9744
			private static readonly IntPtr NativeMethodInfoPtr_get_Count_Internal_get_Int32_0;
		}

		// Token: 0x0200036F RID: 879
		public class EncodingByteBuffer : Object
		{
			// Token: 0x06002A75 RID: 10869 RVA: 0x000F43BC File Offset: 0x000F25BC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1308470, RefRangeEnd = 1308471, XrefRangeStart = 1308436, XrefRangeEnd = 1308470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EncodingByteBuffer(Encoding inEncoding, EncoderNLS inEncoder, byte* inByteStart, int inByteCount, char* inCharStart, int inCharCount)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(inEncoding);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inEncoder);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inByteStart);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inByteCount;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inCharStart);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inCharCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingByteBuffer.NativeMethodInfoPtr__ctor_Internal_Void_Encoding_EncoderNLS_ptr_Byte_Int32_ptr_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002A76 RID: 10870 RVA: 0x000F448C File Offset: 0x000F268C
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1308471, RefRangeEnd = 1308474, XrefRangeStart = 1308471, XrefRangeEnd = 1308471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool AddByte(byte b, int moreBytesExpected)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref b;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref moreBytesExpected;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingByteBuffer.NativeMethodInfoPtr_AddByte_Internal_Boolean_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002A77 RID: 10871 RVA: 0x000F4504 File Offset: 0x000F2704
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1308475, RefRangeEnd = 1308483, XrefRangeStart = 1308474, XrefRangeEnd = 1308475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool AddByte(byte b1)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref b1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingByteBuffer.NativeMethodInfoPtr_AddByte_Internal_Boolean_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002A78 RID: 10872 RVA: 0x000F4568 File Offset: 0x000F2768
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1308484, RefRangeEnd = 1308485, XrefRangeStart = 1308483, XrefRangeEnd = 1308484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool AddByte(byte b1, byte b2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref b1;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b2;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingByteBuffer.NativeMethodInfoPtr_AddByte_Internal_Boolean_Byte_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002A79 RID: 10873 RVA: 0x000F45E0 File Offset: 0x000F27E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308485, XrefRangeEnd = 1308486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool AddByte(byte b1, byte b2, int moreBytesExpected)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref b1;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b2;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref moreBytesExpected;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingByteBuffer.NativeMethodInfoPtr_AddByte_Internal_Boolean_Byte_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002A7A RID: 10874 RVA: 0x000F4668 File Offset: 0x000F2868
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1308486, XrefRangeEnd = 1308488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MovePrevious(bool bThrow)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref bThrow;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingByteBuffer.NativeMethodInfoPtr_MovePrevious_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x170008AE RID: 2222
			// (get) Token: 0x06002A7B RID: 10875 RVA: 0x000F46BC File Offset: 0x000F28BC
			public unsafe bool MoreData
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1308488, RefRangeEnd = 1308489, XrefRangeStart = 1308488, XrefRangeEnd = 1308488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingByteBuffer.NativeMethodInfoPtr_get_MoreData_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002A7C RID: 10876 RVA: 0x000F470C File Offset: 0x000F290C
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1308490, RefRangeEnd = 1308493, XrefRangeStart = 1308489, XrefRangeEnd = 1308490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe char GetNextChar()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingByteBuffer.NativeMethodInfoPtr_GetNextChar_Internal_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170008AF RID: 2223
			// (get) Token: 0x06002A7D RID: 10877 RVA: 0x000F475C File Offset: 0x000F295C
			public unsafe int CharsUsed
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1308493, RefRangeEnd = 1308494, XrefRangeStart = 1308493, XrefRangeEnd = 1308493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingByteBuffer.NativeMethodInfoPtr_get_CharsUsed_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170008B0 RID: 2224
			// (get) Token: 0x06002A7E RID: 10878 RVA: 0x000F47AC File Offset: 0x000F29AC
			public unsafe int Count
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Encoding.EncodingByteBuffer.NativeMethodInfoPtr_get_Count_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002A7F RID: 10879 RVA: 0x000F47FC File Offset: 0x000F29FC
			// Note: this type is marked as 'beforefieldinit'.
			static EncodingByteBuffer()
			{
				Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Encoding>.NativeClassPtr, "EncodingByteBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr);
				Encoding.EncodingByteBuffer.NativeFieldInfoPtr_bytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, "bytes");
				Encoding.EncodingByteBuffer.NativeFieldInfoPtr_byteStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, "byteStart");
				Encoding.EncodingByteBuffer.NativeFieldInfoPtr_byteEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, "byteEnd");
				Encoding.EncodingByteBuffer.NativeFieldInfoPtr_chars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, "chars");
				Encoding.EncodingByteBuffer.NativeFieldInfoPtr_charStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, "charStart");
				Encoding.EncodingByteBuffer.NativeFieldInfoPtr_charEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, "charEnd");
				Encoding.EncodingByteBuffer.NativeFieldInfoPtr_byteCountResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, "byteCountResult");
				Encoding.EncodingByteBuffer.NativeFieldInfoPtr_enc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, "enc");
				Encoding.EncodingByteBuffer.NativeFieldInfoPtr_encoder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, "encoder");
				Encoding.EncodingByteBuffer.NativeFieldInfoPtr_fallbackBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, "fallbackBuffer");
				Encoding.EncodingByteBuffer.NativeMethodInfoPtr__ctor_Internal_Void_Encoding_EncoderNLS_ptr_Byte_Int32_ptr_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, 100669453);
				Encoding.EncodingByteBuffer.NativeMethodInfoPtr_AddByte_Internal_Boolean_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, 100669454);
				Encoding.EncodingByteBuffer.NativeMethodInfoPtr_AddByte_Internal_Boolean_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, 100669455);
				Encoding.EncodingByteBuffer.NativeMethodInfoPtr_AddByte_Internal_Boolean_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, 100669456);
				Encoding.EncodingByteBuffer.NativeMethodInfoPtr_AddByte_Internal_Boolean_Byte_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, 100669457);
				Encoding.EncodingByteBuffer.NativeMethodInfoPtr_MovePrevious_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, 100669458);
				Encoding.EncodingByteBuffer.NativeMethodInfoPtr_get_MoreData_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, 100669459);
				Encoding.EncodingByteBuffer.NativeMethodInfoPtr_GetNextChar_Internal_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, 100669460);
				Encoding.EncodingByteBuffer.NativeMethodInfoPtr_get_CharsUsed_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, 100669461);
				Encoding.EncodingByteBuffer.NativeMethodInfoPtr_get_Count_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Encoding.EncodingByteBuffer>.NativeClassPtr, 100669462);
			}

			// Token: 0x06002A80 RID: 10880 RVA: 0x0000215C File Offset: 0x0000035C
			public EncodingByteBuffer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170008A4 RID: 2212
			// (get) Token: 0x06002A81 RID: 10881 RVA: 0x000F49B8 File Offset: 0x000F2BB8
			// (set) Token: 0x06002A82 RID: 10882 RVA: 0x000F49EC File Offset: 0x000F2BEC
			public unsafe byte* bytes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_bytes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_bytes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008A5 RID: 2213
			// (get) Token: 0x06002A83 RID: 10883 RVA: 0x000F4A14 File Offset: 0x000F2C14
			// (set) Token: 0x06002A84 RID: 10884 RVA: 0x000F4A48 File Offset: 0x000F2C48
			public unsafe byte* byteStart
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_byteStart);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_byteStart), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008A6 RID: 2214
			// (get) Token: 0x06002A85 RID: 10885 RVA: 0x000F4A70 File Offset: 0x000F2C70
			// (set) Token: 0x06002A86 RID: 10886 RVA: 0x000F4AA4 File Offset: 0x000F2CA4
			public unsafe byte* byteEnd
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_byteEnd);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_byteEnd), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008A7 RID: 2215
			// (get) Token: 0x06002A87 RID: 10887 RVA: 0x000F4ACC File Offset: 0x000F2CCC
			// (set) Token: 0x06002A88 RID: 10888 RVA: 0x000F4B00 File Offset: 0x000F2D00
			public unsafe char* chars
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_chars);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<char*>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_chars), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008A8 RID: 2216
			// (get) Token: 0x06002A89 RID: 10889 RVA: 0x000F4B28 File Offset: 0x000F2D28
			// (set) Token: 0x06002A8A RID: 10890 RVA: 0x000F4B5C File Offset: 0x000F2D5C
			public unsafe char* charStart
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_charStart);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<char*>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_charStart), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008A9 RID: 2217
			// (get) Token: 0x06002A8B RID: 10891 RVA: 0x000F4B84 File Offset: 0x000F2D84
			// (set) Token: 0x06002A8C RID: 10892 RVA: 0x000F4BB8 File Offset: 0x000F2DB8
			public unsafe char* charEnd
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_charEnd);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<char*>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_charEnd), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008AA RID: 2218
			// (get) Token: 0x06002A8D RID: 10893 RVA: 0x000F4BE0 File Offset: 0x000F2DE0
			// (set) Token: 0x06002A8E RID: 10894 RVA: 0x000F4C08 File Offset: 0x000F2E08
			public unsafe int byteCountResult
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_byteCountResult);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_byteCountResult)) = value;
				}
			}

			// Token: 0x170008AB RID: 2219
			// (get) Token: 0x06002A8F RID: 10895 RVA: 0x000F4C2C File Offset: 0x000F2E2C
			// (set) Token: 0x06002A90 RID: 10896 RVA: 0x000F4C60 File Offset: 0x000F2E60
			public unsafe Encoding enc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_enc);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_enc), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008AC RID: 2220
			// (get) Token: 0x06002A91 RID: 10897 RVA: 0x000F4C88 File Offset: 0x000F2E88
			// (set) Token: 0x06002A92 RID: 10898 RVA: 0x000F4CBC File Offset: 0x000F2EBC
			public unsafe EncoderNLS encoder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_encoder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EncoderNLS>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_encoder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008AD RID: 2221
			// (get) Token: 0x06002A93 RID: 10899 RVA: 0x000F4CE4 File Offset: 0x000F2EE4
			// (set) Token: 0x06002A94 RID: 10900 RVA: 0x000F4D18 File Offset: 0x000F2F18
			public unsafe EncoderFallbackBuffer fallbackBuffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_fallbackBuffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EncoderFallbackBuffer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Encoding.EncodingByteBuffer.NativeFieldInfoPtr_fallbackBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002611 RID: 9745
			private static readonly IntPtr NativeFieldInfoPtr_bytes;

			// Token: 0x04002612 RID: 9746
			private static readonly IntPtr NativeFieldInfoPtr_byteStart;

			// Token: 0x04002613 RID: 9747
			private static readonly IntPtr NativeFieldInfoPtr_byteEnd;

			// Token: 0x04002614 RID: 9748
			private static readonly IntPtr NativeFieldInfoPtr_chars;

			// Token: 0x04002615 RID: 9749
			private static readonly IntPtr NativeFieldInfoPtr_charStart;

			// Token: 0x04002616 RID: 9750
			private static readonly IntPtr NativeFieldInfoPtr_charEnd;

			// Token: 0x04002617 RID: 9751
			private static readonly IntPtr NativeFieldInfoPtr_byteCountResult;

			// Token: 0x04002618 RID: 9752
			private static readonly IntPtr NativeFieldInfoPtr_enc;

			// Token: 0x04002619 RID: 9753
			private static readonly IntPtr NativeFieldInfoPtr_encoder;

			// Token: 0x0400261A RID: 9754
			private static readonly IntPtr NativeFieldInfoPtr_fallbackBuffer;

			// Token: 0x0400261B RID: 9755
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Encoding_EncoderNLS_ptr_Byte_Int32_ptr_Char_Int32_0;

			// Token: 0x0400261C RID: 9756
			private static readonly IntPtr NativeMethodInfoPtr_AddByte_Internal_Boolean_Byte_Int32_0;

			// Token: 0x0400261D RID: 9757
			private static readonly IntPtr NativeMethodInfoPtr_AddByte_Internal_Boolean_Byte_0;

			// Token: 0x0400261E RID: 9758
			private static readonly IntPtr NativeMethodInfoPtr_AddByte_Internal_Boolean_Byte_Byte_0;

			// Token: 0x0400261F RID: 9759
			private static readonly IntPtr NativeMethodInfoPtr_AddByte_Internal_Boolean_Byte_Byte_Int32_0;

			// Token: 0x04002620 RID: 9760
			private static readonly IntPtr NativeMethodInfoPtr_MovePrevious_Internal_Void_Boolean_0;

			// Token: 0x04002621 RID: 9761
			private static readonly IntPtr NativeMethodInfoPtr_get_MoreData_Internal_get_Boolean_0;

			// Token: 0x04002622 RID: 9762
			private static readonly IntPtr NativeMethodInfoPtr_GetNextChar_Internal_Char_0;

			// Token: 0x04002623 RID: 9763
			private static readonly IntPtr NativeMethodInfoPtr_get_CharsUsed_Internal_get_Int32_0;

			// Token: 0x04002624 RID: 9764
			private static readonly IntPtr NativeMethodInfoPtr_get_Count_Internal_get_Int32_0;
		}
	}
}
