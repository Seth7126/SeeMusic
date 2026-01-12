using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Text;

namespace UnityEngine
{
	// Token: 0x02000003 RID: 3
	public class WWWForm : Object
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000022DC File Offset: 0x000004DC
		public unsafe static Encoding DefaultEncoding
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163708, XrefRangeEnd = 1163709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WWWForm.NativeMethodInfoPtr_get_DefaultEncoding_Internal_Static_get_Encoding_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002324 File Offset: 0x00000524
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1163739, RefRangeEnd = 1163740, XrefRangeStart = 1163709, XrefRangeEnd = 1163739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WWWForm()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WWWForm>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WWWForm.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002370 File Offset: 0x00000570
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1163809, RefRangeEnd = 1163811, XrefRangeStart = 1163740, XrefRangeEnd = 1163809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddField(string fieldName, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fieldName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WWWForm.NativeMethodInfoPtr_AddField_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000023E4 File Offset: 0x000005E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163811, XrefRangeEnd = 1163829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddField(string fieldName, string value, Encoding e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fieldName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WWWForm.NativeMethodInfoPtr_AddField_Public_Void_String_String_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002470 File Offset: 0x00000670
		public unsafe Dictionary<string, string> headers
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163829, XrefRangeEnd = 1163849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WWWForm.NativeMethodInfoPtr_get_headers_Public_get_Dictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr3) : null;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000024C8 File Offset: 0x000006C8
		public unsafe Il2CppStructArray<byte> data
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1164003, RefRangeEnd = 1164004, XrefRangeStart = 1163849, XrefRangeEnd = 1164003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WWWForm.NativeMethodInfoPtr_get_data_Public_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002520 File Offset: 0x00000720
		// Note: this type is marked as 'beforefieldinit'.
		static WWWForm()
		{
			Il2CppClassPointerStore<WWWForm>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UnityWebRequestModule.dll", "UnityEngine", "WWWForm");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WWWForm>.NativeClassPtr);
			WWWForm.NativeFieldInfoPtr_formData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, "formData");
			WWWForm.NativeFieldInfoPtr_fieldNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, "fieldNames");
			WWWForm.NativeFieldInfoPtr_fileNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, "fileNames");
			WWWForm.NativeFieldInfoPtr_types = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, "types");
			WWWForm.NativeFieldInfoPtr_boundary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, "boundary");
			WWWForm.NativeFieldInfoPtr_containsFiles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, "containsFiles");
			WWWForm.NativeFieldInfoPtr_dDash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, "dDash");
			WWWForm.NativeFieldInfoPtr_crlf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, "crlf");
			WWWForm.NativeFieldInfoPtr_contentTypeHeader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, "contentTypeHeader");
			WWWForm.NativeFieldInfoPtr_dispositionHeader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, "dispositionHeader");
			WWWForm.NativeFieldInfoPtr_endQuote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, "endQuote");
			WWWForm.NativeFieldInfoPtr_fileNameField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, "fileNameField");
			WWWForm.NativeFieldInfoPtr_ampersand = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, "ampersand");
			WWWForm.NativeFieldInfoPtr_equal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, "equal");
			WWWForm.NativeMethodInfoPtr_get_DefaultEncoding_Internal_Static_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, 100663302);
			WWWForm.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, 100663303);
			WWWForm.NativeMethodInfoPtr_AddField_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, 100663304);
			WWWForm.NativeMethodInfoPtr_AddField_Public_Void_String_String_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, 100663305);
			WWWForm.NativeMethodInfoPtr_get_headers_Public_get_Dictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, 100663306);
			WWWForm.NativeMethodInfoPtr_get_data_Public_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WWWForm>.NativeClassPtr, 100663307);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002290 File Offset: 0x00000490
		public WWWForm(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000026E0 File Offset: 0x000008E0
		// (set) Token: 0x06000012 RID: 18 RVA: 0x00002714 File Offset: 0x00000914
		public unsafe List<Il2CppStructArray<byte>> formData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WWWForm.NativeFieldInfoPtr_formData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Il2CppStructArray<byte>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WWWForm.NativeFieldInfoPtr_formData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000013 RID: 19 RVA: 0x0000273C File Offset: 0x0000093C
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00002770 File Offset: 0x00000970
		public unsafe List<string> fieldNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WWWForm.NativeFieldInfoPtr_fieldNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WWWForm.NativeFieldInfoPtr_fieldNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002798 File Offset: 0x00000998
		// (set) Token: 0x06000016 RID: 22 RVA: 0x000027CC File Offset: 0x000009CC
		public unsafe List<string> fileNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WWWForm.NativeFieldInfoPtr_fileNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WWWForm.NativeFieldInfoPtr_fileNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000017 RID: 23 RVA: 0x000027F4 File Offset: 0x000009F4
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00002828 File Offset: 0x00000A28
		public unsafe List<string> types
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WWWForm.NativeFieldInfoPtr_types);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WWWForm.NativeFieldInfoPtr_types), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002850 File Offset: 0x00000A50
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00002884 File Offset: 0x00000A84
		public unsafe Il2CppStructArray<byte> boundary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WWWForm.NativeFieldInfoPtr_boundary);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WWWForm.NativeFieldInfoPtr_boundary), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000028AC File Offset: 0x00000AAC
		// (set) Token: 0x0600001C RID: 28 RVA: 0x000028D4 File Offset: 0x00000AD4
		public unsafe bool containsFiles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WWWForm.NativeFieldInfoPtr_containsFiles);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WWWForm.NativeFieldInfoPtr_containsFiles)) = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001D RID: 29 RVA: 0x000028F8 File Offset: 0x00000AF8
		// (set) Token: 0x0600001E RID: 30 RVA: 0x00002923 File Offset: 0x00000B23
		public unsafe static Il2CppStructArray<byte> dDash
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WWWForm.NativeFieldInfoPtr_dDash, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WWWForm.NativeFieldInfoPtr_dDash, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002938 File Offset: 0x00000B38
		// (set) Token: 0x06000020 RID: 32 RVA: 0x00002963 File Offset: 0x00000B63
		public unsafe static Il2CppStructArray<byte> crlf
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WWWForm.NativeFieldInfoPtr_crlf, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WWWForm.NativeFieldInfoPtr_crlf, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002978 File Offset: 0x00000B78
		// (set) Token: 0x06000022 RID: 34 RVA: 0x000029A3 File Offset: 0x00000BA3
		public unsafe static Il2CppStructArray<byte> contentTypeHeader
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WWWForm.NativeFieldInfoPtr_contentTypeHeader, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WWWForm.NativeFieldInfoPtr_contentTypeHeader, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000023 RID: 35 RVA: 0x000029B8 File Offset: 0x00000BB8
		// (set) Token: 0x06000024 RID: 36 RVA: 0x000029E3 File Offset: 0x00000BE3
		public unsafe static Il2CppStructArray<byte> dispositionHeader
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WWWForm.NativeFieldInfoPtr_dispositionHeader, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WWWForm.NativeFieldInfoPtr_dispositionHeader, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000029F8 File Offset: 0x00000BF8
		// (set) Token: 0x06000026 RID: 38 RVA: 0x00002A23 File Offset: 0x00000C23
		public unsafe static Il2CppStructArray<byte> endQuote
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WWWForm.NativeFieldInfoPtr_endQuote, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WWWForm.NativeFieldInfoPtr_endQuote, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002A38 File Offset: 0x00000C38
		// (set) Token: 0x06000028 RID: 40 RVA: 0x00002A63 File Offset: 0x00000C63
		public unsafe static Il2CppStructArray<byte> fileNameField
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WWWForm.NativeFieldInfoPtr_fileNameField, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WWWForm.NativeFieldInfoPtr_fileNameField, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002A78 File Offset: 0x00000C78
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public unsafe static Il2CppStructArray<byte> ampersand
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WWWForm.NativeFieldInfoPtr_ampersand, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WWWForm.NativeFieldInfoPtr_ampersand, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002AB8 File Offset: 0x00000CB8
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002AE3 File Offset: 0x00000CE3
		public unsafe static Il2CppStructArray<byte> equal
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WWWForm.NativeFieldInfoPtr_equal, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WWWForm.NativeFieldInfoPtr_equal, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002AF8 File Offset: 0x00000CF8
		public void AddField(string fieldName, int i)
		{
			this.AddField(fieldName, i.ToString());
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002B0A File Offset: 0x00000D0A
		public void AddBinaryData(string fieldName, Il2CppStructArray<byte> contents)
		{
			this.AddBinaryData(fieldName, contents, null, null);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002B18 File Offset: 0x00000D18
		public void AddBinaryData(string fieldName, Il2CppStructArray<byte> contents, string fileName)
		{
			this.AddBinaryData(fieldName, contents, fileName, null);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002B26 File Offset: 0x00000D26
		public void AddBinaryData(string fieldName, Il2CppStructArray<byte> contents, string fileName, string mimeType)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr_formData;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeFieldInfoPtr_fieldNames;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeFieldInfoPtr_fileNames;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeFieldInfoPtr_types;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeFieldInfoPtr_boundary;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeFieldInfoPtr_containsFiles;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeFieldInfoPtr_dDash;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeFieldInfoPtr_crlf;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeFieldInfoPtr_contentTypeHeader;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeFieldInfoPtr_dispositionHeader;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeFieldInfoPtr_endQuote;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeFieldInfoPtr_fileNameField;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeFieldInfoPtr_ampersand;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeFieldInfoPtr_equal;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultEncoding_Internal_Static_get_Encoding_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_AddField_Public_Void_String_String_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_AddField_Public_Void_String_String_Encoding_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_get_headers_Public_get_Dictionary_2_String_String_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_get_data_Public_get_Il2CppStructArray_1_Byte_0;
	}
}
