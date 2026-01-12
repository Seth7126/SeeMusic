using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;
using Parse.Common.Internal;
using Parse.Core.Internal;

namespace Parse
{
	// Token: 0x02000034 RID: 52
	public class ParseFile : Object
	{
		// Token: 0x06000197 RID: 407 RVA: 0x0000A684 File Offset: 0x00008884
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1009406, RefRangeEnd = 1009407, XrefRangeStart = 1009391, XrefRangeEnd = 1009406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseFile(string name, Uri uri, string mimeType = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseFile>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uri);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mimeType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFile.NativeMethodInfoPtr__ctor_Internal_Void_String_Uri_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000A718 File Offset: 0x00008918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009407, XrefRangeEnd = 1009426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseFile(string name, Il2CppStructArray<byte> data, string mimeType = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseFile>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mimeType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFile.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStructArray_1_Byte_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000A7AC File Offset: 0x000089AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009426, XrefRangeEnd = 1009441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseFile(string name, Stream data, string mimeType = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseFile>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mimeType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFile.NativeMethodInfoPtr__ctor_Public_Void_String_Stream_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600019A RID: 410 RVA: 0x0000A840 File Offset: 0x00008A40
		public unsafe bool IsDirty
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009441, XrefRangeEnd = 1009446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFile.NativeMethodInfoPtr_get_IsDirty_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600019B RID: 411 RVA: 0x0000A890 File Offset: 0x00008A90
		public unsafe string Name
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 531949, RefRangeEnd = 531952, XrefRangeStart = 531949, XrefRangeEnd = 531952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFile.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600019C RID: 412 RVA: 0x0000A8DC File Offset: 0x00008ADC
		public unsafe string MimeType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFile.NativeMethodInfoPtr_get_MimeType_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600019D RID: 413 RVA: 0x0000A928 File Offset: 0x00008B28
		public unsafe Uri Url
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009446, XrefRangeEnd = 1009448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFile.NativeMethodInfoPtr_get_Url_Public_get_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600019E RID: 414 RVA: 0x0000A980 File Offset: 0x00008B80
		public unsafe static IParseFileController FileController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009448, XrefRangeEnd = 1009456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFile.NativeMethodInfoPtr_get_FileController_Internal_Static_get_IParseFileController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseFileController>(intPtr3) : null;
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000A9C8 File Offset: 0x00008BC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009456, XrefRangeEnd = 1009483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDictionary<string, Object> Parse_Common_Internal_IJsonConvertible_ToJSON()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFile.NativeMethodInfoPtr_Parse_Common_Internal_IJsonConvertible_ToJSON_Private_Virtual_Final_New_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000AA20 File Offset: 0x00008C20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009483, XrefRangeEnd = 1009488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task SaveAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFile.NativeMethodInfoPtr_SaveAsync_Public_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000AA78 File Offset: 0x00008C78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009488, XrefRangeEnd = 1009489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task SaveAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFile.NativeMethodInfoPtr_SaveAsync_Public_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000AAEC File Offset: 0x00008CEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009489, XrefRangeEnd = 1009494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task SaveAsync(IProgress<ParseUploadProgressEventArgs> progress)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(progress);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFile.NativeMethodInfoPtr_SaveAsync_Public_Task_IProgress_1_ParseUploadProgressEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000AB5C File Offset: 0x00008D5C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1009520, RefRangeEnd = 1009524, XrefRangeStart = 1009494, XrefRangeEnd = 1009520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task SaveAsync(IProgress<ParseUploadProgressEventArgs> progress, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(progress);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFile.NativeMethodInfoPtr_SaveAsync_Public_Task_IProgress_1_ParseUploadProgressEventArgs_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000ABE8 File Offset: 0x00008DE8
		// Note: this type is marked as 'beforefieldinit'.
		static ParseFile()
		{
			Il2CppClassPointerStore<ParseFile>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseFile");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseFile>.NativeClassPtr);
			ParseFile.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseFile>.NativeClassPtr, "state");
			ParseFile.NativeFieldInfoPtr_dataStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseFile>.NativeClassPtr, "dataStream");
			ParseFile.NativeFieldInfoPtr_taskQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseFile>.NativeClassPtr, "taskQueue");
			ParseFile.NativeMethodInfoPtr__ctor_Internal_Void_String_Uri_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFile>.NativeClassPtr, 100663494);
			ParseFile.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFile>.NativeClassPtr, 100663495);
			ParseFile.NativeMethodInfoPtr__ctor_Public_Void_String_Stream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFile>.NativeClassPtr, 100663496);
			ParseFile.NativeMethodInfoPtr_get_IsDirty_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFile>.NativeClassPtr, 100663497);
			ParseFile.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFile>.NativeClassPtr, 100663498);
			ParseFile.NativeMethodInfoPtr_get_MimeType_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFile>.NativeClassPtr, 100663499);
			ParseFile.NativeMethodInfoPtr_get_Url_Public_get_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFile>.NativeClassPtr, 100663500);
			ParseFile.NativeMethodInfoPtr_get_FileController_Internal_Static_get_IParseFileController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFile>.NativeClassPtr, 100663501);
			ParseFile.NativeMethodInfoPtr_Parse_Common_Internal_IJsonConvertible_ToJSON_Private_Virtual_Final_New_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFile>.NativeClassPtr, 100663502);
			ParseFile.NativeMethodInfoPtr_SaveAsync_Public_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFile>.NativeClassPtr, 100663503);
			ParseFile.NativeMethodInfoPtr_SaveAsync_Public_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFile>.NativeClassPtr, 100663504);
			ParseFile.NativeMethodInfoPtr_SaveAsync_Public_Task_IProgress_1_ParseUploadProgressEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFile>.NativeClassPtr, 100663505);
			ParseFile.NativeMethodInfoPtr_SaveAsync_Public_Task_IProgress_1_ParseUploadProgressEventArgs_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFile>.NativeClassPtr, 100663506);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00002409 File Offset: 0x00000609
		public ParseFile(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x0000AD58 File Offset: 0x00008F58
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x0000AD8C File Offset: 0x00008F8C
		public unsafe FileState state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFile.NativeFieldInfoPtr_state);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFile.NativeFieldInfoPtr_state), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x0000ADB4 File Offset: 0x00008FB4
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x0000ADE8 File Offset: 0x00008FE8
		public unsafe Stream dataStream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFile.NativeFieldInfoPtr_dataStream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFile.NativeFieldInfoPtr_dataStream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001AA RID: 426 RVA: 0x0000AE10 File Offset: 0x00009010
		// (set) Token: 0x060001AB RID: 427 RVA: 0x0000AE44 File Offset: 0x00009044
		public unsafe TaskQueue taskQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFile.NativeFieldInfoPtr_taskQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskQueue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFile.NativeFieldInfoPtr_taskQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x0400013E RID: 318
		private static readonly IntPtr NativeFieldInfoPtr_dataStream;

		// Token: 0x0400013F RID: 319
		private static readonly IntPtr NativeFieldInfoPtr_taskQueue;

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Uri_String_0;

		// Token: 0x04000141 RID: 321
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Stream_String_0;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDirty_Public_get_Boolean_0;

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeMethodInfoPtr_get_MimeType_Public_get_String_0;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeMethodInfoPtr_get_Url_Public_get_Uri_0;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeMethodInfoPtr_get_FileController_Internal_Static_get_IParseFileController_0;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Common_Internal_IJsonConvertible_ToJSON_Private_Virtual_Final_New_IDictionary_2_String_Object_0;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeMethodInfoPtr_SaveAsync_Public_Task_0;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeMethodInfoPtr_SaveAsync_Public_Task_CancellationToken_0;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeMethodInfoPtr_SaveAsync_Public_Task_IProgress_1_ParseUploadProgressEventArgs_0;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeMethodInfoPtr_SaveAsync_Public_Task_IProgress_1_ParseUploadProgressEventArgs_CancellationToken_0;

		// Token: 0x02000035 RID: 53
		[ObfuscatedName("Parse.ParseFile/<>c__DisplayClass20_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique : Object
		{
			// Token: 0x060001AC RID: 428 RVA: 0x0000AE6C File Offset: 0x0000906C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001AD RID: 429 RVA: 0x0000AEB8 File Offset: 0x000090B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009372, XrefRangeEnd = 1009386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<FileState> _SaveAsync_b__0(Task toAwait)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique.NativeMethodInfoPtr__SaveAsync_b__0_Internal_Task_1_FileState_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<FileState>>(intPtr3) : null;
				}
			}

			// Token: 0x060001AE RID: 430 RVA: 0x0000AF28 File Offset: 0x00009128
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009386, XrefRangeEnd = 1009391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SaveAsync_b__1(Task<FileState> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique.NativeMethodInfoPtr__SaveAsync_b__1_Internal_Void_Task_1_FileState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001AF RID: 431 RVA: 0x0000AF84 File Offset: 0x00009184
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique()
			{
				Il2CppClassPointerStore<ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseFile>.NativeClassPtr, "<>c__DisplayClass20_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique>.NativeClassPtr);
				ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique.NativeFieldInfoPtr_field_Public_ParseFile_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique>.NativeClassPtr, "<>4__this");
				ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique.NativeFieldInfoPtr_progress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique>.NativeClassPtr, "progress");
				ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique>.NativeClassPtr, "cancellationToken");
				ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique>.NativeClassPtr, 100663507);
				ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique.NativeMethodInfoPtr__SaveAsync_b__0_Internal_Task_1_FileState_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique>.NativeClassPtr, 100663508);
				ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique.NativeMethodInfoPtr__SaveAsync_b__1_Internal_Void_Task_1_FileState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique>.NativeClassPtr, 100663509);
			}

			// Token: 0x060001B0 RID: 432 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700007F RID: 127
			// (get) Token: 0x060001B1 RID: 433 RVA: 0x0000B028 File Offset: 0x00009228
			// (set) Token: 0x060001B2 RID: 434 RVA: 0x0000B05C File Offset: 0x0000925C
			public unsafe ParseFile field_Public_ParseFile_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique.NativeFieldInfoPtr_field_Public_ParseFile_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseFile>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique.NativeFieldInfoPtr_field_Public_ParseFile_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000080 RID: 128
			// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000B084 File Offset: 0x00009284
			// (set) Token: 0x060001B4 RID: 436 RVA: 0x0000B0B8 File Offset: 0x000092B8
			public unsafe IProgress<ParseUploadProgressEventArgs> progress
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique.NativeFieldInfoPtr_progress);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IProgress<ParseUploadProgressEventArgs>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique.NativeFieldInfoPtr_progress), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000081 RID: 129
			// (get) Token: 0x060001B5 RID: 437 RVA: 0x0000B0E0 File Offset: 0x000092E0
			// (set) Token: 0x060001B6 RID: 438 RVA: 0x0000B112 File Offset: 0x00009312
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseFile.ObjectCompilerGeneratedNPrivateSealedPaIP1prPaCacaUnique.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400014D RID: 333
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseFile_0;

			// Token: 0x0400014E RID: 334
			private static readonly IntPtr NativeFieldInfoPtr_progress;

			// Token: 0x0400014F RID: 335
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04000150 RID: 336
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000151 RID: 337
			private static readonly IntPtr NativeMethodInfoPtr__SaveAsync_b__0_Internal_Task_1_FileState_Task_0;

			// Token: 0x04000152 RID: 338
			private static readonly IntPtr NativeMethodInfoPtr__SaveAsync_b__1_Internal_Void_Task_1_FileState_0;
		}
	}
}
