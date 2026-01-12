using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Text;

namespace Il2CppSystem.IO
{
	// Token: 0x0200079B RID: 1947
	public class BinaryReader : Object
	{
		// Token: 0x06006100 RID: 24832 RVA: 0x00210060 File Offset: 0x0020E260
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 1373207, RefRangeEnd = 1373234, XrefRangeStart = 1373202, XrefRangeEnd = 1373207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryReader(Stream input)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryReader.NativeMethodInfoPtr__ctor_Public_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006101 RID: 24833 RVA: 0x002100C4 File Offset: 0x0020E2C4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1373235, RefRangeEnd = 1373238, XrefRangeStart = 1373234, XrefRangeEnd = 1373235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryReader(Stream input, Encoding encoding)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryReader.NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006102 RID: 24834 RVA: 0x00210140 File Offset: 0x0020E340
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1373256, RefRangeEnd = 1373258, XrefRangeStart = 1373238, XrefRangeEnd = 1373256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryReader(Stream input, Encoding encoding, bool leaveOpen)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leaveOpen;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryReader.NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170018B1 RID: 6321
		// (get) Token: 0x06006103 RID: 24835 RVA: 0x002101D0 File Offset: 0x0020E3D0
		public unsafe virtual Stream BaseStream
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_get_BaseStream_Public_Virtual_New_get_Stream_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
			}
		}

		// Token: 0x06006104 RID: 24836 RVA: 0x00210234 File Offset: 0x0020E434
		[CallerCount(0)]
		public unsafe virtual void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006105 RID: 24837 RVA: 0x00210284 File Offset: 0x0020E484
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1373258, XrefRangeEnd = 1373265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006106 RID: 24838 RVA: 0x002102E4 File Offset: 0x0020E4E4
		[CallerCount(0)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryReader.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006107 RID: 24839 RVA: 0x00210328 File Offset: 0x0020E528
		[CallerCount(0)]
		public unsafe virtual int PeekChar()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_PeekChar_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006108 RID: 24840 RVA: 0x00210384 File Offset: 0x0020E584
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1373265, XrefRangeEnd = 1373267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Read()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006109 RID: 24841 RVA: 0x002103E0 File Offset: 0x0020E5E0
		[CallerCount(0)]
		public unsafe virtual bool ReadBoolean()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_ReadBoolean_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600610A RID: 24842 RVA: 0x0021043C File Offset: 0x0020E63C
		[CallerCount(0)]
		public unsafe virtual byte ReadByte()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_ReadByte_Public_Virtual_New_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600610B RID: 24843 RVA: 0x00210498 File Offset: 0x0020E698
		[CallerCount(0)]
		public unsafe virtual sbyte ReadSByte()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_ReadSByte_Public_Virtual_New_SByte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600610C RID: 24844 RVA: 0x002104F4 File Offset: 0x0020E6F4
		[CallerCount(0)]
		public unsafe virtual char ReadChar()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_ReadChar_Public_Virtual_New_Char_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600610D RID: 24845 RVA: 0x00210550 File Offset: 0x0020E750
		[CallerCount(0)]
		public unsafe virtual short ReadInt16()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_ReadInt16_Public_Virtual_New_Int16_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600610E RID: 24846 RVA: 0x002105AC File Offset: 0x0020E7AC
		[CallerCount(0)]
		public unsafe virtual ushort ReadUInt16()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_ReadUInt16_Public_Virtual_New_UInt16_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600610F RID: 24847 RVA: 0x00210608 File Offset: 0x0020E808
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1373267, XrefRangeEnd = 1373268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int ReadInt32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_ReadInt32_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006110 RID: 24848 RVA: 0x00210664 File Offset: 0x0020E864
		[CallerCount(0)]
		public unsafe virtual uint ReadUInt32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_ReadUInt32_Public_Virtual_New_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006111 RID: 24849 RVA: 0x002106C0 File Offset: 0x0020E8C0
		[CallerCount(0)]
		public unsafe virtual long ReadInt64()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_ReadInt64_Public_Virtual_New_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006112 RID: 24850 RVA: 0x0021071C File Offset: 0x0020E91C
		[CallerCount(0)]
		public unsafe virtual ulong ReadUInt64()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_ReadUInt64_Public_Virtual_New_UInt64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006113 RID: 24851 RVA: 0x00210778 File Offset: 0x0020E978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1373268, XrefRangeEnd = 1373269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual float ReadSingle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_ReadSingle_Public_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006114 RID: 24852 RVA: 0x002107D4 File Offset: 0x0020E9D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1373269, XrefRangeEnd = 1373270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual double ReadDouble()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_ReadDouble_Public_Virtual_New_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006115 RID: 24853 RVA: 0x00210830 File Offset: 0x0020EA30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1373270, XrefRangeEnd = 1373280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Decimal ReadDecimal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_ReadDecimal_Public_Virtual_New_Decimal_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006116 RID: 24854 RVA: 0x0021088C File Offset: 0x0020EA8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1373280, XrefRangeEnd = 1373293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string ReadString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_ReadString_Public_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06006117 RID: 24855 RVA: 0x002108E4 File Offset: 0x0020EAE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1373309, RefRangeEnd = 1373310, XrefRangeStart = 1373293, XrefRangeEnd = 1373309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int InternalReadChars(Il2CppStructArray<char> buffer, int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryReader.NativeMethodInfoPtr_InternalReadChars_Private_Int32_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006118 RID: 24856 RVA: 0x00210974 File Offset: 0x0020EB74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1373318, RefRangeEnd = 1373319, XrefRangeStart = 1373310, XrefRangeEnd = 1373318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int InternalReadOneChar()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryReader.NativeMethodInfoPtr_InternalReadOneChar_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006119 RID: 24857 RVA: 0x002109C4 File Offset: 0x0020EBC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1373319, XrefRangeEnd = 1373327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppStructArray<char> ReadChars(int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_ReadChars_Public_Virtual_New_Il2CppStructArray_1_Char_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
			}
		}

		// Token: 0x0600611A RID: 24858 RVA: 0x00210A38 File Offset: 0x0020EC38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1373327, XrefRangeEnd = 1373364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Read(Il2CppStructArray<byte> buffer, int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600611B RID: 24859 RVA: 0x00210AD0 File Offset: 0x0020ECD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1373364, XrefRangeEnd = 1373371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppStructArray<byte> ReadBytes(int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_ReadBytes_Public_Virtual_New_Il2CppStructArray_1_Byte_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x0600611C RID: 24860 RVA: 0x00210B44 File Offset: 0x0020ED44
		[CallerCount(0)]
		public unsafe virtual void FillBuffer(int numBytes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref numBytes;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryReader.NativeMethodInfoPtr_FillBuffer_Protected_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600611D RID: 24861 RVA: 0x00210BA4 File Offset: 0x0020EDA4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1373371, RefRangeEnd = 1373377, XrefRangeStart = 1373371, XrefRangeEnd = 1373371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Read7BitEncodedInt()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryReader.NativeMethodInfoPtr_Read7BitEncodedInt_FamOrAssem_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600611E RID: 24862 RVA: 0x00210BF4 File Offset: 0x0020EDF4
		// Note: this type is marked as 'beforefieldinit'.
		static BinaryReader()
		{
			Il2CppClassPointerStore<BinaryReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "BinaryReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr);
			BinaryReader.NativeFieldInfoPtr_m_stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, "m_stream");
			BinaryReader.NativeFieldInfoPtr_m_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, "m_buffer");
			BinaryReader.NativeFieldInfoPtr_m_decoder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, "m_decoder");
			BinaryReader.NativeFieldInfoPtr_m_charBytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, "m_charBytes");
			BinaryReader.NativeFieldInfoPtr_m_singleChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, "m_singleChar");
			BinaryReader.NativeFieldInfoPtr_m_charBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, "m_charBuffer");
			BinaryReader.NativeFieldInfoPtr_m_maxCharsSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, "m_maxCharsSize");
			BinaryReader.NativeFieldInfoPtr_m_2BytesPerChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, "m_2BytesPerChar");
			BinaryReader.NativeFieldInfoPtr_m_isMemoryStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, "m_isMemoryStream");
			BinaryReader.NativeFieldInfoPtr_m_leaveOpen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, "m_leaveOpen");
			BinaryReader.NativeMethodInfoPtr__ctor_Public_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676306);
			BinaryReader.NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676307);
			BinaryReader.NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676308);
			BinaryReader.NativeMethodInfoPtr_get_BaseStream_Public_Virtual_New_get_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676309);
			BinaryReader.NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676310);
			BinaryReader.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676311);
			BinaryReader.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676312);
			BinaryReader.NativeMethodInfoPtr_PeekChar_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676313);
			BinaryReader.NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676314);
			BinaryReader.NativeMethodInfoPtr_ReadBoolean_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676315);
			BinaryReader.NativeMethodInfoPtr_ReadByte_Public_Virtual_New_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676316);
			BinaryReader.NativeMethodInfoPtr_ReadSByte_Public_Virtual_New_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676317);
			BinaryReader.NativeMethodInfoPtr_ReadChar_Public_Virtual_New_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676318);
			BinaryReader.NativeMethodInfoPtr_ReadInt16_Public_Virtual_New_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676319);
			BinaryReader.NativeMethodInfoPtr_ReadUInt16_Public_Virtual_New_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676320);
			BinaryReader.NativeMethodInfoPtr_ReadInt32_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676321);
			BinaryReader.NativeMethodInfoPtr_ReadUInt32_Public_Virtual_New_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676322);
			BinaryReader.NativeMethodInfoPtr_ReadInt64_Public_Virtual_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676323);
			BinaryReader.NativeMethodInfoPtr_ReadUInt64_Public_Virtual_New_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676324);
			BinaryReader.NativeMethodInfoPtr_ReadSingle_Public_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676325);
			BinaryReader.NativeMethodInfoPtr_ReadDouble_Public_Virtual_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676326);
			BinaryReader.NativeMethodInfoPtr_ReadDecimal_Public_Virtual_New_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676327);
			BinaryReader.NativeMethodInfoPtr_ReadString_Public_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676328);
			BinaryReader.NativeMethodInfoPtr_InternalReadChars_Private_Int32_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676329);
			BinaryReader.NativeMethodInfoPtr_InternalReadOneChar_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676330);
			BinaryReader.NativeMethodInfoPtr_ReadChars_Public_Virtual_New_Il2CppStructArray_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676331);
			BinaryReader.NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676332);
			BinaryReader.NativeMethodInfoPtr_ReadBytes_Public_Virtual_New_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676333);
			BinaryReader.NativeMethodInfoPtr_FillBuffer_Protected_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676334);
			BinaryReader.NativeMethodInfoPtr_Read7BitEncodedInt_FamOrAssem_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReader>.NativeClassPtr, 100676335);
		}

		// Token: 0x0600611F RID: 24863 RVA: 0x0000215C File Offset: 0x0000035C
		public BinaryReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170018A7 RID: 6311
		// (get) Token: 0x06006120 RID: 24864 RVA: 0x00210F44 File Offset: 0x0020F144
		// (set) Token: 0x06006121 RID: 24865 RVA: 0x00210F78 File Offset: 0x0020F178
		public unsafe Stream m_stream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_stream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_stream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170018A8 RID: 6312
		// (get) Token: 0x06006122 RID: 24866 RVA: 0x00210FA0 File Offset: 0x0020F1A0
		// (set) Token: 0x06006123 RID: 24867 RVA: 0x00210FD4 File Offset: 0x0020F1D4
		public unsafe Il2CppStructArray<byte> m_buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_buffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170018A9 RID: 6313
		// (get) Token: 0x06006124 RID: 24868 RVA: 0x00210FFC File Offset: 0x0020F1FC
		// (set) Token: 0x06006125 RID: 24869 RVA: 0x00211030 File Offset: 0x0020F230
		public unsafe Decoder m_decoder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_decoder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Decoder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_decoder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170018AA RID: 6314
		// (get) Token: 0x06006126 RID: 24870 RVA: 0x00211058 File Offset: 0x0020F258
		// (set) Token: 0x06006127 RID: 24871 RVA: 0x0021108C File Offset: 0x0020F28C
		public unsafe Il2CppStructArray<byte> m_charBytes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_charBytes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_charBytes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170018AB RID: 6315
		// (get) Token: 0x06006128 RID: 24872 RVA: 0x002110B4 File Offset: 0x0020F2B4
		// (set) Token: 0x06006129 RID: 24873 RVA: 0x002110E8 File Offset: 0x0020F2E8
		public unsafe Il2CppStructArray<char> m_singleChar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_singleChar);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_singleChar), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170018AC RID: 6316
		// (get) Token: 0x0600612A RID: 24874 RVA: 0x00211110 File Offset: 0x0020F310
		// (set) Token: 0x0600612B RID: 24875 RVA: 0x00211144 File Offset: 0x0020F344
		public unsafe Il2CppStructArray<char> m_charBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_charBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_charBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170018AD RID: 6317
		// (get) Token: 0x0600612C RID: 24876 RVA: 0x0021116C File Offset: 0x0020F36C
		// (set) Token: 0x0600612D RID: 24877 RVA: 0x00211194 File Offset: 0x0020F394
		public unsafe int m_maxCharsSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_maxCharsSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_maxCharsSize)) = value;
			}
		}

		// Token: 0x170018AE RID: 6318
		// (get) Token: 0x0600612E RID: 24878 RVA: 0x002111B8 File Offset: 0x0020F3B8
		// (set) Token: 0x0600612F RID: 24879 RVA: 0x002111E0 File Offset: 0x0020F3E0
		public unsafe bool m_2BytesPerChar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_2BytesPerChar);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_2BytesPerChar)) = value;
			}
		}

		// Token: 0x170018AF RID: 6319
		// (get) Token: 0x06006130 RID: 24880 RVA: 0x00211204 File Offset: 0x0020F404
		// (set) Token: 0x06006131 RID: 24881 RVA: 0x0021122C File Offset: 0x0020F42C
		public unsafe bool m_isMemoryStream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_isMemoryStream);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_isMemoryStream)) = value;
			}
		}

		// Token: 0x170018B0 RID: 6320
		// (get) Token: 0x06006132 RID: 24882 RVA: 0x00211250 File Offset: 0x0020F450
		// (set) Token: 0x06006133 RID: 24883 RVA: 0x00211278 File Offset: 0x0020F478
		public unsafe bool m_leaveOpen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_leaveOpen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryReader.NativeFieldInfoPtr_m_leaveOpen)) = value;
			}
		}

		// Token: 0x0400509B RID: 20635
		private static readonly IntPtr NativeFieldInfoPtr_m_stream;

		// Token: 0x0400509C RID: 20636
		private static readonly IntPtr NativeFieldInfoPtr_m_buffer;

		// Token: 0x0400509D RID: 20637
		private static readonly IntPtr NativeFieldInfoPtr_m_decoder;

		// Token: 0x0400509E RID: 20638
		private static readonly IntPtr NativeFieldInfoPtr_m_charBytes;

		// Token: 0x0400509F RID: 20639
		private static readonly IntPtr NativeFieldInfoPtr_m_singleChar;

		// Token: 0x040050A0 RID: 20640
		private static readonly IntPtr NativeFieldInfoPtr_m_charBuffer;

		// Token: 0x040050A1 RID: 20641
		private static readonly IntPtr NativeFieldInfoPtr_m_maxCharsSize;

		// Token: 0x040050A2 RID: 20642
		private static readonly IntPtr NativeFieldInfoPtr_m_2BytesPerChar;

		// Token: 0x040050A3 RID: 20643
		private static readonly IntPtr NativeFieldInfoPtr_m_isMemoryStream;

		// Token: 0x040050A4 RID: 20644
		private static readonly IntPtr NativeFieldInfoPtr_m_leaveOpen;

		// Token: 0x040050A5 RID: 20645
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_0;

		// Token: 0x040050A6 RID: 20646
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_0;

		// Token: 0x040050A7 RID: 20647
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_Boolean_0;

		// Token: 0x040050A8 RID: 20648
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseStream_Public_Virtual_New_get_Stream_0;

		// Token: 0x040050A9 RID: 20649
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0;

		// Token: 0x040050AA RID: 20650
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x040050AB RID: 20651
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040050AC RID: 20652
		private static readonly IntPtr NativeMethodInfoPtr_PeekChar_Public_Virtual_New_Int32_0;

		// Token: 0x040050AD RID: 20653
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_0;

		// Token: 0x040050AE RID: 20654
		private static readonly IntPtr NativeMethodInfoPtr_ReadBoolean_Public_Virtual_New_Boolean_0;

		// Token: 0x040050AF RID: 20655
		private static readonly IntPtr NativeMethodInfoPtr_ReadByte_Public_Virtual_New_Byte_0;

		// Token: 0x040050B0 RID: 20656
		private static readonly IntPtr NativeMethodInfoPtr_ReadSByte_Public_Virtual_New_SByte_0;

		// Token: 0x040050B1 RID: 20657
		private static readonly IntPtr NativeMethodInfoPtr_ReadChar_Public_Virtual_New_Char_0;

		// Token: 0x040050B2 RID: 20658
		private static readonly IntPtr NativeMethodInfoPtr_ReadInt16_Public_Virtual_New_Int16_0;

		// Token: 0x040050B3 RID: 20659
		private static readonly IntPtr NativeMethodInfoPtr_ReadUInt16_Public_Virtual_New_UInt16_0;

		// Token: 0x040050B4 RID: 20660
		private static readonly IntPtr NativeMethodInfoPtr_ReadInt32_Public_Virtual_New_Int32_0;

		// Token: 0x040050B5 RID: 20661
		private static readonly IntPtr NativeMethodInfoPtr_ReadUInt32_Public_Virtual_New_UInt32_0;

		// Token: 0x040050B6 RID: 20662
		private static readonly IntPtr NativeMethodInfoPtr_ReadInt64_Public_Virtual_New_Int64_0;

		// Token: 0x040050B7 RID: 20663
		private static readonly IntPtr NativeMethodInfoPtr_ReadUInt64_Public_Virtual_New_UInt64_0;

		// Token: 0x040050B8 RID: 20664
		private static readonly IntPtr NativeMethodInfoPtr_ReadSingle_Public_Virtual_New_Single_0;

		// Token: 0x040050B9 RID: 20665
		private static readonly IntPtr NativeMethodInfoPtr_ReadDouble_Public_Virtual_New_Double_0;

		// Token: 0x040050BA RID: 20666
		private static readonly IntPtr NativeMethodInfoPtr_ReadDecimal_Public_Virtual_New_Decimal_0;

		// Token: 0x040050BB RID: 20667
		private static readonly IntPtr NativeMethodInfoPtr_ReadString_Public_Virtual_New_String_0;

		// Token: 0x040050BC RID: 20668
		private static readonly IntPtr NativeMethodInfoPtr_InternalReadChars_Private_Int32_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x040050BD RID: 20669
		private static readonly IntPtr NativeMethodInfoPtr_InternalReadOneChar_Private_Int32_0;

		// Token: 0x040050BE RID: 20670
		private static readonly IntPtr NativeMethodInfoPtr_ReadChars_Public_Virtual_New_Il2CppStructArray_1_Char_Int32_0;

		// Token: 0x040050BF RID: 20671
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x040050C0 RID: 20672
		private static readonly IntPtr NativeMethodInfoPtr_ReadBytes_Public_Virtual_New_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040050C1 RID: 20673
		private static readonly IntPtr NativeMethodInfoPtr_FillBuffer_Protected_Virtual_New_Void_Int32_0;

		// Token: 0x040050C2 RID: 20674
		private static readonly IntPtr NativeMethodInfoPtr_Read7BitEncodedInt_FamOrAssem_Int32_0;
	}
}
