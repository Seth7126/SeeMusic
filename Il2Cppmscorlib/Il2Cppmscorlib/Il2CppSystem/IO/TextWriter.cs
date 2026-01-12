using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Text;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.IO
{
	// Token: 0x02000777 RID: 1911
	[Serializable]
	public class TextWriter : MarshalByRefObject
	{
		// Token: 0x06005E23 RID: 24099 RVA: 0x00200360 File Offset: 0x001FE560
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1368781, RefRangeEnd = 1368784, XrefRangeStart = 1368772, XrefRangeEnd = 1368781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextWriter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextWriter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E24 RID: 24100 RVA: 0x002003AC File Offset: 0x001FE5AC
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1368793, RefRangeEnd = 1368802, XrefRangeStart = 1368784, XrefRangeEnd = 1368793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextWriter(IFormatProvider formatProvider)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextWriter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.NativeMethodInfoPtr__ctor_Protected_Void_IFormatProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170017E9 RID: 6121
		// (get) Token: 0x06005E25 RID: 24101 RVA: 0x00200410 File Offset: 0x001FE610
		public unsafe virtual IFormatProvider FormatProvider
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368802, XrefRangeEnd = 1368806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextWriter.NativeMethodInfoPtr_get_FormatProvider_Public_Virtual_New_get_IFormatProvider_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IFormatProvider>(intPtr3) : null;
			}
		}

		// Token: 0x06005E26 RID: 24102 RVA: 0x00200474 File Offset: 0x001FE674
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368806, XrefRangeEnd = 1368810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextWriter.NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E27 RID: 24103 RVA: 0x002004C4 File Offset: 0x001FE6C4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextWriter.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005E28 RID: 24104 RVA: 0x00200524 File Offset: 0x001FE724
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368810, XrefRangeEnd = 1368814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E29 RID: 24105 RVA: 0x00200568 File Offset: 0x001FE768
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Flush()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextWriter.NativeMethodInfoPtr_Flush_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170017EA RID: 6122
		// (get) Token: 0x06005E2A RID: 24106 RVA: 0x002005B8 File Offset: 0x001FE7B8
		public unsafe virtual Encoding Encoding
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextWriter.NativeMethodInfoPtr_get_Encoding_Public_Abstract_Virtual_New_get_Encoding_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x170017EB RID: 6123
		// (get) Token: 0x06005E2B RID: 24107 RVA: 0x0020061C File Offset: 0x001FE81C
		public unsafe virtual string NewLine
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextWriter.NativeMethodInfoPtr_get_NewLine_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06005E2C RID: 24108 RVA: 0x00200674 File Offset: 0x001FE874
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Write(char value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextWriter.NativeMethodInfoPtr_Write_Public_Virtual_New_Void_Char_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005E2D RID: 24109 RVA: 0x002006D4 File Offset: 0x001FE8D4
		[CallerCount(0)]
		public unsafe virtual void Write(Il2CppStructArray<char> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextWriter.NativeMethodInfoPtr_Write_Public_Virtual_New_Void_Il2CppStructArray_1_Char_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005E2E RID: 24110 RVA: 0x00200738 File Offset: 0x001FE938
		[CallerCount(0)]
		public unsafe virtual void Write(Il2CppStructArray<char> buffer, int index, int count)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextWriter.NativeMethodInfoPtr_Write_Public_Virtual_New_Void_Il2CppStructArray_1_Char_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E2F RID: 24111 RVA: 0x002007C4 File Offset: 0x001FE9C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368814, XrefRangeEnd = 1368815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Write(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextWriter.NativeMethodInfoPtr_Write_Public_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005E30 RID: 24112 RVA: 0x00200828 File Offset: 0x001FEA28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368815, XrefRangeEnd = 1368837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Write(string format, Object arg0, Object arg1, Object arg2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextWriter.NativeMethodInfoPtr_Write_Public_Virtual_New_Void_String_Object_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E31 RID: 24113 RVA: 0x002008D4 File Offset: 0x001FEAD4
		[CallerCount(0)]
		public unsafe virtual void WriteLine()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E32 RID: 24114 RVA: 0x00200924 File Offset: 0x001FEB24
		[CallerCount(0)]
		public unsafe virtual void WriteLine(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005E33 RID: 24115 RVA: 0x00200988 File Offset: 0x001FEB88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368837, XrefRangeEnd = 1368838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void WriteLine(string format, Object arg0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_New_Void_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E34 RID: 24116 RVA: 0x00200A04 File Offset: 0x001FEC04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368838, XrefRangeEnd = 1368839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void WriteLine(string format, Object arg0, Object arg1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_New_Void_String_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E35 RID: 24117 RVA: 0x00200A98 File Offset: 0x001FEC98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368839, XrefRangeEnd = 1368840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void WriteLine(string format, Object arg0, Object arg1, Object arg2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_New_Void_String_Object_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E36 RID: 24118 RVA: 0x00200B44 File Offset: 0x001FED44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368840, XrefRangeEnd = 1368841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void WriteLine(string format, Il2CppReferenceArray<Object> arg = null)
		{
			if (arg == null)
			{
				arg = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_New_Void_String_Il2CppReferenceArray_1_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E37 RID: 24119 RVA: 0x00200BD8 File Offset: 0x001FEDD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368841, XrefRangeEnd = 1368881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task WriteAsync(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextWriter.NativeMethodInfoPtr_WriteAsync_Public_Virtual_New_Task_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06005E38 RID: 24120 RVA: 0x00200C50 File Offset: 0x001FEE50
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1368883, RefRangeEnd = 1368887, XrefRangeStart = 1368881, XrefRangeEnd = 1368883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TextWriter Synchronized(TextWriter writer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.NativeMethodInfoPtr_Synchronized_Public_Static_TextWriter_TextWriter_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextWriter>(intPtr3) : null;
			}
		}

		// Token: 0x06005E39 RID: 24121 RVA: 0x00200CAE File Offset: 0x001FEEAE
		public virtual void WriteLine(string format, params Object[] arg)
		{
			this.WriteLine(format, new Il2CppReferenceArray<Object>(arg));
		}

		// Token: 0x06005E3A RID: 24122 RVA: 0x00200CC4 File Offset: 0x001FEEC4
		// Note: this type is marked as 'beforefieldinit'.
		static TextWriter()
		{
			Il2CppClassPointerStore<TextWriter>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "TextWriter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextWriter>.NativeClassPtr);
			TextWriter.NativeFieldInfoPtr_Null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, "Null");
			TextWriter.NativeFieldInfoPtr_s_coreNewLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, "s_coreNewLine");
			TextWriter.NativeFieldInfoPtr_CoreNewLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, "CoreNewLine");
			TextWriter.NativeFieldInfoPtr_CoreNewLineStr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, "CoreNewLineStr");
			TextWriter.NativeFieldInfoPtr__internalFormatProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, "_internalFormatProvider");
			TextWriter.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675908);
			TextWriter.NativeMethodInfoPtr__ctor_Protected_Void_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675909);
			TextWriter.NativeMethodInfoPtr_get_FormatProvider_Public_Virtual_New_get_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675910);
			TextWriter.NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675911);
			TextWriter.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675912);
			TextWriter.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675913);
			TextWriter.NativeMethodInfoPtr_Flush_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675914);
			TextWriter.NativeMethodInfoPtr_get_Encoding_Public_Abstract_Virtual_New_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675915);
			TextWriter.NativeMethodInfoPtr_get_NewLine_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675916);
			TextWriter.NativeMethodInfoPtr_Write_Public_Virtual_New_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675917);
			TextWriter.NativeMethodInfoPtr_Write_Public_Virtual_New_Void_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675918);
			TextWriter.NativeMethodInfoPtr_Write_Public_Virtual_New_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675919);
			TextWriter.NativeMethodInfoPtr_Write_Public_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675920);
			TextWriter.NativeMethodInfoPtr_Write_Public_Virtual_New_Void_String_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675921);
			TextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675922);
			TextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675923);
			TextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_New_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675924);
			TextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_New_Void_String_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675925);
			TextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_New_Void_String_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675926);
			TextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_New_Void_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675927);
			TextWriter.NativeMethodInfoPtr_WriteAsync_Public_Virtual_New_Task_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675928);
			TextWriter.NativeMethodInfoPtr_Synchronized_Public_Static_TextWriter_TextWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, 100675929);
		}

		// Token: 0x06005E3B RID: 24123 RVA: 0x0001D4FC File Offset: 0x0001B6FC
		public TextWriter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170017E4 RID: 6116
		// (get) Token: 0x06005E3C RID: 24124 RVA: 0x00200F10 File Offset: 0x001FF110
		// (set) Token: 0x06005E3D RID: 24125 RVA: 0x00200F3B File Offset: 0x001FF13B
		public unsafe static TextWriter Null
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextWriter.NativeFieldInfoPtr_Null, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextWriter>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextWriter.NativeFieldInfoPtr_Null, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017E5 RID: 6117
		// (get) Token: 0x06005E3E RID: 24126 RVA: 0x00200F50 File Offset: 0x001FF150
		// (set) Token: 0x06005E3F RID: 24127 RVA: 0x00200F7B File Offset: 0x001FF17B
		public unsafe static Il2CppStructArray<char> s_coreNewLine
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextWriter.NativeFieldInfoPtr_s_coreNewLine, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextWriter.NativeFieldInfoPtr_s_coreNewLine, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017E6 RID: 6118
		// (get) Token: 0x06005E40 RID: 24128 RVA: 0x00200F90 File Offset: 0x001FF190
		// (set) Token: 0x06005E41 RID: 24129 RVA: 0x00200FC4 File Offset: 0x001FF1C4
		public unsafe Il2CppStructArray<char> CoreNewLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextWriter.NativeFieldInfoPtr_CoreNewLine);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextWriter.NativeFieldInfoPtr_CoreNewLine), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017E7 RID: 6119
		// (get) Token: 0x06005E42 RID: 24130 RVA: 0x00200FEC File Offset: 0x001FF1EC
		// (set) Token: 0x06005E43 RID: 24131 RVA: 0x00201015 File Offset: 0x001FF215
		public unsafe string CoreNewLineStr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextWriter.NativeFieldInfoPtr_CoreNewLineStr);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextWriter.NativeFieldInfoPtr_CoreNewLineStr), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170017E8 RID: 6120
		// (get) Token: 0x06005E44 RID: 24132 RVA: 0x0020103C File Offset: 0x001FF23C
		// (set) Token: 0x06005E45 RID: 24133 RVA: 0x00201070 File Offset: 0x001FF270
		public unsafe IFormatProvider _internalFormatProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextWriter.NativeFieldInfoPtr__internalFormatProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IFormatProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextWriter.NativeFieldInfoPtr__internalFormatProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04004E6F RID: 20079
		private static readonly IntPtr NativeFieldInfoPtr_Null;

		// Token: 0x04004E70 RID: 20080
		private static readonly IntPtr NativeFieldInfoPtr_s_coreNewLine;

		// Token: 0x04004E71 RID: 20081
		private static readonly IntPtr NativeFieldInfoPtr_CoreNewLine;

		// Token: 0x04004E72 RID: 20082
		private static readonly IntPtr NativeFieldInfoPtr_CoreNewLineStr;

		// Token: 0x04004E73 RID: 20083
		private static readonly IntPtr NativeFieldInfoPtr__internalFormatProvider;

		// Token: 0x04004E74 RID: 20084
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04004E75 RID: 20085
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_IFormatProvider_0;

		// Token: 0x04004E76 RID: 20086
		private static readonly IntPtr NativeMethodInfoPtr_get_FormatProvider_Public_Virtual_New_get_IFormatProvider_0;

		// Token: 0x04004E77 RID: 20087
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0;

		// Token: 0x04004E78 RID: 20088
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04004E79 RID: 20089
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04004E7A RID: 20090
		private static readonly IntPtr NativeMethodInfoPtr_Flush_Public_Virtual_New_Void_0;

		// Token: 0x04004E7B RID: 20091
		private static readonly IntPtr NativeMethodInfoPtr_get_Encoding_Public_Abstract_Virtual_New_get_Encoding_0;

		// Token: 0x04004E7C RID: 20092
		private static readonly IntPtr NativeMethodInfoPtr_get_NewLine_Public_Virtual_New_get_String_0;

		// Token: 0x04004E7D RID: 20093
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_New_Void_Char_0;

		// Token: 0x04004E7E RID: 20094
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_New_Void_Il2CppStructArray_1_Char_0;

		// Token: 0x04004E7F RID: 20095
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_New_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04004E80 RID: 20096
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_New_Void_String_0;

		// Token: 0x04004E81 RID: 20097
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_New_Void_String_Object_Object_Object_0;

		// Token: 0x04004E82 RID: 20098
		private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Virtual_New_Void_0;

		// Token: 0x04004E83 RID: 20099
		private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Virtual_New_Void_String_0;

		// Token: 0x04004E84 RID: 20100
		private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Virtual_New_Void_String_Object_0;

		// Token: 0x04004E85 RID: 20101
		private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Virtual_New_Void_String_Object_Object_0;

		// Token: 0x04004E86 RID: 20102
		private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Virtual_New_Void_String_Object_Object_Object_0;

		// Token: 0x04004E87 RID: 20103
		private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Virtual_New_Void_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04004E88 RID: 20104
		private static readonly IntPtr NativeMethodInfoPtr_WriteAsync_Public_Virtual_New_Task_String_0;

		// Token: 0x04004E89 RID: 20105
		private static readonly IntPtr NativeMethodInfoPtr_Synchronized_Public_Static_TextWriter_TextWriter_0;

		// Token: 0x02000778 RID: 1912
		[Serializable]
		public sealed class NullTextWriter : TextWriter
		{
			// Token: 0x06005E46 RID: 24134 RVA: 0x00201098 File Offset: 0x001FF298
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368716, XrefRangeEnd = 1368724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NullTextWriter()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextWriter.NullTextWriter>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.NullTextWriter.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170017EC RID: 6124
			// (get) Token: 0x06005E47 RID: 24135 RVA: 0x002010E4 File Offset: 0x001FF2E4
			public unsafe override Encoding Encoding
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.NullTextWriter.NativeMethodInfoPtr_get_Encoding_Public_Virtual_get_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
				}
			}

			// Token: 0x06005E48 RID: 24136 RVA: 0x0020113C File Offset: 0x001FF33C
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Write(Il2CppStructArray<char> buffer, int index, int count)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.NullTextWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005E49 RID: 24137 RVA: 0x002011BC File Offset: 0x001FF3BC
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Write(string value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.NullTextWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005E4A RID: 24138 RVA: 0x00201218 File Offset: 0x001FF418
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void WriteLine()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.NullTextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005E4B RID: 24139 RVA: 0x0020125C File Offset: 0x001FF45C
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void WriteLine(string value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.NullTextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005E4C RID: 24140 RVA: 0x002012B8 File Offset: 0x001FF4B8
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Write(char value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.NullTextWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005E4D RID: 24141 RVA: 0x0020130C File Offset: 0x001FF50C
			// Note: this type is marked as 'beforefieldinit'.
			static NullTextWriter()
			{
				Il2CppClassPointerStore<TextWriter.NullTextWriter>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, "NullTextWriter");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextWriter.NullTextWriter>.NativeClassPtr);
				TextWriter.NullTextWriter.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.NullTextWriter>.NativeClassPtr, 100675931);
				TextWriter.NullTextWriter.NativeMethodInfoPtr_get_Encoding_Public_Virtual_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.NullTextWriter>.NativeClassPtr, 100675932);
				TextWriter.NullTextWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.NullTextWriter>.NativeClassPtr, 100675933);
				TextWriter.NullTextWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.NullTextWriter>.NativeClassPtr, 100675934);
				TextWriter.NullTextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.NullTextWriter>.NativeClassPtr, 100675935);
				TextWriter.NullTextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.NullTextWriter>.NativeClassPtr, 100675936);
				TextWriter.NullTextWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.NullTextWriter>.NativeClassPtr, 100675937);
			}

			// Token: 0x06005E4E RID: 24142 RVA: 0x001FDD8C File Offset: 0x001FBF8C
			public NullTextWriter(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04004E8A RID: 20106
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

			// Token: 0x04004E8B RID: 20107
			private static readonly IntPtr NativeMethodInfoPtr_get_Encoding_Public_Virtual_get_Encoding_0;

			// Token: 0x04004E8C RID: 20108
			private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

			// Token: 0x04004E8D RID: 20109
			private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_String_0;

			// Token: 0x04004E8E RID: 20110
			private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_0;

			// Token: 0x04004E8F RID: 20111
			private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_0;

			// Token: 0x04004E90 RID: 20112
			private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_Char_0;
		}

		// Token: 0x02000779 RID: 1913
		[Serializable]
		public sealed class SyncTextWriter : TextWriter
		{
			// Token: 0x06005E4F RID: 24143 RVA: 0x002013C4 File Offset: 0x001FF5C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368724, XrefRangeEnd = 1368730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SyncTextWriter(TextWriter t)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.SyncTextWriter.NativeMethodInfoPtr__ctor_Internal_Void_TextWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x170017EE RID: 6126
			// (get) Token: 0x06005E50 RID: 24144 RVA: 0x00201428 File Offset: 0x001FF628
			public unsafe override Encoding Encoding
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.SyncTextWriter.NativeMethodInfoPtr_get_Encoding_Public_Virtual_get_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
				}
			}

			// Token: 0x170017EF RID: 6127
			// (get) Token: 0x06005E51 RID: 24145 RVA: 0x00201480 File Offset: 0x001FF680
			public unsafe override IFormatProvider FormatProvider
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.SyncTextWriter.NativeMethodInfoPtr_get_FormatProvider_Public_Virtual_get_IFormatProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IFormatProvider>(intPtr3) : null;
				}
			}

			// Token: 0x170017F0 RID: 6128
			// (get) Token: 0x06005E52 RID: 24146 RVA: 0x002014D8 File Offset: 0x001FF6D8
			public unsafe override string NewLine
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.SyncTextWriter.NativeMethodInfoPtr_get_NewLine_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06005E53 RID: 24147 RVA: 0x00201524 File Offset: 0x001FF724
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368730, XrefRangeEnd = 1368731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Close()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.SyncTextWriter.NativeMethodInfoPtr_Close_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005E54 RID: 24148 RVA: 0x00201568 File Offset: 0x001FF768
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368731, XrefRangeEnd = 1368734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Dispose(bool disposing)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref disposing;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.SyncTextWriter.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005E55 RID: 24149 RVA: 0x002015BC File Offset: 0x001FF7BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368734, XrefRangeEnd = 1368735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Flush()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.SyncTextWriter.NativeMethodInfoPtr_Flush_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005E56 RID: 24150 RVA: 0x00201600 File Offset: 0x001FF800
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Write(char value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.SyncTextWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005E57 RID: 24151 RVA: 0x00201654 File Offset: 0x001FF854
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Write(Il2CppStructArray<char> buffer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.SyncTextWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005E58 RID: 24152 RVA: 0x002016B0 File Offset: 0x001FF8B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368735, XrefRangeEnd = 1368736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Write(Il2CppStructArray<char> buffer, int index, int count)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.SyncTextWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005E59 RID: 24153 RVA: 0x00201730 File Offset: 0x001FF930
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Write(string value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.SyncTextWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005E5A RID: 24154 RVA: 0x0020178C File Offset: 0x001FF98C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368736, XrefRangeEnd = 1368737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Write(string format, Object arg0, Object arg1, Object arg2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.SyncTextWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_String_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005E5B RID: 24155 RVA: 0x00201830 File Offset: 0x001FFA30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368737, XrefRangeEnd = 1368738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void WriteLine()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.SyncTextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005E5C RID: 24156 RVA: 0x00201874 File Offset: 0x001FFA74
			[CallerCount(24)]
			[CachedScanResults(RefRangeStart = 1330754, RefRangeEnd = 1330778, XrefRangeStart = 1330754, XrefRangeEnd = 1330778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void WriteLine(string value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.SyncTextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005E5D RID: 24157 RVA: 0x002018D0 File Offset: 0x001FFAD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368738, XrefRangeEnd = 1368739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void WriteLine(string format, Object arg0)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.SyncTextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005E5E RID: 24158 RVA: 0x00201944 File Offset: 0x001FFB44
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368739, XrefRangeEnd = 1368740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void WriteLine(string format, Object arg0, Object arg1)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.SyncTextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005E5F RID: 24159 RVA: 0x002019D0 File Offset: 0x001FFBD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368740, XrefRangeEnd = 1368741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void WriteLine(string format, Object arg0, Object arg1, Object arg2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.SyncTextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005E60 RID: 24160 RVA: 0x00201A74 File Offset: 0x001FFC74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368741, XrefRangeEnd = 1368742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void WriteLine(string format, Il2CppReferenceArray<Object> arg = null)
			{
				if (arg == null)
				{
					arg = new Il2CppReferenceArray<Object>(0L);
				}
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.SyncTextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005E61 RID: 24161 RVA: 0x00201AFC File Offset: 0x001FFCFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368742, XrefRangeEnd = 1368750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Task WriteAsync(string value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.SyncTextWriter.NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06005E62 RID: 24162 RVA: 0x00201B69 File Offset: 0x001FFD69
			public override void WriteLine(string format, params Object[] arg)
			{
				this.WriteLine(format, new Il2CppReferenceArray<Object>(arg));
			}

			// Token: 0x06005E63 RID: 24163 RVA: 0x00201B80 File Offset: 0x001FFD80
			// Note: this type is marked as 'beforefieldinit'.
			static SyncTextWriter()
			{
				Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, "SyncTextWriter");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr);
				TextWriter.SyncTextWriter.NativeFieldInfoPtr__out = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, "_out");
				TextWriter.SyncTextWriter.NativeMethodInfoPtr__ctor_Internal_Void_TextWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, 100675938);
				TextWriter.SyncTextWriter.NativeMethodInfoPtr_get_Encoding_Public_Virtual_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, 100675939);
				TextWriter.SyncTextWriter.NativeMethodInfoPtr_get_FormatProvider_Public_Virtual_get_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, 100675940);
				TextWriter.SyncTextWriter.NativeMethodInfoPtr_get_NewLine_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, 100675941);
				TextWriter.SyncTextWriter.NativeMethodInfoPtr_Close_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, 100675942);
				TextWriter.SyncTextWriter.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, 100675943);
				TextWriter.SyncTextWriter.NativeMethodInfoPtr_Flush_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, 100675944);
				TextWriter.SyncTextWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, 100675945);
				TextWriter.SyncTextWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, 100675946);
				TextWriter.SyncTextWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, 100675947);
				TextWriter.SyncTextWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, 100675948);
				TextWriter.SyncTextWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_String_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, 100675949);
				TextWriter.SyncTextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, 100675950);
				TextWriter.SyncTextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, 100675951);
				TextWriter.SyncTextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, 100675952);
				TextWriter.SyncTextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, 100675953);
				TextWriter.SyncTextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, 100675954);
				TextWriter.SyncTextWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, 100675955);
				TextWriter.SyncTextWriter.NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.SyncTextWriter>.NativeClassPtr, 100675956);
			}

			// Token: 0x06005E64 RID: 24164 RVA: 0x001FDD8C File Offset: 0x001FBF8C
			public SyncTextWriter(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170017ED RID: 6125
			// (get) Token: 0x06005E65 RID: 24165 RVA: 0x00201D3C File Offset: 0x001FFF3C
			// (set) Token: 0x06005E66 RID: 24166 RVA: 0x00201D70 File Offset: 0x001FFF70
			public unsafe TextWriter _out
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextWriter.SyncTextWriter.NativeFieldInfoPtr__out);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextWriter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextWriter.SyncTextWriter.NativeFieldInfoPtr__out), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04004E91 RID: 20113
			private static readonly IntPtr NativeFieldInfoPtr__out;

			// Token: 0x04004E92 RID: 20114
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_TextWriter_0;

			// Token: 0x04004E93 RID: 20115
			private static readonly IntPtr NativeMethodInfoPtr_get_Encoding_Public_Virtual_get_Encoding_0;

			// Token: 0x04004E94 RID: 20116
			private static readonly IntPtr NativeMethodInfoPtr_get_FormatProvider_Public_Virtual_get_IFormatProvider_0;

			// Token: 0x04004E95 RID: 20117
			private static readonly IntPtr NativeMethodInfoPtr_get_NewLine_Public_Virtual_get_String_0;

			// Token: 0x04004E96 RID: 20118
			private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Virtual_Void_0;

			// Token: 0x04004E97 RID: 20119
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

			// Token: 0x04004E98 RID: 20120
			private static readonly IntPtr NativeMethodInfoPtr_Flush_Public_Virtual_Void_0;

			// Token: 0x04004E99 RID: 20121
			private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_Char_0;

			// Token: 0x04004E9A RID: 20122
			private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Char_0;

			// Token: 0x04004E9B RID: 20123
			private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

			// Token: 0x04004E9C RID: 20124
			private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_String_0;

			// Token: 0x04004E9D RID: 20125
			private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_String_Object_Object_Object_0;

			// Token: 0x04004E9E RID: 20126
			private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_0;

			// Token: 0x04004E9F RID: 20127
			private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_0;

			// Token: 0x04004EA0 RID: 20128
			private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_Object_0;

			// Token: 0x04004EA1 RID: 20129
			private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_Object_Object_0;

			// Token: 0x04004EA2 RID: 20130
			private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_Object_Object_Object_0;

			// Token: 0x04004EA3 RID: 20131
			private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_Il2CppReferenceArray_1_Object_0;

			// Token: 0x04004EA4 RID: 20132
			private static readonly IntPtr NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_String_0;
		}

		// Token: 0x0200077A RID: 1914
		[ObfuscatedName("System.IO.TextWriter/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique : Object
		{
			// Token: 0x06005E67 RID: 24167 RVA: 0x00201D98 File Offset: 0x001FFF98
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextWriter.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005E68 RID: 24168 RVA: 0x00201DE4 File Offset: 0x001FFFE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368750, XrefRangeEnd = 1368772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteAsync_b__57_0(Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextWriter.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeMethodInfoPtr__WriteAsync_b__57_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005E69 RID: 24169 RVA: 0x00201E40 File Offset: 0x00200040
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique()
			{
				Il2CppClassPointerStore<TextWriter.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextWriter>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextWriter.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique>.NativeClassPtr);
				TextWriter.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextWriter.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique>.NativeClassPtr, "<>9");
				TextWriter.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeFieldInfoPtr___9__57_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextWriter.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique>.NativeClassPtr, "<>9__57_0");
				TextWriter.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique>.NativeClassPtr, 100675958);
				TextWriter.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeMethodInfoPtr__WriteAsync_b__57_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextWriter.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique>.NativeClassPtr, 100675959);
			}

			// Token: 0x06005E6A RID: 24170 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170017F1 RID: 6129
			// (get) Token: 0x06005E6B RID: 24171 RVA: 0x00201EBC File Offset: 0x002000BC
			// (set) Token: 0x06005E6C RID: 24172 RVA: 0x00201EE7 File Offset: 0x002000E7
			public unsafe static TextWriter.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TextWriter.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextWriter.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TextWriter.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170017F2 RID: 6130
			// (get) Token: 0x06005E6D RID: 24173 RVA: 0x00201EFC File Offset: 0x002000FC
			// (set) Token: 0x06005E6E RID: 24174 RVA: 0x00201F27 File Offset: 0x00200127
			public unsafe static Action<Object> __9__57_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TextWriter.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeFieldInfoPtr___9__57_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TextWriter.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeFieldInfoPtr___9__57_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04004EA5 RID: 20133
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04004EA6 RID: 20134
			private static readonly IntPtr NativeFieldInfoPtr___9__57_0;

			// Token: 0x04004EA7 RID: 20135
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04004EA8 RID: 20136
			private static readonly IntPtr NativeMethodInfoPtr__WriteAsync_b__57_0_Internal_Void_Object_0;
		}
	}
}
