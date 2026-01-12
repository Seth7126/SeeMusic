using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using Il2CppSystem.Text;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200050B RID: 1291
	public sealed class __BinaryParser : Object
	{
		// Token: 0x06003FD0 RID: 16336 RVA: 0x0015C9FC File Offset: 0x0015ABFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332479, XrefRangeEnd = 1332499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe __BinaryParser(Stream stream, ObjectReader objectReader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectReader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr__ctor_Internal_Void_Stream_ObjectReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x06003FD1 RID: 16337 RVA: 0x0015CA78 File Offset: 0x0015AC78
		public unsafe BinaryAssemblyInfo SystemAssemblyInfo
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1332508, RefRangeEnd = 1332513, XrefRangeStart = 1332499, XrefRangeEnd = 1332508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_get_SystemAssemblyInfo_Internal_get_BinaryAssemblyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryAssemblyInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x06003FD2 RID: 16338 RVA: 0x0015CAD0 File Offset: 0x0015ACD0
		public unsafe SizedArray ObjectMapIdTable
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1332525, RefRangeEnd = 1332530, XrefRangeStart = 1332513, XrefRangeEnd = 1332525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_get_ObjectMapIdTable_Internal_get_SizedArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SizedArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x06003FD3 RID: 16339 RVA: 0x0015CB28 File Offset: 0x0015AD28
		public unsafe SizedArray AssemIdToAssemblyTable
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1332542, RefRangeEnd = 1332550, XrefRangeStart = 1332530, XrefRangeEnd = 1332542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_get_AssemIdToAssemblyTable_Internal_get_SizedArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SizedArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x06003FD4 RID: 16340 RVA: 0x0015CB80 File Offset: 0x0015AD80
		public unsafe ParseRecord prs
		{
			[CallerCount(69)]
			[CachedScanResults(RefRangeStart = 1332555, RefRangeEnd = 1332624, XrefRangeStart = 1332550, XrefRangeEnd = 1332555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_get_prs_Internal_get_ParseRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseRecord>(intPtr3) : null;
			}
		}

		// Token: 0x06003FD5 RID: 16341 RVA: 0x0015CBD8 File Offset: 0x0015ADD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1332678, RefRangeEnd = 1332679, XrefRangeStart = 1332624, XrefRangeEnd = 1332678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Run()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_Run_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003FD6 RID: 16342 RVA: 0x0015CC1C File Offset: 0x0015AE1C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadBegin()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadBegin_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003FD7 RID: 16343 RVA: 0x0015CC60 File Offset: 0x0015AE60
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadEnd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadEnd_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003FD8 RID: 16344 RVA: 0x0015CCA4 File Offset: 0x0015AEA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332679, XrefRangeEnd = 1332680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReadBoolean()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadBoolean_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003FD9 RID: 16345 RVA: 0x0015CCF4 File Offset: 0x0015AEF4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1332681, RefRangeEnd = 1332686, XrefRangeStart = 1332680, XrefRangeEnd = 1332681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe byte ReadByte()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadByte_Internal_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003FDA RID: 16346 RVA: 0x0015CD44 File Offset: 0x0015AF44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1332687, RefRangeEnd = 1332688, XrefRangeStart = 1332686, XrefRangeEnd = 1332687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> ReadBytes(int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadBytes_Internal_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06003FDB RID: 16347 RVA: 0x0015CDAC File Offset: 0x0015AFAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332688, XrefRangeEnd = 1332689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadBytes(Il2CppStructArray<byte> byteA, int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(byteA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadBytes_Internal_Void_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003FDC RID: 16348 RVA: 0x0015CE2C File Offset: 0x0015B02C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332689, XrefRangeEnd = 1332690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe char ReadChar()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadChar_Internal_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003FDD RID: 16349 RVA: 0x0015CE7C File Offset: 0x0015B07C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332690, XrefRangeEnd = 1332691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<char> ReadChars(int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadChars_Internal_Il2CppStructArray_1_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
			}
		}

		// Token: 0x06003FDE RID: 16350 RVA: 0x0015CEE4 File Offset: 0x0015B0E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332691, XrefRangeEnd = 1332699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decimal ReadDecimal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadDecimal_Internal_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003FDF RID: 16351 RVA: 0x0015CF34 File Offset: 0x0015B134
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332699, XrefRangeEnd = 1332700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float ReadSingle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadSingle_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003FE0 RID: 16352 RVA: 0x0015CF84 File Offset: 0x0015B184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332700, XrefRangeEnd = 1332701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double ReadDouble()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadDouble_Internal_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003FE1 RID: 16353 RVA: 0x0015CFD4 File Offset: 0x0015B1D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332701, XrefRangeEnd = 1332702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe short ReadInt16()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadInt16_Internal_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003FE2 RID: 16354 RVA: 0x0015D024 File Offset: 0x0015B224
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 1332703, RefRangeEnd = 1332727, XrefRangeStart = 1332702, XrefRangeEnd = 1332703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadInt32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadInt32_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003FE3 RID: 16355 RVA: 0x0015D074 File Offset: 0x0015B274
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332727, XrefRangeEnd = 1332728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long ReadInt64()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadInt64_Internal_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003FE4 RID: 16356 RVA: 0x0015D0C4 File Offset: 0x0015B2C4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1332681, RefRangeEnd = 1332686, XrefRangeStart = 1332681, XrefRangeEnd = 1332686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe sbyte ReadSByte()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadSByte_Internal_SByte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003FE5 RID: 16357 RVA: 0x0015D114 File Offset: 0x0015B314
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1332729, RefRangeEnd = 1332738, XrefRangeStart = 1332728, XrefRangeEnd = 1332729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadString_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06003FE6 RID: 16358 RVA: 0x0015D160 File Offset: 0x0015B360
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpan ReadTimeSpan()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadTimeSpan_Internal_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003FE7 RID: 16359 RVA: 0x0015D1B0 File Offset: 0x0015B3B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332738, XrefRangeEnd = 1332743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime ReadDateTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadDateTime_Internal_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003FE8 RID: 16360 RVA: 0x0015D200 File Offset: 0x0015B400
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332743, XrefRangeEnd = 1332744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ushort ReadUInt16()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadUInt16_Internal_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003FE9 RID: 16361 RVA: 0x0015D250 File Offset: 0x0015B450
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332744, XrefRangeEnd = 1332745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint ReadUInt32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadUInt32_Internal_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003FEA RID: 16362 RVA: 0x0015D2A0 File Offset: 0x0015B4A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332745, XrefRangeEnd = 1332746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ulong ReadUInt64()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadUInt64_Internal_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003FEB RID: 16363 RVA: 0x0015D2F0 File Offset: 0x0015B4F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332746, XrefRangeEnd = 1332754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadSerializationHeaderRecord()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadSerializationHeaderRecord_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003FEC RID: 16364 RVA: 0x0015D334 File Offset: 0x0015B534
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1332801, RefRangeEnd = 1332802, XrefRangeStart = 1332754, XrefRangeEnd = 1332801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadAssembly(BinaryHeaderEnum binaryHeaderEnum)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryHeaderEnum;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadAssembly_Internal_Void_BinaryHeaderEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003FED RID: 16365 RVA: 0x0015D388 File Offset: 0x0015B588
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1332868, RefRangeEnd = 1332869, XrefRangeStart = 1332802, XrefRangeEnd = 1332868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadObject_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003FEE RID: 16366 RVA: 0x0015D3CC File Offset: 0x0015B5CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1333056, RefRangeEnd = 1333057, XrefRangeStart = 1332869, XrefRangeEnd = 1333056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadCrossAppDomainMap()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadCrossAppDomainMap_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003FEF RID: 16367 RVA: 0x0015D410 File Offset: 0x0015B610
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1333067, RefRangeEnd = 1333068, XrefRangeStart = 1333057, XrefRangeEnd = 1333067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadObjectWithMap(BinaryHeaderEnum binaryHeaderEnum)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryHeaderEnum;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadObjectWithMap_Internal_Void_BinaryHeaderEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003FF0 RID: 16368 RVA: 0x0015D464 File Offset: 0x0015B664
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1333149, RefRangeEnd = 1333150, XrefRangeStart = 1333068, XrefRangeEnd = 1333149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadObjectWithMap(BinaryObjectWithMap record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(record);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadObjectWithMap_Private_Void_BinaryObjectWithMap_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003FF1 RID: 16369 RVA: 0x0015D4C0 File Offset: 0x0015B6C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1333159, RefRangeEnd = 1333160, XrefRangeStart = 1333150, XrefRangeEnd = 1333159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadObjectWithMapTyped(BinaryHeaderEnum binaryHeaderEnum)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryHeaderEnum;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadObjectWithMapTyped_Internal_Void_BinaryHeaderEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003FF2 RID: 16370 RVA: 0x0015D514 File Offset: 0x0015B714
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1333241, RefRangeEnd = 1333242, XrefRangeStart = 1333160, XrefRangeEnd = 1333241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadObjectWithMapTyped(BinaryObjectWithMapTyped record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(record);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadObjectWithMapTyped_Private_Void_BinaryObjectWithMapTyped_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003FF3 RID: 16371 RVA: 0x0015D570 File Offset: 0x0015B770
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1333344, RefRangeEnd = 1333345, XrefRangeStart = 1333242, XrefRangeEnd = 1333344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadObjectString(BinaryHeaderEnum binaryHeaderEnum)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryHeaderEnum;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadObjectString_Private_Void_BinaryHeaderEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003FF4 RID: 16372 RVA: 0x0015D5C4 File Offset: 0x0015B7C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1333405, RefRangeEnd = 1333406, XrefRangeStart = 1333345, XrefRangeEnd = 1333405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadMemberPrimitiveTyped()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadMemberPrimitiveTyped_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003FF5 RID: 16373 RVA: 0x0015D608 File Offset: 0x0015B808
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1333448, RefRangeEnd = 1333449, XrefRangeStart = 1333406, XrefRangeEnd = 1333448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadArray(BinaryHeaderEnum binaryHeaderEnum)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryHeaderEnum;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadArray_Private_Void_BinaryHeaderEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003FF6 RID: 16374 RVA: 0x0015D65C File Offset: 0x0015B85C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1333476, RefRangeEnd = 1333477, XrefRangeStart = 1333449, XrefRangeEnd = 1333476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadArrayAsBytes(ParseRecord pr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadArrayAsBytes_Private_Void_ParseRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003FF7 RID: 16375 RVA: 0x0015D6B8 File Offset: 0x0015B8B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1333518, RefRangeEnd = 1333519, XrefRangeStart = 1333477, XrefRangeEnd = 1333518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadMemberPrimitiveUnTyped()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadMemberPrimitiveUnTyped_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003FF8 RID: 16376 RVA: 0x0015D6FC File Offset: 0x0015B8FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1333547, RefRangeEnd = 1333548, XrefRangeStart = 1333519, XrefRangeEnd = 1333547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadMemberReference()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadMemberReference_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003FF9 RID: 16377 RVA: 0x0015D740 File Offset: 0x0015B940
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1333576, RefRangeEnd = 1333577, XrefRangeStart = 1333548, XrefRangeEnd = 1333576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadObjectNull(BinaryHeaderEnum binaryHeaderEnum)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryHeaderEnum;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadObjectNull_Private_Void_BinaryHeaderEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003FFA RID: 16378 RVA: 0x0015D794 File Offset: 0x0015B994
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1333600, RefRangeEnd = 1333601, XrefRangeStart = 1333577, XrefRangeEnd = 1333600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadMessageEnd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadMessageEnd_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003FFB RID: 16379 RVA: 0x0015D7D8 File Offset: 0x0015B9D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1333658, RefRangeEnd = 1333660, XrefRangeStart = 1333601, XrefRangeEnd = 1333658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadValue(InternalPrimitiveTypeE code)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref code;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_ReadValue_Internal_Object_InternalPrimitiveTypeE_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003FFC RID: 16380 RVA: 0x0015D840 File Offset: 0x0015BA40
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1333664, RefRangeEnd = 1333670, XrefRangeStart = 1333660, XrefRangeEnd = 1333664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectProgress GetOp()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_GetOp_Private_ObjectProgress_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectProgress>(intPtr3) : null;
		}

		// Token: 0x06003FFD RID: 16381 RVA: 0x0015D898 File Offset: 0x0015BA98
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1333679, RefRangeEnd = 1333681, XrefRangeStart = 1333670, XrefRangeEnd = 1333679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PutOp(ObjectProgress op)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(op);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__BinaryParser.NativeMethodInfoPtr_PutOp_Private_Void_ObjectProgress_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003FFE RID: 16382 RVA: 0x0015D8F4 File Offset: 0x0015BAF4
		// Note: this type is marked as 'beforefieldinit'.
		static __BinaryParser()
		{
			Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "__BinaryParser");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr);
			__BinaryParser.NativeFieldInfoPtr_objectReader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "objectReader");
			__BinaryParser.NativeFieldInfoPtr_input = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "input");
			__BinaryParser.NativeFieldInfoPtr_topId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "topId");
			__BinaryParser.NativeFieldInfoPtr_headerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "headerId");
			__BinaryParser.NativeFieldInfoPtr_objectMapIdTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "objectMapIdTable");
			__BinaryParser.NativeFieldInfoPtr_assemIdToAssemblyTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "assemIdToAssemblyTable");
			__BinaryParser.NativeFieldInfoPtr_stack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "stack");
			__BinaryParser.NativeFieldInfoPtr_expectedType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "expectedType");
			__BinaryParser.NativeFieldInfoPtr_expectedTypeInformation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "expectedTypeInformation");
			__BinaryParser.NativeFieldInfoPtr_field_Internal_ParseRecord_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "PRS");
			__BinaryParser.NativeFieldInfoPtr_systemAssemblyInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "systemAssemblyInfo");
			__BinaryParser.NativeFieldInfoPtr_dataReader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "dataReader");
			__BinaryParser.NativeFieldInfoPtr_encoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "encoding");
			__BinaryParser.NativeFieldInfoPtr_opPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "opPool");
			__BinaryParser.NativeFieldInfoPtr_binaryObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "binaryObject");
			__BinaryParser.NativeFieldInfoPtr_bowm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "bowm");
			__BinaryParser.NativeFieldInfoPtr_bowmt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "bowmt");
			__BinaryParser.NativeFieldInfoPtr_objectString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "objectString");
			__BinaryParser.NativeFieldInfoPtr_crossAppDomainString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "crossAppDomainString");
			__BinaryParser.NativeFieldInfoPtr_memberPrimitiveTyped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "memberPrimitiveTyped");
			__BinaryParser.NativeFieldInfoPtr_byteBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "byteBuffer");
			__BinaryParser.NativeFieldInfoPtr_memberPrimitiveUnTyped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "memberPrimitiveUnTyped");
			__BinaryParser.NativeFieldInfoPtr_memberReference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "memberReference");
			__BinaryParser.NativeFieldInfoPtr_objectNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "objectNull");
			__BinaryParser.NativeFieldInfoPtr_messageEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, "messageEnd");
			__BinaryParser.NativeMethodInfoPtr__ctor_Internal_Void_Stream_ObjectReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671902);
			__BinaryParser.NativeMethodInfoPtr_get_SystemAssemblyInfo_Internal_get_BinaryAssemblyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671903);
			__BinaryParser.NativeMethodInfoPtr_get_ObjectMapIdTable_Internal_get_SizedArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671904);
			__BinaryParser.NativeMethodInfoPtr_get_AssemIdToAssemblyTable_Internal_get_SizedArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671905);
			__BinaryParser.NativeMethodInfoPtr_get_prs_Internal_get_ParseRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671906);
			__BinaryParser.NativeMethodInfoPtr_Run_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671907);
			__BinaryParser.NativeMethodInfoPtr_ReadBegin_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671908);
			__BinaryParser.NativeMethodInfoPtr_ReadEnd_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671909);
			__BinaryParser.NativeMethodInfoPtr_ReadBoolean_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671910);
			__BinaryParser.NativeMethodInfoPtr_ReadByte_Internal_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671911);
			__BinaryParser.NativeMethodInfoPtr_ReadBytes_Internal_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671912);
			__BinaryParser.NativeMethodInfoPtr_ReadBytes_Internal_Void_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671913);
			__BinaryParser.NativeMethodInfoPtr_ReadChar_Internal_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671914);
			__BinaryParser.NativeMethodInfoPtr_ReadChars_Internal_Il2CppStructArray_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671915);
			__BinaryParser.NativeMethodInfoPtr_ReadDecimal_Internal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671916);
			__BinaryParser.NativeMethodInfoPtr_ReadSingle_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671917);
			__BinaryParser.NativeMethodInfoPtr_ReadDouble_Internal_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671918);
			__BinaryParser.NativeMethodInfoPtr_ReadInt16_Internal_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671919);
			__BinaryParser.NativeMethodInfoPtr_ReadInt32_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671920);
			__BinaryParser.NativeMethodInfoPtr_ReadInt64_Internal_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671921);
			__BinaryParser.NativeMethodInfoPtr_ReadSByte_Internal_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671922);
			__BinaryParser.NativeMethodInfoPtr_ReadString_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671923);
			__BinaryParser.NativeMethodInfoPtr_ReadTimeSpan_Internal_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671924);
			__BinaryParser.NativeMethodInfoPtr_ReadDateTime_Internal_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671925);
			__BinaryParser.NativeMethodInfoPtr_ReadUInt16_Internal_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671926);
			__BinaryParser.NativeMethodInfoPtr_ReadUInt32_Internal_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671927);
			__BinaryParser.NativeMethodInfoPtr_ReadUInt64_Internal_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671928);
			__BinaryParser.NativeMethodInfoPtr_ReadSerializationHeaderRecord_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671929);
			__BinaryParser.NativeMethodInfoPtr_ReadAssembly_Internal_Void_BinaryHeaderEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671930);
			__BinaryParser.NativeMethodInfoPtr_ReadObject_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671931);
			__BinaryParser.NativeMethodInfoPtr_ReadCrossAppDomainMap_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671932);
			__BinaryParser.NativeMethodInfoPtr_ReadObjectWithMap_Internal_Void_BinaryHeaderEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671933);
			__BinaryParser.NativeMethodInfoPtr_ReadObjectWithMap_Private_Void_BinaryObjectWithMap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671934);
			__BinaryParser.NativeMethodInfoPtr_ReadObjectWithMapTyped_Internal_Void_BinaryHeaderEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671935);
			__BinaryParser.NativeMethodInfoPtr_ReadObjectWithMapTyped_Private_Void_BinaryObjectWithMapTyped_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671936);
			__BinaryParser.NativeMethodInfoPtr_ReadObjectString_Private_Void_BinaryHeaderEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671937);
			__BinaryParser.NativeMethodInfoPtr_ReadMemberPrimitiveTyped_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671938);
			__BinaryParser.NativeMethodInfoPtr_ReadArray_Private_Void_BinaryHeaderEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671939);
			__BinaryParser.NativeMethodInfoPtr_ReadArrayAsBytes_Private_Void_ParseRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671940);
			__BinaryParser.NativeMethodInfoPtr_ReadMemberPrimitiveUnTyped_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671941);
			__BinaryParser.NativeMethodInfoPtr_ReadMemberReference_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671942);
			__BinaryParser.NativeMethodInfoPtr_ReadObjectNull_Private_Void_BinaryHeaderEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671943);
			__BinaryParser.NativeMethodInfoPtr_ReadMessageEnd_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671944);
			__BinaryParser.NativeMethodInfoPtr_ReadValue_Internal_Object_InternalPrimitiveTypeE_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671945);
			__BinaryParser.NativeMethodInfoPtr_GetOp_Private_ObjectProgress_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671946);
			__BinaryParser.NativeMethodInfoPtr_PutOp_Private_Void_ObjectProgress_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__BinaryParser>.NativeClassPtr, 100671947);
		}

		// Token: 0x06003FFF RID: 16383 RVA: 0x0000215C File Offset: 0x0000035C
		public __BinaryParser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x06004000 RID: 16384 RVA: 0x0015DEB0 File Offset: 0x0015C0B0
		// (set) Token: 0x06004001 RID: 16385 RVA: 0x0015DEE4 File Offset: 0x0015C0E4
		public unsafe ObjectReader objectReader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_objectReader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_objectReader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x06004002 RID: 16386 RVA: 0x0015DF0C File Offset: 0x0015C10C
		// (set) Token: 0x06004003 RID: 16387 RVA: 0x0015DF40 File Offset: 0x0015C140
		public unsafe Stream input
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_input);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_input), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x06004004 RID: 16388 RVA: 0x0015DF68 File Offset: 0x0015C168
		// (set) Token: 0x06004005 RID: 16389 RVA: 0x0015DF90 File Offset: 0x0015C190
		public unsafe long topId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_topId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_topId)) = value;
			}
		}

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x06004006 RID: 16390 RVA: 0x0015DFB4 File Offset: 0x0015C1B4
		// (set) Token: 0x06004007 RID: 16391 RVA: 0x0015DFDC File Offset: 0x0015C1DC
		public unsafe long headerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_headerId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_headerId)) = value;
			}
		}

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x06004008 RID: 16392 RVA: 0x0015E000 File Offset: 0x0015C200
		// (set) Token: 0x06004009 RID: 16393 RVA: 0x0015E034 File Offset: 0x0015C234
		public unsafe SizedArray objectMapIdTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_objectMapIdTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SizedArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_objectMapIdTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x0600400A RID: 16394 RVA: 0x0015E05C File Offset: 0x0015C25C
		// (set) Token: 0x0600400B RID: 16395 RVA: 0x0015E090 File Offset: 0x0015C290
		public unsafe SizedArray assemIdToAssemblyTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_assemIdToAssemblyTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SizedArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_assemIdToAssemblyTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x0600400C RID: 16396 RVA: 0x0015E0B8 File Offset: 0x0015C2B8
		// (set) Token: 0x0600400D RID: 16397 RVA: 0x0015E0EC File Offset: 0x0015C2EC
		public unsafe SerStack stack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_stack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerStack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_stack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x0600400E RID: 16398 RVA: 0x0015E114 File Offset: 0x0015C314
		// (set) Token: 0x0600400F RID: 16399 RVA: 0x0015E13C File Offset: 0x0015C33C
		public unsafe BinaryTypeEnum expectedType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_expectedType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_expectedType)) = value;
			}
		}

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x06004010 RID: 16400 RVA: 0x0015E160 File Offset: 0x0015C360
		// (set) Token: 0x06004011 RID: 16401 RVA: 0x0015E194 File Offset: 0x0015C394
		public unsafe Object expectedTypeInformation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_expectedTypeInformation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_expectedTypeInformation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x06004012 RID: 16402 RVA: 0x0015E1BC File Offset: 0x0015C3BC
		// (set) Token: 0x06004013 RID: 16403 RVA: 0x0015E1F0 File Offset: 0x0015C3F0
		public unsafe ParseRecord field_Internal_ParseRecord_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_field_Internal_ParseRecord_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseRecord>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_field_Internal_ParseRecord_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x06004014 RID: 16404 RVA: 0x0015E218 File Offset: 0x0015C418
		// (set) Token: 0x06004015 RID: 16405 RVA: 0x0015E24C File Offset: 0x0015C44C
		public unsafe BinaryAssemblyInfo systemAssemblyInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_systemAssemblyInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryAssemblyInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_systemAssemblyInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x06004016 RID: 16406 RVA: 0x0015E274 File Offset: 0x0015C474
		// (set) Token: 0x06004017 RID: 16407 RVA: 0x0015E2A8 File Offset: 0x0015C4A8
		public unsafe BinaryReader dataReader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_dataReader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_dataReader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x06004018 RID: 16408 RVA: 0x0015E2D0 File Offset: 0x0015C4D0
		// (set) Token: 0x06004019 RID: 16409 RVA: 0x0015E2FB File Offset: 0x0015C4FB
		public unsafe static Encoding encoding
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(__BinaryParser.NativeFieldInfoPtr_encoding, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(__BinaryParser.NativeFieldInfoPtr_encoding, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x0600401A RID: 16410 RVA: 0x0015E310 File Offset: 0x0015C510
		// (set) Token: 0x0600401B RID: 16411 RVA: 0x0015E344 File Offset: 0x0015C544
		public unsafe SerStack opPool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_opPool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerStack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_opPool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x0600401C RID: 16412 RVA: 0x0015E36C File Offset: 0x0015C56C
		// (set) Token: 0x0600401D RID: 16413 RVA: 0x0015E3A0 File Offset: 0x0015C5A0
		public unsafe BinaryObject binaryObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_binaryObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_binaryObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x0600401E RID: 16414 RVA: 0x0015E3C8 File Offset: 0x0015C5C8
		// (set) Token: 0x0600401F RID: 16415 RVA: 0x0015E3FC File Offset: 0x0015C5FC
		public unsafe BinaryObjectWithMap bowm
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_bowm);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryObjectWithMap>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_bowm), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x06004020 RID: 16416 RVA: 0x0015E424 File Offset: 0x0015C624
		// (set) Token: 0x06004021 RID: 16417 RVA: 0x0015E458 File Offset: 0x0015C658
		public unsafe BinaryObjectWithMapTyped bowmt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_bowmt);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryObjectWithMapTyped>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_bowmt), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x06004022 RID: 16418 RVA: 0x0015E480 File Offset: 0x0015C680
		// (set) Token: 0x06004023 RID: 16419 RVA: 0x0015E4B4 File Offset: 0x0015C6B4
		public unsafe BinaryObjectString objectString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_objectString);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryObjectString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_objectString), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x06004024 RID: 16420 RVA: 0x0015E4DC File Offset: 0x0015C6DC
		// (set) Token: 0x06004025 RID: 16421 RVA: 0x0015E510 File Offset: 0x0015C710
		public unsafe BinaryCrossAppDomainString crossAppDomainString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_crossAppDomainString);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryCrossAppDomainString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_crossAppDomainString), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x06004026 RID: 16422 RVA: 0x0015E538 File Offset: 0x0015C738
		// (set) Token: 0x06004027 RID: 16423 RVA: 0x0015E56C File Offset: 0x0015C76C
		public unsafe MemberPrimitiveTyped memberPrimitiveTyped
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_memberPrimitiveTyped);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemberPrimitiveTyped>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_memberPrimitiveTyped), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x06004028 RID: 16424 RVA: 0x0015E594 File Offset: 0x0015C794
		// (set) Token: 0x06004029 RID: 16425 RVA: 0x0015E5C8 File Offset: 0x0015C7C8
		public unsafe Il2CppStructArray<byte> byteBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_byteBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_byteBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x0600402A RID: 16426 RVA: 0x0015E5F0 File Offset: 0x0015C7F0
		// (set) Token: 0x0600402B RID: 16427 RVA: 0x0015E624 File Offset: 0x0015C824
		public unsafe MemberPrimitiveUnTyped memberPrimitiveUnTyped
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_memberPrimitiveUnTyped);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemberPrimitiveUnTyped>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_memberPrimitiveUnTyped), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x0600402C RID: 16428 RVA: 0x0015E64C File Offset: 0x0015C84C
		// (set) Token: 0x0600402D RID: 16429 RVA: 0x0015E680 File Offset: 0x0015C880
		public unsafe MemberReference memberReference
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_memberReference);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemberReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_memberReference), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x0600402E RID: 16430 RVA: 0x0015E6A8 File Offset: 0x0015C8A8
		// (set) Token: 0x0600402F RID: 16431 RVA: 0x0015E6DC File Offset: 0x0015C8DC
		public unsafe ObjectNull objectNull
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_objectNull);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectNull>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__BinaryParser.NativeFieldInfoPtr_objectNull), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x06004030 RID: 16432 RVA: 0x0015E704 File Offset: 0x0015C904
		// (set) Token: 0x06004031 RID: 16433 RVA: 0x0015E72F File Offset: 0x0015C92F
		public unsafe static MessageEnd messageEnd
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(__BinaryParser.NativeFieldInfoPtr_messageEnd, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MessageEnd>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(__BinaryParser.NativeFieldInfoPtr_messageEnd, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040035A6 RID: 13734
		private static readonly IntPtr NativeFieldInfoPtr_objectReader;

		// Token: 0x040035A7 RID: 13735
		private static readonly IntPtr NativeFieldInfoPtr_input;

		// Token: 0x040035A8 RID: 13736
		private static readonly IntPtr NativeFieldInfoPtr_topId;

		// Token: 0x040035A9 RID: 13737
		private static readonly IntPtr NativeFieldInfoPtr_headerId;

		// Token: 0x040035AA RID: 13738
		private static readonly IntPtr NativeFieldInfoPtr_objectMapIdTable;

		// Token: 0x040035AB RID: 13739
		private static readonly IntPtr NativeFieldInfoPtr_assemIdToAssemblyTable;

		// Token: 0x040035AC RID: 13740
		private static readonly IntPtr NativeFieldInfoPtr_stack;

		// Token: 0x040035AD RID: 13741
		private static readonly IntPtr NativeFieldInfoPtr_expectedType;

		// Token: 0x040035AE RID: 13742
		private static readonly IntPtr NativeFieldInfoPtr_expectedTypeInformation;

		// Token: 0x040035AF RID: 13743
		private static readonly IntPtr NativeFieldInfoPtr_field_Internal_ParseRecord_0;

		// Token: 0x040035B0 RID: 13744
		private static readonly IntPtr NativeFieldInfoPtr_systemAssemblyInfo;

		// Token: 0x040035B1 RID: 13745
		private static readonly IntPtr NativeFieldInfoPtr_dataReader;

		// Token: 0x040035B2 RID: 13746
		private static readonly IntPtr NativeFieldInfoPtr_encoding;

		// Token: 0x040035B3 RID: 13747
		private static readonly IntPtr NativeFieldInfoPtr_opPool;

		// Token: 0x040035B4 RID: 13748
		private static readonly IntPtr NativeFieldInfoPtr_binaryObject;

		// Token: 0x040035B5 RID: 13749
		private static readonly IntPtr NativeFieldInfoPtr_bowm;

		// Token: 0x040035B6 RID: 13750
		private static readonly IntPtr NativeFieldInfoPtr_bowmt;

		// Token: 0x040035B7 RID: 13751
		private static readonly IntPtr NativeFieldInfoPtr_objectString;

		// Token: 0x040035B8 RID: 13752
		private static readonly IntPtr NativeFieldInfoPtr_crossAppDomainString;

		// Token: 0x040035B9 RID: 13753
		private static readonly IntPtr NativeFieldInfoPtr_memberPrimitiveTyped;

		// Token: 0x040035BA RID: 13754
		private static readonly IntPtr NativeFieldInfoPtr_byteBuffer;

		// Token: 0x040035BB RID: 13755
		private static readonly IntPtr NativeFieldInfoPtr_memberPrimitiveUnTyped;

		// Token: 0x040035BC RID: 13756
		private static readonly IntPtr NativeFieldInfoPtr_memberReference;

		// Token: 0x040035BD RID: 13757
		private static readonly IntPtr NativeFieldInfoPtr_objectNull;

		// Token: 0x040035BE RID: 13758
		private static readonly IntPtr NativeFieldInfoPtr_messageEnd;

		// Token: 0x040035BF RID: 13759
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Stream_ObjectReader_0;

		// Token: 0x040035C0 RID: 13760
		private static readonly IntPtr NativeMethodInfoPtr_get_SystemAssemblyInfo_Internal_get_BinaryAssemblyInfo_0;

		// Token: 0x040035C1 RID: 13761
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectMapIdTable_Internal_get_SizedArray_0;

		// Token: 0x040035C2 RID: 13762
		private static readonly IntPtr NativeMethodInfoPtr_get_AssemIdToAssemblyTable_Internal_get_SizedArray_0;

		// Token: 0x040035C3 RID: 13763
		private static readonly IntPtr NativeMethodInfoPtr_get_prs_Internal_get_ParseRecord_0;

		// Token: 0x040035C4 RID: 13764
		private static readonly IntPtr NativeMethodInfoPtr_Run_Internal_Void_0;

		// Token: 0x040035C5 RID: 13765
		private static readonly IntPtr NativeMethodInfoPtr_ReadBegin_Internal_Void_0;

		// Token: 0x040035C6 RID: 13766
		private static readonly IntPtr NativeMethodInfoPtr_ReadEnd_Internal_Void_0;

		// Token: 0x040035C7 RID: 13767
		private static readonly IntPtr NativeMethodInfoPtr_ReadBoolean_Internal_Boolean_0;

		// Token: 0x040035C8 RID: 13768
		private static readonly IntPtr NativeMethodInfoPtr_ReadByte_Internal_Byte_0;

		// Token: 0x040035C9 RID: 13769
		private static readonly IntPtr NativeMethodInfoPtr_ReadBytes_Internal_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040035CA RID: 13770
		private static readonly IntPtr NativeMethodInfoPtr_ReadBytes_Internal_Void_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x040035CB RID: 13771
		private static readonly IntPtr NativeMethodInfoPtr_ReadChar_Internal_Char_0;

		// Token: 0x040035CC RID: 13772
		private static readonly IntPtr NativeMethodInfoPtr_ReadChars_Internal_Il2CppStructArray_1_Char_Int32_0;

		// Token: 0x040035CD RID: 13773
		private static readonly IntPtr NativeMethodInfoPtr_ReadDecimal_Internal_Decimal_0;

		// Token: 0x040035CE RID: 13774
		private static readonly IntPtr NativeMethodInfoPtr_ReadSingle_Internal_Single_0;

		// Token: 0x040035CF RID: 13775
		private static readonly IntPtr NativeMethodInfoPtr_ReadDouble_Internal_Double_0;

		// Token: 0x040035D0 RID: 13776
		private static readonly IntPtr NativeMethodInfoPtr_ReadInt16_Internal_Int16_0;

		// Token: 0x040035D1 RID: 13777
		private static readonly IntPtr NativeMethodInfoPtr_ReadInt32_Internal_Int32_0;

		// Token: 0x040035D2 RID: 13778
		private static readonly IntPtr NativeMethodInfoPtr_ReadInt64_Internal_Int64_0;

		// Token: 0x040035D3 RID: 13779
		private static readonly IntPtr NativeMethodInfoPtr_ReadSByte_Internal_SByte_0;

		// Token: 0x040035D4 RID: 13780
		private static readonly IntPtr NativeMethodInfoPtr_ReadString_Internal_String_0;

		// Token: 0x040035D5 RID: 13781
		private static readonly IntPtr NativeMethodInfoPtr_ReadTimeSpan_Internal_TimeSpan_0;

		// Token: 0x040035D6 RID: 13782
		private static readonly IntPtr NativeMethodInfoPtr_ReadDateTime_Internal_DateTime_0;

		// Token: 0x040035D7 RID: 13783
		private static readonly IntPtr NativeMethodInfoPtr_ReadUInt16_Internal_UInt16_0;

		// Token: 0x040035D8 RID: 13784
		private static readonly IntPtr NativeMethodInfoPtr_ReadUInt32_Internal_UInt32_0;

		// Token: 0x040035D9 RID: 13785
		private static readonly IntPtr NativeMethodInfoPtr_ReadUInt64_Internal_UInt64_0;

		// Token: 0x040035DA RID: 13786
		private static readonly IntPtr NativeMethodInfoPtr_ReadSerializationHeaderRecord_Internal_Void_0;

		// Token: 0x040035DB RID: 13787
		private static readonly IntPtr NativeMethodInfoPtr_ReadAssembly_Internal_Void_BinaryHeaderEnum_0;

		// Token: 0x040035DC RID: 13788
		private static readonly IntPtr NativeMethodInfoPtr_ReadObject_Private_Void_0;

		// Token: 0x040035DD RID: 13789
		private static readonly IntPtr NativeMethodInfoPtr_ReadCrossAppDomainMap_Internal_Void_0;

		// Token: 0x040035DE RID: 13790
		private static readonly IntPtr NativeMethodInfoPtr_ReadObjectWithMap_Internal_Void_BinaryHeaderEnum_0;

		// Token: 0x040035DF RID: 13791
		private static readonly IntPtr NativeMethodInfoPtr_ReadObjectWithMap_Private_Void_BinaryObjectWithMap_0;

		// Token: 0x040035E0 RID: 13792
		private static readonly IntPtr NativeMethodInfoPtr_ReadObjectWithMapTyped_Internal_Void_BinaryHeaderEnum_0;

		// Token: 0x040035E1 RID: 13793
		private static readonly IntPtr NativeMethodInfoPtr_ReadObjectWithMapTyped_Private_Void_BinaryObjectWithMapTyped_0;

		// Token: 0x040035E2 RID: 13794
		private static readonly IntPtr NativeMethodInfoPtr_ReadObjectString_Private_Void_BinaryHeaderEnum_0;

		// Token: 0x040035E3 RID: 13795
		private static readonly IntPtr NativeMethodInfoPtr_ReadMemberPrimitiveTyped_Private_Void_0;

		// Token: 0x040035E4 RID: 13796
		private static readonly IntPtr NativeMethodInfoPtr_ReadArray_Private_Void_BinaryHeaderEnum_0;

		// Token: 0x040035E5 RID: 13797
		private static readonly IntPtr NativeMethodInfoPtr_ReadArrayAsBytes_Private_Void_ParseRecord_0;

		// Token: 0x040035E6 RID: 13798
		private static readonly IntPtr NativeMethodInfoPtr_ReadMemberPrimitiveUnTyped_Private_Void_0;

		// Token: 0x040035E7 RID: 13799
		private static readonly IntPtr NativeMethodInfoPtr_ReadMemberReference_Private_Void_0;

		// Token: 0x040035E8 RID: 13800
		private static readonly IntPtr NativeMethodInfoPtr_ReadObjectNull_Private_Void_BinaryHeaderEnum_0;

		// Token: 0x040035E9 RID: 13801
		private static readonly IntPtr NativeMethodInfoPtr_ReadMessageEnd_Private_Void_0;

		// Token: 0x040035EA RID: 13802
		private static readonly IntPtr NativeMethodInfoPtr_ReadValue_Internal_Object_InternalPrimitiveTypeE_0;

		// Token: 0x040035EB RID: 13803
		private static readonly IntPtr NativeMethodInfoPtr_GetOp_Private_ObjectProgress_0;

		// Token: 0x040035EC RID: 13804
		private static readonly IntPtr NativeMethodInfoPtr_PutOp_Private_Void_ObjectProgress_0;
	}
}
