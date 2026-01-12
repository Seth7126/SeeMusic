using System;
using System.Reflection;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Specialized;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Net
{
	// Token: 0x020001AB RID: 427
	[DefaultMember("Item")]
	[Serializable]
	public class WebHeaderCollection : NameValueCollection
	{
		// Token: 0x0600185F RID: 6239 RVA: 0x0007D790 File Offset: 0x0007B990
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 592266, RefRangeEnd = 592282, XrefRangeStart = 592259, XrefRangeEnd = 592266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NormalizeCommonHeaders()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebHeaderCollection.NativeMethodInfoPtr_NormalizeCommonHeaders_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06001860 RID: 6240 RVA: 0x0007D7D4 File Offset: 0x0007B9D4
		public unsafe NameValueCollection InnerCollection
		{
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 592291, RefRangeEnd = 592306, XrefRangeStart = 592282, XrefRangeEnd = 592291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebHeaderCollection.NativeMethodInfoPtr_get_InnerCollection_Private_get_NameValueCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NameValueCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x0007D82C File Offset: 0x0007BA2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 592312, RefRangeEnd = 592313, XrefRangeStart = 592306, XrefRangeEnd = 592312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AllowMultiValues(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebHeaderCollection.NativeMethodInfoPtr_AllowMultiValues_Internal_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06001862 RID: 6242 RVA: 0x0007D884 File Offset: 0x0007BA84
		public unsafe bool AllowHttpRequestHeader
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebHeaderCollection.NativeMethodInfoPtr_get_AllowHttpRequestHeader_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x0007D8D4 File Offset: 0x0007BAD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 592325, RefRangeEnd = 592327, XrefRangeStart = 592313, XrefRangeEnd = 592325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(HttpRequestHeader header)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref header;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebHeaderCollection.NativeMethodInfoPtr_Remove_Public_Void_HttpRequestHeader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x0007D928 File Offset: 0x0007BB28
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 592331, RefRangeEnd = 592337, XrefRangeStart = 592327, XrefRangeEnd = 592331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddInternal(string name, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebHeaderCollection.NativeMethodInfoPtr_AddInternal_Internal_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x0007D99C File Offset: 0x0007BB9C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 592341, RefRangeEnd = 592346, XrefRangeStart = 592337, XrefRangeEnd = 592341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeInternal(string name, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebHeaderCollection.NativeMethodInfoPtr_ChangeInternal_Internal_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x0007DA10 File Offset: 0x0007BC10
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 592348, RefRangeEnd = 592364, XrefRangeStart = 592346, XrefRangeEnd = 592348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveInternal(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebHeaderCollection.NativeMethodInfoPtr_RemoveInternal_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x0007DA6C File Offset: 0x0007BC6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 592372, RefRangeEnd = 592374, XrefRangeStart = 592364, XrefRangeEnd = 592372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckUpdate(string name, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebHeaderCollection.NativeMethodInfoPtr_CheckUpdate_Internal_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001868 RID: 6248 RVA: 0x0007DAE0 File Offset: 0x0007BCE0
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 592395, RefRangeEnd = 592406, XrefRangeStart = 592374, XrefRangeEnd = 592395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CheckBadChars(string name, bool isHeaderValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isHeaderValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebHeaderCollection.NativeMethodInfoPtr_CheckBadChars_Internal_Static_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x0007DB48 File Offset: 0x0007BD48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592406, XrefRangeEnd = 592409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ContainsNonAsciiChars(string token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(token);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebHeaderCollection.NativeMethodInfoPtr_ContainsNonAsciiChars_Internal_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x0007DBA0 File Offset: 0x0007BDA0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 592419, RefRangeEnd = 592423, XrefRangeStart = 592409, XrefRangeEnd = 592419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowOnRestrictedHeader(string headerName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(headerName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebHeaderCollection.NativeMethodInfoPtr_ThrowOnRestrictedHeader_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x0007DBFC File Offset: 0x0007BDFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592423, XrefRangeEnd = 592449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Add(string name, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebHeaderCollection.NativeMethodInfoPtr_Add_Public_Virtual_Void_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x0007DC78 File Offset: 0x0007BE78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 592497, RefRangeEnd = 592498, XrefRangeStart = 592449, XrefRangeEnd = 592497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(string header)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(header);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebHeaderCollection.NativeMethodInfoPtr_Add_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x0007DCD4 File Offset: 0x0007BED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592498, XrefRangeEnd = 592534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Set(string name, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebHeaderCollection.NativeMethodInfoPtr_Set_Public_Virtual_Void_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600186E RID: 6254 RVA: 0x0007DD50 File Offset: 0x0007BF50
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 592569, RefRangeEnd = 592574, XrefRangeStart = 592534, XrefRangeEnd = 592569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetInternal(string name, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebHeaderCollection.NativeMethodInfoPtr_SetInternal_Internal_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600186F RID: 6255 RVA: 0x0007DDC4 File Offset: 0x0007BFC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592574, XrefRangeEnd = 592584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Remove(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebHeaderCollection.NativeMethodInfoPtr_Remove_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x0007DE28 File Offset: 0x0007C028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592584, XrefRangeEnd = 592598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppStringArray GetValues(string header)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(header);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebHeaderCollection.NativeMethodInfoPtr_GetValues_Public_Virtual_Il2CppStringArray_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06001871 RID: 6257 RVA: 0x0007DEA0 File Offset: 0x0007C0A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592598, XrefRangeEnd = 592778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebHeaderCollection.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001872 RID: 6258 RVA: 0x0007DEF8 File Offset: 0x0007C0F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 592803, RefRangeEnd = 592804, XrefRangeStart = 592778, XrefRangeEnd = 592803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetAsString(NameValueCollection cc, bool winInetCompat, bool forTrace)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref winInetCompat;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forTrace;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebHeaderCollection.NativeMethodInfoPtr_GetAsString_Internal_Static_String_NameValueCollection_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001873 RID: 6259 RVA: 0x0007DF74 File Offset: 0x0007C174
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 592809, RefRangeEnd = 592813, XrefRangeStart = 592804, XrefRangeEnd = 592809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebHeaderCollection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebHeaderCollection.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001874 RID: 6260 RVA: 0x0007DFC0 File Offset: 0x0007C1C0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 592826, RefRangeEnd = 592831, XrefRangeStart = 592813, XrefRangeEnd = 592826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebHeaderCollection(WebHeaderCollectionType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebHeaderCollection.NativeMethodInfoPtr__ctor_Internal_Void_WebHeaderCollectionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001875 RID: 6261 RVA: 0x0007E020 File Offset: 0x0007C220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592831, XrefRangeEnd = 592855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebHeaderCollection(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(streamingContext));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebHeaderCollection.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001876 RID: 6262 RVA: 0x0007E0A0 File Offset: 0x0007C2A0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDeserialization(Object sender)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebHeaderCollection.NativeMethodInfoPtr_OnDeserialization_Public_Virtual_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x0007E104 File Offset: 0x0007C304
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592855, XrefRangeEnd = 592865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(streamingContext));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebHeaderCollection.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x0007E188 File Offset: 0x0007C388
		[CallerCount(0)]
		public unsafe virtual void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(streamingContext));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebHeaderCollection.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x0007E200 File Offset: 0x0007C400
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592865, XrefRangeEnd = 592893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string Get(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebHeaderCollection.NativeMethodInfoPtr_Get_Public_Virtual_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600187A RID: 6266 RVA: 0x0007E270 File Offset: 0x0007C470
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592893, XrefRangeEnd = 592899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebHeaderCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_IEnumerator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x0600187B RID: 6267 RVA: 0x0007E2D4 File Offset: 0x0007C4D4
		public unsafe override int Count
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebHeaderCollection.NativeMethodInfoPtr_get_Count_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x0007E330 File Offset: 0x0007C530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592899, XrefRangeEnd = 592902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string Get(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebHeaderCollection.NativeMethodInfoPtr_Get_Public_Virtual_String_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x0007E398 File Offset: 0x0007C598
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592902, XrefRangeEnd = 592905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppStringArray GetValues(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebHeaderCollection.NativeMethodInfoPtr_GetValues_Public_Virtual_Il2CppStringArray_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x0007E40C File Offset: 0x0007C60C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592905, XrefRangeEnd = 592908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetKey(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebHeaderCollection.NativeMethodInfoPtr_GetKey_Public_Virtual_String_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x0600187F RID: 6271 RVA: 0x0007E474 File Offset: 0x0007C674
		public unsafe override Il2CppStringArray AllKeys
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592908, XrefRangeEnd = 592911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebHeaderCollection.NativeMethodInfoPtr_get_AllKeys_Public_Virtual_get_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06001880 RID: 6272 RVA: 0x0007E4D8 File Offset: 0x0007C6D8
		// Note: this type is marked as 'beforefieldinit'.
		static WebHeaderCollection()
		{
			Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "WebHeaderCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr);
			WebHeaderCollection.NativeFieldInfoPtr_HInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, "HInfo");
			WebHeaderCollection.NativeFieldInfoPtr_m_CommonHeaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, "m_CommonHeaders");
			WebHeaderCollection.NativeFieldInfoPtr_m_NumCommonHeaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, "m_NumCommonHeaders");
			WebHeaderCollection.NativeFieldInfoPtr_s_CommonHeaderNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, "s_CommonHeaderNames");
			WebHeaderCollection.NativeFieldInfoPtr_s_CommonHeaderHints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, "s_CommonHeaderHints");
			WebHeaderCollection.NativeFieldInfoPtr_m_InnerCollection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, "m_InnerCollection");
			WebHeaderCollection.NativeFieldInfoPtr_m_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, "m_Type");
			WebHeaderCollection.NativeFieldInfoPtr_HttpTrimCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, "HttpTrimCharacters");
			WebHeaderCollection.NativeFieldInfoPtr_RfcCharMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, "RfcCharMap");
			WebHeaderCollection.NativeMethodInfoPtr_NormalizeCommonHeaders_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666434);
			WebHeaderCollection.NativeMethodInfoPtr_get_InnerCollection_Private_get_NameValueCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666435);
			WebHeaderCollection.NativeMethodInfoPtr_AllowMultiValues_Internal_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666436);
			WebHeaderCollection.NativeMethodInfoPtr_get_AllowHttpRequestHeader_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666437);
			WebHeaderCollection.NativeMethodInfoPtr_Remove_Public_Void_HttpRequestHeader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666438);
			WebHeaderCollection.NativeMethodInfoPtr_AddInternal_Internal_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666439);
			WebHeaderCollection.NativeMethodInfoPtr_ChangeInternal_Internal_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666440);
			WebHeaderCollection.NativeMethodInfoPtr_RemoveInternal_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666441);
			WebHeaderCollection.NativeMethodInfoPtr_CheckUpdate_Internal_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666442);
			WebHeaderCollection.NativeMethodInfoPtr_CheckBadChars_Internal_Static_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666443);
			WebHeaderCollection.NativeMethodInfoPtr_ContainsNonAsciiChars_Internal_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666444);
			WebHeaderCollection.NativeMethodInfoPtr_ThrowOnRestrictedHeader_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666445);
			WebHeaderCollection.NativeMethodInfoPtr_Add_Public_Virtual_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666446);
			WebHeaderCollection.NativeMethodInfoPtr_Add_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666447);
			WebHeaderCollection.NativeMethodInfoPtr_Set_Public_Virtual_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666448);
			WebHeaderCollection.NativeMethodInfoPtr_SetInternal_Internal_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666449);
			WebHeaderCollection.NativeMethodInfoPtr_Remove_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666450);
			WebHeaderCollection.NativeMethodInfoPtr_GetValues_Public_Virtual_Il2CppStringArray_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666451);
			WebHeaderCollection.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666452);
			WebHeaderCollection.NativeMethodInfoPtr_GetAsString_Internal_Static_String_NameValueCollection_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666453);
			WebHeaderCollection.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666454);
			WebHeaderCollection.NativeMethodInfoPtr__ctor_Internal_Void_WebHeaderCollectionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666455);
			WebHeaderCollection.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666456);
			WebHeaderCollection.NativeMethodInfoPtr_OnDeserialization_Public_Virtual_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666457);
			WebHeaderCollection.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666458);
			WebHeaderCollection.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666459);
			WebHeaderCollection.NativeMethodInfoPtr_Get_Public_Virtual_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666460);
			WebHeaderCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666461);
			WebHeaderCollection.NativeMethodInfoPtr_get_Count_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666462);
			WebHeaderCollection.NativeMethodInfoPtr_Get_Public_Virtual_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666463);
			WebHeaderCollection.NativeMethodInfoPtr_GetValues_Public_Virtual_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666464);
			WebHeaderCollection.NativeMethodInfoPtr_GetKey_Public_Virtual_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666465);
			WebHeaderCollection.NativeMethodInfoPtr_get_AllKeys_Public_Virtual_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebHeaderCollection>.NativeClassPtr, 100666466);
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x0007E850 File Offset: 0x0007CA50
		public WebHeaderCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06001882 RID: 6274 RVA: 0x0007E85C File Offset: 0x0007CA5C
		// (set) Token: 0x06001883 RID: 6275 RVA: 0x0007E887 File Offset: 0x0007CA87
		public unsafe static HeaderInfoTable HInfo
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WebHeaderCollection.NativeFieldInfoPtr_HInfo, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HeaderInfoTable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WebHeaderCollection.NativeFieldInfoPtr_HInfo, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06001884 RID: 6276 RVA: 0x0007E89C File Offset: 0x0007CA9C
		// (set) Token: 0x06001885 RID: 6277 RVA: 0x0007E8D0 File Offset: 0x0007CAD0
		public unsafe Il2CppStringArray m_CommonHeaders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebHeaderCollection.NativeFieldInfoPtr_m_CommonHeaders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebHeaderCollection.NativeFieldInfoPtr_m_CommonHeaders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06001886 RID: 6278 RVA: 0x0007E8F8 File Offset: 0x0007CAF8
		// (set) Token: 0x06001887 RID: 6279 RVA: 0x0007E920 File Offset: 0x0007CB20
		public unsafe int m_NumCommonHeaders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebHeaderCollection.NativeFieldInfoPtr_m_NumCommonHeaders);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebHeaderCollection.NativeFieldInfoPtr_m_NumCommonHeaders)) = value;
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06001888 RID: 6280 RVA: 0x0007E944 File Offset: 0x0007CB44
		// (set) Token: 0x06001889 RID: 6281 RVA: 0x0007E96F File Offset: 0x0007CB6F
		public unsafe static Il2CppStringArray s_CommonHeaderNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WebHeaderCollection.NativeFieldInfoPtr_s_CommonHeaderNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WebHeaderCollection.NativeFieldInfoPtr_s_CommonHeaderNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x0600188A RID: 6282 RVA: 0x0007E984 File Offset: 0x0007CB84
		// (set) Token: 0x0600188B RID: 6283 RVA: 0x0007E9AF File Offset: 0x0007CBAF
		public unsafe static Il2CppStructArray<sbyte> s_CommonHeaderHints
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WebHeaderCollection.NativeFieldInfoPtr_s_CommonHeaderHints, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<sbyte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WebHeaderCollection.NativeFieldInfoPtr_s_CommonHeaderHints, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x0600188C RID: 6284 RVA: 0x0007E9C4 File Offset: 0x0007CBC4
		// (set) Token: 0x0600188D RID: 6285 RVA: 0x0007E9F8 File Offset: 0x0007CBF8
		public unsafe NameValueCollection m_InnerCollection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebHeaderCollection.NativeFieldInfoPtr_m_InnerCollection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NameValueCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebHeaderCollection.NativeFieldInfoPtr_m_InnerCollection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x0600188E RID: 6286 RVA: 0x0007EA20 File Offset: 0x0007CC20
		// (set) Token: 0x0600188F RID: 6287 RVA: 0x0007EA48 File Offset: 0x0007CC48
		public unsafe WebHeaderCollectionType m_Type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebHeaderCollection.NativeFieldInfoPtr_m_Type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebHeaderCollection.NativeFieldInfoPtr_m_Type)) = value;
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06001890 RID: 6288 RVA: 0x0007EA6C File Offset: 0x0007CC6C
		// (set) Token: 0x06001891 RID: 6289 RVA: 0x0007EA97 File Offset: 0x0007CC97
		public unsafe static Il2CppStructArray<char> HttpTrimCharacters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WebHeaderCollection.NativeFieldInfoPtr_HttpTrimCharacters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WebHeaderCollection.NativeFieldInfoPtr_HttpTrimCharacters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06001892 RID: 6290 RVA: 0x0007EAAC File Offset: 0x0007CCAC
		// (set) Token: 0x06001893 RID: 6291 RVA: 0x0007EAD7 File Offset: 0x0007CCD7
		public unsafe static Il2CppStructArray<WebHeaderCollection.RfcChar> RfcCharMap
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WebHeaderCollection.NativeFieldInfoPtr_RfcCharMap, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<WebHeaderCollection.RfcChar>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WebHeaderCollection.NativeFieldInfoPtr_RfcCharMap, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001449 RID: 5193
		private static readonly IntPtr NativeFieldInfoPtr_HInfo;

		// Token: 0x0400144A RID: 5194
		private static readonly IntPtr NativeFieldInfoPtr_m_CommonHeaders;

		// Token: 0x0400144B RID: 5195
		private static readonly IntPtr NativeFieldInfoPtr_m_NumCommonHeaders;

		// Token: 0x0400144C RID: 5196
		private static readonly IntPtr NativeFieldInfoPtr_s_CommonHeaderNames;

		// Token: 0x0400144D RID: 5197
		private static readonly IntPtr NativeFieldInfoPtr_s_CommonHeaderHints;

		// Token: 0x0400144E RID: 5198
		private static readonly IntPtr NativeFieldInfoPtr_m_InnerCollection;

		// Token: 0x0400144F RID: 5199
		private static readonly IntPtr NativeFieldInfoPtr_m_Type;

		// Token: 0x04001450 RID: 5200
		private static readonly IntPtr NativeFieldInfoPtr_HttpTrimCharacters;

		// Token: 0x04001451 RID: 5201
		private static readonly IntPtr NativeFieldInfoPtr_RfcCharMap;

		// Token: 0x04001452 RID: 5202
		private static readonly IntPtr NativeMethodInfoPtr_NormalizeCommonHeaders_Private_Void_0;

		// Token: 0x04001453 RID: 5203
		private static readonly IntPtr NativeMethodInfoPtr_get_InnerCollection_Private_get_NameValueCollection_0;

		// Token: 0x04001454 RID: 5204
		private static readonly IntPtr NativeMethodInfoPtr_AllowMultiValues_Internal_Static_Boolean_String_0;

		// Token: 0x04001455 RID: 5205
		private static readonly IntPtr NativeMethodInfoPtr_get_AllowHttpRequestHeader_Private_get_Boolean_0;

		// Token: 0x04001456 RID: 5206
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_HttpRequestHeader_0;

		// Token: 0x04001457 RID: 5207
		private static readonly IntPtr NativeMethodInfoPtr_AddInternal_Internal_Void_String_String_0;

		// Token: 0x04001458 RID: 5208
		private static readonly IntPtr NativeMethodInfoPtr_ChangeInternal_Internal_Void_String_String_0;

		// Token: 0x04001459 RID: 5209
		private static readonly IntPtr NativeMethodInfoPtr_RemoveInternal_Internal_Void_String_0;

		// Token: 0x0400145A RID: 5210
		private static readonly IntPtr NativeMethodInfoPtr_CheckUpdate_Internal_Void_String_String_0;

		// Token: 0x0400145B RID: 5211
		private static readonly IntPtr NativeMethodInfoPtr_CheckBadChars_Internal_Static_String_String_Boolean_0;

		// Token: 0x0400145C RID: 5212
		private static readonly IntPtr NativeMethodInfoPtr_ContainsNonAsciiChars_Internal_Static_Boolean_String_0;

		// Token: 0x0400145D RID: 5213
		private static readonly IntPtr NativeMethodInfoPtr_ThrowOnRestrictedHeader_Internal_Void_String_0;

		// Token: 0x0400145E RID: 5214
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Virtual_Void_String_String_0;

		// Token: 0x0400145F RID: 5215
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_String_0;

		// Token: 0x04001460 RID: 5216
		private static readonly IntPtr NativeMethodInfoPtr_Set_Public_Virtual_Void_String_String_0;

		// Token: 0x04001461 RID: 5217
		private static readonly IntPtr NativeMethodInfoPtr_SetInternal_Internal_Void_String_String_0;

		// Token: 0x04001462 RID: 5218
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Virtual_Void_String_0;

		// Token: 0x04001463 RID: 5219
		private static readonly IntPtr NativeMethodInfoPtr_GetValues_Public_Virtual_Il2CppStringArray_String_0;

		// Token: 0x04001464 RID: 5220
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04001465 RID: 5221
		private static readonly IntPtr NativeMethodInfoPtr_GetAsString_Internal_Static_String_NameValueCollection_Boolean_Boolean_0;

		// Token: 0x04001466 RID: 5222
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001467 RID: 5223
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_WebHeaderCollectionType_0;

		// Token: 0x04001468 RID: 5224
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04001469 RID: 5225
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserialization_Public_Virtual_Void_Object_0;

		// Token: 0x0400146A RID: 5226
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x0400146B RID: 5227
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x0400146C RID: 5228
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Virtual_String_String_0;

		// Token: 0x0400146D RID: 5229
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_IEnumerator_0;

		// Token: 0x0400146E RID: 5230
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_get_Int32_0;

		// Token: 0x0400146F RID: 5231
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Virtual_String_Int32_0;

		// Token: 0x04001470 RID: 5232
		private static readonly IntPtr NativeMethodInfoPtr_GetValues_Public_Virtual_Il2CppStringArray_Int32_0;

		// Token: 0x04001471 RID: 5233
		private static readonly IntPtr NativeMethodInfoPtr_GetKey_Public_Virtual_String_Int32_0;

		// Token: 0x04001472 RID: 5234
		private static readonly IntPtr NativeMethodInfoPtr_get_AllKeys_Public_Virtual_get_Il2CppStringArray_0;

		// Token: 0x020001AC RID: 428
		public enum RfcChar : byte
		{
			// Token: 0x04001474 RID: 5236
			High,
			// Token: 0x04001475 RID: 5237
			Reg,
			// Token: 0x04001476 RID: 5238
			Ctl,
			// Token: 0x04001477 RID: 5239
			CR,
			// Token: 0x04001478 RID: 5240
			LF,
			// Token: 0x04001479 RID: 5241
			WS,
			// Token: 0x0400147A RID: 5242
			Colon,
			// Token: 0x0400147B RID: 5243
			Delim
		}
	}
}
