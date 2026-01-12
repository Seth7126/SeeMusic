using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Parse.Common.Internal;

namespace Parse.Core.Internal
{
	// Token: 0x0200010E RID: 270
	public class ParseCommand : HttpRequest
	{
		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060009E1 RID: 2529 RVA: 0x0003413C File Offset: 0x0003233C
		// (set) Token: 0x060009E2 RID: 2530 RVA: 0x00034194 File Offset: 0x00032394
		public unsafe IDictionary<string, Object> DataObject
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCommand.NativeMethodInfoPtr_get_DataObject_Public_get_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCommand.NativeMethodInfoPtr_set_DataObject_Private_set_Void_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x060009E3 RID: 2531 RVA: 0x000341F0 File Offset: 0x000323F0
		// (set) Token: 0x060009E4 RID: 2532 RVA: 0x00034254 File Offset: 0x00032454
		public unsafe override Stream Data
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024232, XrefRangeEnd = 1024243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseCommand.NativeMethodInfoPtr_get_Data_Public_Virtual_get_Stream_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseCommand.NativeMethodInfoPtr_set_Data_Public_Virtual_set_Void_Stream_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x000342B8 File Offset: 0x000324B8
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1024247, RefRangeEnd = 1024260, XrefRangeStart = 1024243, XrefRangeEnd = 1024247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseCommand(string relativeUri, string method, string sessionToken = null, IList<KeyValuePair<string, string>> headers = null, IDictionary<string, Object> data = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCommand>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(relativeUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(method);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(headers);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCommand.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_IList_1_KeyValuePair_2_String_String_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0003437C File Offset: 0x0003257C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1024305, RefRangeEnd = 1024315, XrefRangeStart = 1024260, XrefRangeEnd = 1024305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseCommand(string relativeUri, string method, string sessionToken = null, IList<KeyValuePair<string, string>> headers = null, Stream stream = null, string contentType = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCommand>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(relativeUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(method);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(headers);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stream);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(contentType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCommand.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_IList_1_KeyValuePair_2_String_String_Stream_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x00034458 File Offset: 0x00032658
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024315, XrefRangeEnd = 1024327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseCommand(ParseCommand other)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCommand>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCommand.NativeMethodInfoPtr__ctor_Public_Void_ParseCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x000344BC File Offset: 0x000326BC
		// Note: this type is marked as 'beforefieldinit'.
		static ParseCommand()
		{
			Il2CppClassPointerStore<ParseCommand>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseCommand");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCommand>.NativeClassPtr);
			ParseCommand.NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCommand>.NativeClassPtr, "<DataObject>k__BackingField");
			ParseCommand.NativeMethodInfoPtr_get_DataObject_Public_get_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCommand>.NativeClassPtr, 100664481);
			ParseCommand.NativeMethodInfoPtr_set_DataObject_Private_set_Void_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCommand>.NativeClassPtr, 100664482);
			ParseCommand.NativeMethodInfoPtr_get_Data_Public_Virtual_get_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCommand>.NativeClassPtr, 100664483);
			ParseCommand.NativeMethodInfoPtr_set_Data_Public_Virtual_set_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCommand>.NativeClassPtr, 100664484);
			ParseCommand.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_IList_1_KeyValuePair_2_String_String_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCommand>.NativeClassPtr, 100664485);
			ParseCommand.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_IList_1_KeyValuePair_2_String_String_Stream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCommand>.NativeClassPtr, 100664486);
			ParseCommand.NativeMethodInfoPtr__ctor_Public_Void_ParseCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCommand>.NativeClassPtr, 100664487);
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x0003458C File Offset: 0x0003278C
		public ParseCommand(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060009EA RID: 2538 RVA: 0x00034598 File Offset: 0x00032798
		// (set) Token: 0x060009EB RID: 2539 RVA: 0x000345CC File Offset: 0x000327CC
		public unsafe IDictionary<string, Object> field_Private_IDictionary_2_String_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCommand.NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCommand.NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006C1 RID: 1729
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0;

		// Token: 0x040006C2 RID: 1730
		private static readonly IntPtr NativeMethodInfoPtr_get_DataObject_Public_get_IDictionary_2_String_Object_0;

		// Token: 0x040006C3 RID: 1731
		private static readonly IntPtr NativeMethodInfoPtr_set_DataObject_Private_set_Void_IDictionary_2_String_Object_0;

		// Token: 0x040006C4 RID: 1732
		private static readonly IntPtr NativeMethodInfoPtr_get_Data_Public_Virtual_get_Stream_0;

		// Token: 0x040006C5 RID: 1733
		private static readonly IntPtr NativeMethodInfoPtr_set_Data_Public_Virtual_set_Void_Stream_0;

		// Token: 0x040006C6 RID: 1734
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_IList_1_KeyValuePair_2_String_String_IDictionary_2_String_Object_0;

		// Token: 0x040006C7 RID: 1735
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_IList_1_KeyValuePair_2_String_String_Stream_String_0;

		// Token: 0x040006C8 RID: 1736
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ParseCommand_0;
	}
}
