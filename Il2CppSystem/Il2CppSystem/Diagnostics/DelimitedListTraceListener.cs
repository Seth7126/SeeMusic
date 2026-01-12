using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.IO;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000102 RID: 258
	public class DelimitedListTraceListener : TextWriterTraceListener
	{
		// Token: 0x06000DC2 RID: 3522 RVA: 0x00046C20 File Offset: 0x00044E20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577820, XrefRangeEnd = 577844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DelimitedListTraceListener(Stream stream)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelimitedListTraceListener.NativeMethodInfoPtr__ctor_Public_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x00046C84 File Offset: 0x00044E84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577844, XrefRangeEnd = 577866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DelimitedListTraceListener(Stream stream, string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelimitedListTraceListener.NativeMethodInfoPtr__ctor_Public_Void_Stream_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x00046D00 File Offset: 0x00044F00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577866, XrefRangeEnd = 577885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DelimitedListTraceListener(TextWriter writer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelimitedListTraceListener.NativeMethodInfoPtr__ctor_Public_Void_TextWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x00046D64 File Offset: 0x00044F64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577885, XrefRangeEnd = 577902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DelimitedListTraceListener(TextWriter writer, string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelimitedListTraceListener.NativeMethodInfoPtr__ctor_Public_Void_TextWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x00046DE0 File Offset: 0x00044FE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577902, XrefRangeEnd = 577912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DelimitedListTraceListener(string fileName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelimitedListTraceListener.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x00046E44 File Offset: 0x00045044
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577912, XrefRangeEnd = 577922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DelimitedListTraceListener(string fileName, string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelimitedListTraceListener.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x00046EC0 File Offset: 0x000450C0
		// (set) Token: 0x06000DC9 RID: 3529 RVA: 0x00046F0C File Offset: 0x0004510C
		public unsafe string Delimiter
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 577932, RefRangeEnd = 577949, XrefRangeStart = 577922, XrefRangeEnd = 577932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelimitedListTraceListener.NativeMethodInfoPtr_get_Delimiter_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577949, XrefRangeEnd = 577961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelimitedListTraceListener.NativeMethodInfoPtr_set_Delimiter_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x00046F68 File Offset: 0x00045168
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577961, XrefRangeEnd = 577969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppStringArray GetSupportedAttributes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DelimitedListTraceListener.NativeMethodInfoPtr_GetSupportedAttributes_FamOrAssem_Virtual_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x00046FCC File Offset: 0x000451CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577969, XrefRangeEnd = 577979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string format, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventCache);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DelimitedListTraceListener.NativeMethodInfoPtr_TraceEvent_Public_Virtual_Void_TraceEventCache_String_TraceEventType_Int32_String_Il2CppReferenceArray_1_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x000470B4 File Offset: 0x000452B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577979, XrefRangeEnd = 577984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventCache);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DelimitedListTraceListener.NativeMethodInfoPtr_TraceEvent_Public_Virtual_Void_TraceEventCache_String_TraceEventType_Int32_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x00047170 File Offset: 0x00045370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577984, XrefRangeEnd = 577989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void TraceData(TraceEventCache eventCache, string source, TraceEventType eventType, int id, Object data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventCache);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DelimitedListTraceListener.NativeMethodInfoPtr_TraceData_Public_Virtual_Void_TraceEventCache_String_TraceEventType_Int32_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x0004722C File Offset: 0x0004542C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577989, XrefRangeEnd = 577995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void TraceData(TraceEventCache eventCache, string source, TraceEventType eventType, int id, Il2CppReferenceArray<Object> data = null)
		{
			if (data == null)
			{
				data = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventCache);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DelimitedListTraceListener.NativeMethodInfoPtr_TraceData_Public_Virtual_Void_TraceEventCache_String_TraceEventType_Int32_Il2CppReferenceArray_1_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x000472FC File Offset: 0x000454FC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 578007, RefRangeEnd = 578011, XrefRangeStart = 577995, XrefRangeEnd = 578007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void WriteHeader(string source, TraceEventType eventType, int id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelimitedListTraceListener.NativeMethodInfoPtr_WriteHeader_Private_Void_String_TraceEventType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x0004737C File Offset: 0x0004557C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 578079, RefRangeEnd = 578083, XrefRangeStart = 578011, XrefRangeEnd = 578079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void WriteFooter(TraceEventCache eventCache)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventCache);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelimitedListTraceListener.NativeMethodInfoPtr_WriteFooter_Private_Void_TraceEventCache_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x000473D8 File Offset: 0x000455D8
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 578099, RefRangeEnd = 578107, XrefRangeStart = 578083, XrefRangeEnd = 578099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteEscaped(string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelimitedListTraceListener.NativeMethodInfoPtr_WriteEscaped_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x00047434 File Offset: 0x00045634
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 578142, RefRangeEnd = 578143, XrefRangeStart = 578107, XrefRangeEnd = 578142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteStackEscaped(Stack stack)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stack);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelimitedListTraceListener.NativeMethodInfoPtr_WriteStackEscaped_Private_Void_Stack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x0004748D File Offset: 0x0004568D
		public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string format, params Object[] args)
		{
			this.TraceEvent(eventCache, source, eventType, id, format, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x000474B2 File Offset: 0x000456B2
		public override void TraceData(TraceEventCache eventCache, string source, TraceEventType eventType, int id, params Object[] data)
		{
			this.TraceData(eventCache, source, eventType, id, new Il2CppReferenceArray<Object>(data));
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x000474D4 File Offset: 0x000456D4
		// Note: this type is marked as 'beforefieldinit'.
		static DelimitedListTraceListener()
		{
			Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "DelimitedListTraceListener");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr);
			DelimitedListTraceListener.NativeFieldInfoPtr_delimiter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, "delimiter");
			DelimitedListTraceListener.NativeFieldInfoPtr_secondaryDelim = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, "secondaryDelim");
			DelimitedListTraceListener.NativeFieldInfoPtr_initializedDelim = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, "initializedDelim");
			DelimitedListTraceListener.NativeMethodInfoPtr__ctor_Public_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, 100664964);
			DelimitedListTraceListener.NativeMethodInfoPtr__ctor_Public_Void_Stream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, 100664965);
			DelimitedListTraceListener.NativeMethodInfoPtr__ctor_Public_Void_TextWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, 100664966);
			DelimitedListTraceListener.NativeMethodInfoPtr__ctor_Public_Void_TextWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, 100664967);
			DelimitedListTraceListener.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, 100664968);
			DelimitedListTraceListener.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, 100664969);
			DelimitedListTraceListener.NativeMethodInfoPtr_get_Delimiter_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, 100664970);
			DelimitedListTraceListener.NativeMethodInfoPtr_set_Delimiter_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, 100664971);
			DelimitedListTraceListener.NativeMethodInfoPtr_GetSupportedAttributes_FamOrAssem_Virtual_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, 100664972);
			DelimitedListTraceListener.NativeMethodInfoPtr_TraceEvent_Public_Virtual_Void_TraceEventCache_String_TraceEventType_Int32_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, 100664973);
			DelimitedListTraceListener.NativeMethodInfoPtr_TraceEvent_Public_Virtual_Void_TraceEventCache_String_TraceEventType_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, 100664974);
			DelimitedListTraceListener.NativeMethodInfoPtr_TraceData_Public_Virtual_Void_TraceEventCache_String_TraceEventType_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, 100664975);
			DelimitedListTraceListener.NativeMethodInfoPtr_TraceData_Public_Virtual_Void_TraceEventCache_String_TraceEventType_Int32_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, 100664976);
			DelimitedListTraceListener.NativeMethodInfoPtr_WriteHeader_Private_Void_String_TraceEventType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, 100664977);
			DelimitedListTraceListener.NativeMethodInfoPtr_WriteFooter_Private_Void_TraceEventCache_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, 100664978);
			DelimitedListTraceListener.NativeMethodInfoPtr_WriteEscaped_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, 100664979);
			DelimitedListTraceListener.NativeMethodInfoPtr_WriteStackEscaped_Private_Void_Stack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelimitedListTraceListener>.NativeClassPtr, 100664980);
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x00047694 File Offset: 0x00045894
		public DelimitedListTraceListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x000476A0 File Offset: 0x000458A0
		// (set) Token: 0x06000DD8 RID: 3544 RVA: 0x000476C9 File Offset: 0x000458C9
		public unsafe string delimiter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelimitedListTraceListener.NativeFieldInfoPtr_delimiter);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelimitedListTraceListener.NativeFieldInfoPtr_delimiter), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x000476F0 File Offset: 0x000458F0
		// (set) Token: 0x06000DDA RID: 3546 RVA: 0x00047719 File Offset: 0x00045919
		public unsafe string secondaryDelim
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelimitedListTraceListener.NativeFieldInfoPtr_secondaryDelim);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelimitedListTraceListener.NativeFieldInfoPtr_secondaryDelim), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000DDB RID: 3547 RVA: 0x00047740 File Offset: 0x00045940
		// (set) Token: 0x06000DDC RID: 3548 RVA: 0x00047768 File Offset: 0x00045968
		public unsafe bool initializedDelim
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelimitedListTraceListener.NativeFieldInfoPtr_initializedDelim);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelimitedListTraceListener.NativeFieldInfoPtr_initializedDelim)) = value;
			}
		}

		// Token: 0x04000AB7 RID: 2743
		private static readonly IntPtr NativeFieldInfoPtr_delimiter;

		// Token: 0x04000AB8 RID: 2744
		private static readonly IntPtr NativeFieldInfoPtr_secondaryDelim;

		// Token: 0x04000AB9 RID: 2745
		private static readonly IntPtr NativeFieldInfoPtr_initializedDelim;

		// Token: 0x04000ABA RID: 2746
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_0;

		// Token: 0x04000ABB RID: 2747
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_String_0;

		// Token: 0x04000ABC RID: 2748
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextWriter_0;

		// Token: 0x04000ABD RID: 2749
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextWriter_String_0;

		// Token: 0x04000ABE RID: 2750
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000ABF RID: 2751
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x04000AC0 RID: 2752
		private static readonly IntPtr NativeMethodInfoPtr_get_Delimiter_Public_get_String_0;

		// Token: 0x04000AC1 RID: 2753
		private static readonly IntPtr NativeMethodInfoPtr_set_Delimiter_Public_set_Void_String_0;

		// Token: 0x04000AC2 RID: 2754
		private static readonly IntPtr NativeMethodInfoPtr_GetSupportedAttributes_FamOrAssem_Virtual_Il2CppStringArray_0;

		// Token: 0x04000AC3 RID: 2755
		private static readonly IntPtr NativeMethodInfoPtr_TraceEvent_Public_Virtual_Void_TraceEventCache_String_TraceEventType_Int32_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000AC4 RID: 2756
		private static readonly IntPtr NativeMethodInfoPtr_TraceEvent_Public_Virtual_Void_TraceEventCache_String_TraceEventType_Int32_String_0;

		// Token: 0x04000AC5 RID: 2757
		private static readonly IntPtr NativeMethodInfoPtr_TraceData_Public_Virtual_Void_TraceEventCache_String_TraceEventType_Int32_Object_0;

		// Token: 0x04000AC6 RID: 2758
		private static readonly IntPtr NativeMethodInfoPtr_TraceData_Public_Virtual_Void_TraceEventCache_String_TraceEventType_Int32_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000AC7 RID: 2759
		private static readonly IntPtr NativeMethodInfoPtr_WriteHeader_Private_Void_String_TraceEventType_Int32_0;

		// Token: 0x04000AC8 RID: 2760
		private static readonly IntPtr NativeMethodInfoPtr_WriteFooter_Private_Void_TraceEventCache_0;

		// Token: 0x04000AC9 RID: 2761
		private static readonly IntPtr NativeMethodInfoPtr_WriteEscaped_Private_Void_String_0;

		// Token: 0x04000ACA RID: 2762
		private static readonly IntPtr NativeMethodInfoPtr_WriteStackEscaped_Private_Void_Stack_0;
	}
}
