using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Globalization;
using Il2CppSystem.Text;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x02000137 RID: 311
	public class DerSequenceReader : Object
	{
		// Token: 0x17000542 RID: 1346
		// (set) Token: 0x06001245 RID: 4677 RVA: 0x0005E660 File Offset: 0x0005C860
		public unsafe int ContentLength
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_set_ContentLength_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x0005E6B4 File Offset: 0x0005C8B4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 584248, RefRangeEnd = 584252, XrefRangeStart = 584247, XrefRangeEnd = 584248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DerSequenceReader(Il2CppStructArray<byte> data)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x0005E718 File Offset: 0x0005C918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 584252, XrefRangeEnd = 584253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DerSequenceReader(Il2CppStructArray<byte> data, int offset, int length)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x0005E7A0 File Offset: 0x0005C9A0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 584257, RefRangeEnd = 584260, XrefRangeStart = 584253, XrefRangeEnd = 584257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DerSequenceReader(DerSequenceReader.DerTag tagToEat, Il2CppStructArray<byte> data, int offset, int length)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tagToEat;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr__ctor_Private_Void_DerTag_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06001249 RID: 4681 RVA: 0x0005E83C File Offset: 0x0005CA3C
		public unsafe bool HasData
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 584260, RefRangeEnd = 584278, XrefRangeStart = 584260, XrefRangeEnd = 584260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_get_HasData_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x0005E88C File Offset: 0x0005CA8C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 584278, RefRangeEnd = 584290, XrefRangeStart = 584278, XrefRangeEnd = 584278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe byte PeekTag()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_PeekTag_Internal_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600124B RID: 4683 RVA: 0x0005E8DC File Offset: 0x0005CADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 584290, XrefRangeEnd = 584293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SkipValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_SkipValue_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600124C RID: 4684 RVA: 0x0005E920 File Offset: 0x0005CB20
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 584299, RefRangeEnd = 584305, XrefRangeStart = 584293, XrefRangeEnd = 584299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> ReadNextEncodedValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadNextEncodedValue_Internal_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x0600124D RID: 4685 RVA: 0x0005E978 File Offset: 0x0005CB78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584307, RefRangeEnd = 584308, XrefRangeStart = 584305, XrefRangeEnd = 584307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReadBoolean()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadBoolean_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x0005E9C8 File Offset: 0x0005CBC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584318, RefRangeEnd = 584319, XrefRangeStart = 584308, XrefRangeEnd = 584318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadInteger()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadInteger_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600124F RID: 4687 RVA: 0x0005EA18 File Offset: 0x0005CC18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584321, RefRangeEnd = 584322, XrefRangeStart = 584319, XrefRangeEnd = 584321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> ReadIntegerBytes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadIntegerBytes_Internal_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06001250 RID: 4688 RVA: 0x0005EA70 File Offset: 0x0005CC70
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 584328, RefRangeEnd = 584332, XrefRangeStart = 584322, XrefRangeEnd = 584328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> ReadBitString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadBitString_Internal_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06001251 RID: 4689 RVA: 0x0005EAC8 File Offset: 0x0005CCC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584334, RefRangeEnd = 584335, XrefRangeStart = 584332, XrefRangeEnd = 584334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> ReadOctetString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadOctetString_Internal_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x0005EB20 File Offset: 0x0005CD20
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 584360, RefRangeEnd = 584366, XrefRangeStart = 584335, XrefRangeEnd = 584360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadOidAsString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadOidAsString_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001253 RID: 4691 RVA: 0x0005EB6C File Offset: 0x0005CD6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 584371, RefRangeEnd = 584373, XrefRangeStart = 584366, XrefRangeEnd = 584371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadUtf8String()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadUtf8String_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001254 RID: 4692 RVA: 0x0005EBB8 File Offset: 0x0005CDB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 584379, RefRangeEnd = 584381, XrefRangeStart = 584373, XrefRangeEnd = 584379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DerSequenceReader ReadCollectionWithTag(DerSequenceReader.DerTag expected)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref expected;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadCollectionWithTag_Private_DerSequenceReader_DerTag_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DerSequenceReader>(intPtr3) : null;
			}
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x0005EC20 File Offset: 0x0005CE20
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 584382, RefRangeEnd = 584394, XrefRangeStart = 584381, XrefRangeEnd = 584382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DerSequenceReader ReadSequence()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadSequence_Internal_DerSequenceReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DerSequenceReader>(intPtr3) : null;
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x0005EC78 File Offset: 0x0005CE78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584395, RefRangeEnd = 584396, XrefRangeStart = 584394, XrefRangeEnd = 584395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DerSequenceReader ReadSet()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadSet_Internal_DerSequenceReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DerSequenceReader>(intPtr3) : null;
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x0005ECD0 File Offset: 0x0005CED0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584401, RefRangeEnd = 584402, XrefRangeStart = 584396, XrefRangeEnd = 584401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadPrintableString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadPrintableString_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x0005ED1C File Offset: 0x0005CF1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584407, RefRangeEnd = 584408, XrefRangeStart = 584402, XrefRangeEnd = 584407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadIA5String()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadIA5String_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x0005ED68 File Offset: 0x0005CF68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584450, RefRangeEnd = 584451, XrefRangeStart = 584408, XrefRangeEnd = 584450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadT61String()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadT61String_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x0005EDB4 File Offset: 0x0005CFB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 584465, RefRangeEnd = 584467, XrefRangeStart = 584451, XrefRangeEnd = 584465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime ReadX509Date()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadX509Date_Internal_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x0005EE04 File Offset: 0x0005D004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 584467, XrefRangeEnd = 584470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime ReadUtcTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadUtcTime_Internal_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x0005EE54 File Offset: 0x0005D054
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 584470, XrefRangeEnd = 584473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime ReadGeneralizedTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadGeneralizedTime_Internal_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x0005EEA4 File Offset: 0x0005D0A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584478, RefRangeEnd = 584479, XrefRangeStart = 584473, XrefRangeEnd = 584478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadBMPString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadBMPString_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x0005EEF0 File Offset: 0x0005D0F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 584479, XrefRangeEnd = 584481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string TrimTrailingNulls(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_TrimTrailingNulls_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x0005EF44 File Offset: 0x0005D144
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 584508, RefRangeEnd = 584512, XrefRangeStart = 584481, XrefRangeEnd = 584508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime ReadTime(DerSequenceReader.DerTag timeTag, string formatString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeTag;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(formatString);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadTime_Private_DateTime_DerTag_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x0005EFC0 File Offset: 0x0005D1C0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 584517, RefRangeEnd = 584520, XrefRangeStart = 584512, XrefRangeEnd = 584517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> ReadContentAsBytes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ReadContentAsBytes_Private_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x0005F018 File Offset: 0x0005D218
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 584521, RefRangeEnd = 584534, XrefRangeStart = 584520, XrefRangeEnd = 584521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EatTag(DerSequenceReader.DerTag expected)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref expected;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_EatTag_Private_Void_DerTag_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001262 RID: 4706 RVA: 0x0005F06C File Offset: 0x0005D26C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 584534, RefRangeEnd = 584537, XrefRangeStart = 584534, XrefRangeEnd = 584534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckTag(DerSequenceReader.DerTag expected, Il2CppStructArray<byte> data, int position)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref expected;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_CheckTag_Private_Static_Void_DerTag_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001263 RID: 4707 RVA: 0x0005F0DC File Offset: 0x0005D2DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 584537, XrefRangeEnd = 584538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int EatLength()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_EatLength_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001264 RID: 4708 RVA: 0x0005F12C File Offset: 0x0005D32C
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 584538, RefRangeEnd = 584553, XrefRangeStart = 584538, XrefRangeEnd = 584538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ScanContentLength(Il2CppStructArray<byte> data, int offset, int end, out int bytesConsumed)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &bytesConsumed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.NativeMethodInfoPtr_ScanContentLength_Private_Static_Int32_Il2CppStructArray_1_Byte_Int32_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001265 RID: 4709 RVA: 0x0005F1C0 File Offset: 0x0005D3C0
		// Note: this type is marked as 'beforefieldinit'.
		static DerSequenceReader()
		{
			Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Security.Cryptography", "DerSequenceReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr);
			DerSequenceReader.NativeFieldInfoPtr_s_validityDateTimeFormatInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, "s_validityDateTimeFormatInfo");
			DerSequenceReader.NativeFieldInfoPtr_s_utf8EncodingWithExceptionFallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, "s_utf8EncodingWithExceptionFallback");
			DerSequenceReader.NativeFieldInfoPtr_s_latin1Encoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, "s_latin1Encoding");
			DerSequenceReader.NativeFieldInfoPtr__data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, "_data");
			DerSequenceReader.NativeFieldInfoPtr__end = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, "_end");
			DerSequenceReader.NativeFieldInfoPtr__position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, "_position");
			DerSequenceReader.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, "<ContentLength>k__BackingField");
			DerSequenceReader.NativeMethodInfoPtr_set_ContentLength_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665628);
			DerSequenceReader.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665629);
			DerSequenceReader.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665630);
			DerSequenceReader.NativeMethodInfoPtr__ctor_Private_Void_DerTag_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665631);
			DerSequenceReader.NativeMethodInfoPtr_get_HasData_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665632);
			DerSequenceReader.NativeMethodInfoPtr_PeekTag_Internal_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665633);
			DerSequenceReader.NativeMethodInfoPtr_SkipValue_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665634);
			DerSequenceReader.NativeMethodInfoPtr_ReadNextEncodedValue_Internal_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665635);
			DerSequenceReader.NativeMethodInfoPtr_ReadBoolean_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665636);
			DerSequenceReader.NativeMethodInfoPtr_ReadInteger_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665637);
			DerSequenceReader.NativeMethodInfoPtr_ReadIntegerBytes_Internal_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665638);
			DerSequenceReader.NativeMethodInfoPtr_ReadBitString_Internal_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665639);
			DerSequenceReader.NativeMethodInfoPtr_ReadOctetString_Internal_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665640);
			DerSequenceReader.NativeMethodInfoPtr_ReadOidAsString_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665641);
			DerSequenceReader.NativeMethodInfoPtr_ReadUtf8String_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665642);
			DerSequenceReader.NativeMethodInfoPtr_ReadCollectionWithTag_Private_DerSequenceReader_DerTag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665643);
			DerSequenceReader.NativeMethodInfoPtr_ReadSequence_Internal_DerSequenceReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665644);
			DerSequenceReader.NativeMethodInfoPtr_ReadSet_Internal_DerSequenceReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665645);
			DerSequenceReader.NativeMethodInfoPtr_ReadPrintableString_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665646);
			DerSequenceReader.NativeMethodInfoPtr_ReadIA5String_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665647);
			DerSequenceReader.NativeMethodInfoPtr_ReadT61String_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665648);
			DerSequenceReader.NativeMethodInfoPtr_ReadX509Date_Internal_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665649);
			DerSequenceReader.NativeMethodInfoPtr_ReadUtcTime_Internal_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665650);
			DerSequenceReader.NativeMethodInfoPtr_ReadGeneralizedTime_Internal_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665651);
			DerSequenceReader.NativeMethodInfoPtr_ReadBMPString_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665652);
			DerSequenceReader.NativeMethodInfoPtr_TrimTrailingNulls_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665653);
			DerSequenceReader.NativeMethodInfoPtr_ReadTime_Private_DateTime_DerTag_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665654);
			DerSequenceReader.NativeMethodInfoPtr_ReadContentAsBytes_Private_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665655);
			DerSequenceReader.NativeMethodInfoPtr_EatTag_Private_Void_DerTag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665656);
			DerSequenceReader.NativeMethodInfoPtr_CheckTag_Private_Static_Void_DerTag_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665657);
			DerSequenceReader.NativeMethodInfoPtr_EatLength_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665658);
			DerSequenceReader.NativeMethodInfoPtr_ScanContentLength_Private_Static_Int32_Il2CppStructArray_1_Byte_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, 100665659);
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x0000257C File Offset: 0x0000077C
		public DerSequenceReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06001267 RID: 4711 RVA: 0x0005F4FC File Offset: 0x0005D6FC
		// (set) Token: 0x06001268 RID: 4712 RVA: 0x0005F527 File Offset: 0x0005D727
		public unsafe static DateTimeFormatInfo s_validityDateTimeFormatInfo
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DerSequenceReader.NativeFieldInfoPtr_s_validityDateTimeFormatInfo, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DateTimeFormatInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DerSequenceReader.NativeFieldInfoPtr_s_validityDateTimeFormatInfo, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06001269 RID: 4713 RVA: 0x0005F53C File Offset: 0x0005D73C
		// (set) Token: 0x0600126A RID: 4714 RVA: 0x0005F567 File Offset: 0x0005D767
		public unsafe static Encoding s_utf8EncodingWithExceptionFallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DerSequenceReader.NativeFieldInfoPtr_s_utf8EncodingWithExceptionFallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DerSequenceReader.NativeFieldInfoPtr_s_utf8EncodingWithExceptionFallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x0600126B RID: 4715 RVA: 0x0005F57C File Offset: 0x0005D77C
		// (set) Token: 0x0600126C RID: 4716 RVA: 0x0005F5A7 File Offset: 0x0005D7A7
		public unsafe static Encoding s_latin1Encoding
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DerSequenceReader.NativeFieldInfoPtr_s_latin1Encoding, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DerSequenceReader.NativeFieldInfoPtr_s_latin1Encoding, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x0600126D RID: 4717 RVA: 0x0005F5BC File Offset: 0x0005D7BC
		// (set) Token: 0x0600126E RID: 4718 RVA: 0x0005F5F0 File Offset: 0x0005D7F0
		public unsafe Il2CppStructArray<byte> _data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DerSequenceReader.NativeFieldInfoPtr__data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DerSequenceReader.NativeFieldInfoPtr__data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x0600126F RID: 4719 RVA: 0x0005F618 File Offset: 0x0005D818
		// (set) Token: 0x06001270 RID: 4720 RVA: 0x0005F640 File Offset: 0x0005D840
		public unsafe int _end
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DerSequenceReader.NativeFieldInfoPtr__end);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DerSequenceReader.NativeFieldInfoPtr__end)) = value;
			}
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06001271 RID: 4721 RVA: 0x0005F664 File Offset: 0x0005D864
		// (set) Token: 0x06001272 RID: 4722 RVA: 0x0005F68C File Offset: 0x0005D88C
		public unsafe int _position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DerSequenceReader.NativeFieldInfoPtr__position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DerSequenceReader.NativeFieldInfoPtr__position)) = value;
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06001273 RID: 4723 RVA: 0x0005F6B0 File Offset: 0x0005D8B0
		// (set) Token: 0x06001274 RID: 4724 RVA: 0x0005F6D8 File Offset: 0x0005D8D8
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DerSequenceReader.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DerSequenceReader.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x04000E74 RID: 3700
		private static readonly IntPtr NativeFieldInfoPtr_s_validityDateTimeFormatInfo;

		// Token: 0x04000E75 RID: 3701
		private static readonly IntPtr NativeFieldInfoPtr_s_utf8EncodingWithExceptionFallback;

		// Token: 0x04000E76 RID: 3702
		private static readonly IntPtr NativeFieldInfoPtr_s_latin1Encoding;

		// Token: 0x04000E77 RID: 3703
		private static readonly IntPtr NativeFieldInfoPtr__data;

		// Token: 0x04000E78 RID: 3704
		private static readonly IntPtr NativeFieldInfoPtr__end;

		// Token: 0x04000E79 RID: 3705
		private static readonly IntPtr NativeFieldInfoPtr__position;

		// Token: 0x04000E7A RID: 3706
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000E7B RID: 3707
		private static readonly IntPtr NativeMethodInfoPtr_set_ContentLength_Private_set_Void_Int32_0;

		// Token: 0x04000E7C RID: 3708
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000E7D RID: 3709
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04000E7E RID: 3710
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_DerTag_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04000E7F RID: 3711
		private static readonly IntPtr NativeMethodInfoPtr_get_HasData_Internal_get_Boolean_0;

		// Token: 0x04000E80 RID: 3712
		private static readonly IntPtr NativeMethodInfoPtr_PeekTag_Internal_Byte_0;

		// Token: 0x04000E81 RID: 3713
		private static readonly IntPtr NativeMethodInfoPtr_SkipValue_Internal_Void_0;

		// Token: 0x04000E82 RID: 3714
		private static readonly IntPtr NativeMethodInfoPtr_ReadNextEncodedValue_Internal_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000E83 RID: 3715
		private static readonly IntPtr NativeMethodInfoPtr_ReadBoolean_Internal_Boolean_0;

		// Token: 0x04000E84 RID: 3716
		private static readonly IntPtr NativeMethodInfoPtr_ReadInteger_Internal_Int32_0;

		// Token: 0x04000E85 RID: 3717
		private static readonly IntPtr NativeMethodInfoPtr_ReadIntegerBytes_Internal_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000E86 RID: 3718
		private static readonly IntPtr NativeMethodInfoPtr_ReadBitString_Internal_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000E87 RID: 3719
		private static readonly IntPtr NativeMethodInfoPtr_ReadOctetString_Internal_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000E88 RID: 3720
		private static readonly IntPtr NativeMethodInfoPtr_ReadOidAsString_Internal_String_0;

		// Token: 0x04000E89 RID: 3721
		private static readonly IntPtr NativeMethodInfoPtr_ReadUtf8String_Internal_String_0;

		// Token: 0x04000E8A RID: 3722
		private static readonly IntPtr NativeMethodInfoPtr_ReadCollectionWithTag_Private_DerSequenceReader_DerTag_0;

		// Token: 0x04000E8B RID: 3723
		private static readonly IntPtr NativeMethodInfoPtr_ReadSequence_Internal_DerSequenceReader_0;

		// Token: 0x04000E8C RID: 3724
		private static readonly IntPtr NativeMethodInfoPtr_ReadSet_Internal_DerSequenceReader_0;

		// Token: 0x04000E8D RID: 3725
		private static readonly IntPtr NativeMethodInfoPtr_ReadPrintableString_Internal_String_0;

		// Token: 0x04000E8E RID: 3726
		private static readonly IntPtr NativeMethodInfoPtr_ReadIA5String_Internal_String_0;

		// Token: 0x04000E8F RID: 3727
		private static readonly IntPtr NativeMethodInfoPtr_ReadT61String_Internal_String_0;

		// Token: 0x04000E90 RID: 3728
		private static readonly IntPtr NativeMethodInfoPtr_ReadX509Date_Internal_DateTime_0;

		// Token: 0x04000E91 RID: 3729
		private static readonly IntPtr NativeMethodInfoPtr_ReadUtcTime_Internal_DateTime_0;

		// Token: 0x04000E92 RID: 3730
		private static readonly IntPtr NativeMethodInfoPtr_ReadGeneralizedTime_Internal_DateTime_0;

		// Token: 0x04000E93 RID: 3731
		private static readonly IntPtr NativeMethodInfoPtr_ReadBMPString_Internal_String_0;

		// Token: 0x04000E94 RID: 3732
		private static readonly IntPtr NativeMethodInfoPtr_TrimTrailingNulls_Private_Static_String_String_0;

		// Token: 0x04000E95 RID: 3733
		private static readonly IntPtr NativeMethodInfoPtr_ReadTime_Private_DateTime_DerTag_String_0;

		// Token: 0x04000E96 RID: 3734
		private static readonly IntPtr NativeMethodInfoPtr_ReadContentAsBytes_Private_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000E97 RID: 3735
		private static readonly IntPtr NativeMethodInfoPtr_EatTag_Private_Void_DerTag_0;

		// Token: 0x04000E98 RID: 3736
		private static readonly IntPtr NativeMethodInfoPtr_CheckTag_Private_Static_Void_DerTag_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04000E99 RID: 3737
		private static readonly IntPtr NativeMethodInfoPtr_EatLength_Private_Int32_0;

		// Token: 0x04000E9A RID: 3738
		private static readonly IntPtr NativeMethodInfoPtr_ScanContentLength_Private_Static_Int32_Il2CppStructArray_1_Byte_Int32_Int32_byref_Int32_0;

		// Token: 0x02000138 RID: 312
		public enum DerTag : byte
		{
			// Token: 0x04000E9C RID: 3740
			Boolean = 1,
			// Token: 0x04000E9D RID: 3741
			Integer,
			// Token: 0x04000E9E RID: 3742
			BitString,
			// Token: 0x04000E9F RID: 3743
			OctetString,
			// Token: 0x04000EA0 RID: 3744
			Null,
			// Token: 0x04000EA1 RID: 3745
			ObjectIdentifier,
			// Token: 0x04000EA2 RID: 3746
			UTF8String = 12,
			// Token: 0x04000EA3 RID: 3747
			Sequence = 16,
			// Token: 0x04000EA4 RID: 3748
			Set,
			// Token: 0x04000EA5 RID: 3749
			PrintableString = 19,
			// Token: 0x04000EA6 RID: 3750
			T61String,
			// Token: 0x04000EA7 RID: 3751
			IA5String = 22,
			// Token: 0x04000EA8 RID: 3752
			UTCTime,
			// Token: 0x04000EA9 RID: 3753
			GeneralizedTime,
			// Token: 0x04000EAA RID: 3754
			BMPString = 30
		}

		// Token: 0x02000139 RID: 313
		[ObfuscatedName("System.Security.Cryptography.DerSequenceReader/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique : Object
		{
			// Token: 0x06001275 RID: 4725 RVA: 0x0005F6FC File Offset: 0x0005D8FC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001276 RID: 4726 RVA: 0x0005F748 File Offset: 0x0005D948
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 584233, XrefRangeEnd = 584237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Encoding _ReadT61String_b__45_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeMethodInfoPtr__ReadT61String_b__45_0_Internal_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}

			// Token: 0x06001277 RID: 4727 RVA: 0x0005F7A0 File Offset: 0x0005D9A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 584237, XrefRangeEnd = 584240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Encoding _ReadT61String_b__45_1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeMethodInfoPtr__ReadT61String_b__45_1_Internal_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}

			// Token: 0x06001278 RID: 4728 RVA: 0x0005F7F8 File Offset: 0x0005D9F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 584240, XrefRangeEnd = 584247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DateTimeFormatInfo _ReadTime_b__51_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeMethodInfoPtr__ReadTime_b__51_0_Internal_DateTimeFormatInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DateTimeFormatInfo>(intPtr3) : null;
			}

			// Token: 0x06001279 RID: 4729 RVA: 0x0005F850 File Offset: 0x0005DA50
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique()
			{
				Il2CppClassPointerStore<DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DerSequenceReader>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique>.NativeClassPtr);
				DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique>.NativeClassPtr, "<>9");
				DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeFieldInfoPtr___9__45_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique>.NativeClassPtr, "<>9__45_0");
				DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeFieldInfoPtr___9__45_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique>.NativeClassPtr, "<>9__45_1");
				DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeFieldInfoPtr___9__51_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique>.NativeClassPtr, "<>9__51_0");
				DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique>.NativeClassPtr, 100665661);
				DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeMethodInfoPtr__ReadT61String_b__45_0_Internal_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique>.NativeClassPtr, 100665662);
				DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeMethodInfoPtr__ReadT61String_b__45_1_Internal_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique>.NativeClassPtr, 100665663);
				DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeMethodInfoPtr__ReadTime_b__51_0_Internal_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique>.NativeClassPtr, 100665664);
			}

			// Token: 0x0600127A RID: 4730 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000544 RID: 1348
			// (get) Token: 0x0600127B RID: 4731 RVA: 0x0005F91C File Offset: 0x0005DB1C
			// (set) Token: 0x0600127C RID: 4732 RVA: 0x0005F947 File Offset: 0x0005DB47
			public unsafe static DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000545 RID: 1349
			// (get) Token: 0x0600127D RID: 4733 RVA: 0x0005F95C File Offset: 0x0005DB5C
			// (set) Token: 0x0600127E RID: 4734 RVA: 0x0005F987 File Offset: 0x0005DB87
			public unsafe static Func<Encoding> __9__45_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeFieldInfoPtr___9__45_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Encoding>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeFieldInfoPtr___9__45_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000546 RID: 1350
			// (get) Token: 0x0600127F RID: 4735 RVA: 0x0005F99C File Offset: 0x0005DB9C
			// (set) Token: 0x06001280 RID: 4736 RVA: 0x0005F9C7 File Offset: 0x0005DBC7
			public unsafe static Func<Encoding> __9__45_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeFieldInfoPtr___9__45_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Encoding>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeFieldInfoPtr___9__45_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000547 RID: 1351
			// (get) Token: 0x06001281 RID: 4737 RVA: 0x0005F9DC File Offset: 0x0005DBDC
			// (set) Token: 0x06001282 RID: 4738 RVA: 0x0005FA07 File Offset: 0x0005DC07
			public unsafe static Func<DateTimeFormatInfo> __9__51_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeFieldInfoPtr___9__51_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DateTimeFormatInfo>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DerSequenceReader.ObjectCompilerGeneratedNPrivateSealedObFu1EnDaFu1EnFu1Unique.NativeFieldInfoPtr___9__51_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000EAB RID: 3755
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000EAC RID: 3756
			private static readonly IntPtr NativeFieldInfoPtr___9__45_0;

			// Token: 0x04000EAD RID: 3757
			private static readonly IntPtr NativeFieldInfoPtr___9__45_1;

			// Token: 0x04000EAE RID: 3758
			private static readonly IntPtr NativeFieldInfoPtr___9__51_0;

			// Token: 0x04000EAF RID: 3759
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000EB0 RID: 3760
			private static readonly IntPtr NativeMethodInfoPtr__ReadT61String_b__45_0_Internal_Encoding_0;

			// Token: 0x04000EB1 RID: 3761
			private static readonly IntPtr NativeMethodInfoPtr__ReadT61String_b__45_1_Internal_Encoding_0;

			// Token: 0x04000EB2 RID: 3762
			private static readonly IntPtr NativeMethodInfoPtr__ReadTime_b__51_0_Internal_DateTimeFormatInfo_0;
		}
	}
}
