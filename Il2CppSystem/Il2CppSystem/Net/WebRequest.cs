using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.IO;
using Il2CppSystem.Net.Cache;
using Il2CppSystem.Net.Security;
using Il2CppSystem.Runtime.Serialization;
using Il2CppSystem.Security.Principal;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Net
{
	// Token: 0x020001AE RID: 430
	[Serializable]
	public class WebRequest : MarshalByRefObject
	{
		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x0600189F RID: 6303 RVA: 0x0007EE44 File Offset: 0x0007D044
		public unsafe static Object InternalSyncObject
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 593027, RefRangeEnd = 593029, XrefRangeStart = 593012, XrefRangeEnd = 593027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.NativeMethodInfoPtr_get_InternalSyncObject_Private_Static_get_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x0007EE8C File Offset: 0x0007D08C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 593049, RefRangeEnd = 593051, XrefRangeStart = 593029, XrefRangeEnd = 593049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WebRequest Create(Uri requestUri, bool useUriBase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(requestUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useUriBase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.NativeMethodInfoPtr_Create_Private_Static_WebRequest_Uri_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebRequest>(intPtr3) : null;
		}

		// Token: 0x060018A1 RID: 6305 RVA: 0x0007EF00 File Offset: 0x0007D100
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 593067, RefRangeEnd = 593069, XrefRangeStart = 593051, XrefRangeEnd = 593067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WebRequest Create(string requestUriString)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(requestUriString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.NativeMethodInfoPtr_Create_Public_Static_WebRequest_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebRequest>(intPtr3) : null;
			}
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x0007EF60 File Offset: 0x0007D160
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 593084, RefRangeEnd = 593088, XrefRangeStart = 593069, XrefRangeEnd = 593084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WebRequest Create(Uri requestUri)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(requestUri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.NativeMethodInfoPtr_Create_Public_Static_WebRequest_Uri_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebRequest>(intPtr3) : null;
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x060018A3 RID: 6307 RVA: 0x0007EFC0 File Offset: 0x0007D1C0
		public unsafe static ArrayList PrefixList
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 593115, RefRangeEnd = 593116, XrefRangeStart = 593088, XrefRangeEnd = 593115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.NativeMethodInfoPtr_get_PrefixList_Internal_Static_get_ArrayList_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
			}
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x0007F008 File Offset: 0x0007D208
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 593161, RefRangeEnd = 593162, XrefRangeStart = 593116, XrefRangeEnd = 593161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ArrayList PopulatePrefixList()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.NativeMethodInfoPtr_PopulatePrefixList_Private_Static_ArrayList_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
		}

		// Token: 0x060018A5 RID: 6309 RVA: 0x0007F050 File Offset: 0x0007D250
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 593163, RefRangeEnd = 593167, XrefRangeStart = 593162, XrefRangeEnd = 593163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebRequest()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebRequest>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x0007F09C File Offset: 0x0007D29C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebRequest>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(streamingContext));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x0007F11C File Offset: 0x0007D31C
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x0007F194 File Offset: 0x0007D394
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_GetObjectData_Protected_Virtual_New_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x060018A9 RID: 6313 RVA: 0x0007F218 File Offset: 0x0007D418
		public unsafe static RequestCachePolicy DefaultCachePolicy
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 593173, RefRangeEnd = 593175, XrefRangeStart = 593167, XrefRangeEnd = 593173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.NativeMethodInfoPtr_get_DefaultCachePolicy_Public_Static_get_RequestCachePolicy_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RequestCachePolicy>(intPtr3) : null;
			}
		}

		// Token: 0x17000762 RID: 1890
		// (set) Token: 0x060018AA RID: 6314 RVA: 0x0007F260 File Offset: 0x0007D460
		public unsafe virtual RequestCachePolicy CachePolicy
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593175, XrefRangeEnd = 593183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_set_CachePolicy_Public_Virtual_New_set_Void_RequestCachePolicy_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x0007F2C4 File Offset: 0x0007D4C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalSetCachePolicy(RequestCachePolicy policy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(policy);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.NativeMethodInfoPtr_InternalSetCachePolicy_Private_Void_RequestCachePolicy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x060018AC RID: 6316 RVA: 0x0007F320 File Offset: 0x0007D520
		// (set) Token: 0x060018AD RID: 6317 RVA: 0x0007F378 File Offset: 0x0007D578
		public unsafe virtual string Method
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593183, XrefRangeEnd = 593186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_get_Method_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593186, XrefRangeEnd = 593189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_set_Method_Public_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x060018AE RID: 6318 RVA: 0x0007F3DC File Offset: 0x0007D5DC
		public unsafe virtual Uri RequestUri
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593189, XrefRangeEnd = 593192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_get_RequestUri_Public_Virtual_New_get_Uri_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
			}
		}

		// Token: 0x17000765 RID: 1893
		// (set) Token: 0x060018AF RID: 6319 RVA: 0x0007F440 File Offset: 0x0007D640
		public unsafe virtual string ConnectionGroupName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593192, XrefRangeEnd = 593195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_set_ConnectionGroupName_Public_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x060018B0 RID: 6320 RVA: 0x0007F4A4 File Offset: 0x0007D6A4
		// (set) Token: 0x060018B1 RID: 6321 RVA: 0x0007F508 File Offset: 0x0007D708
		public unsafe virtual WebHeaderCollection Headers
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593195, XrefRangeEnd = 593198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_get_Headers_Public_Virtual_New_get_WebHeaderCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebHeaderCollection>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593198, XrefRangeEnd = 593201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_set_Headers_Public_Virtual_New_set_Void_WebHeaderCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x060018B2 RID: 6322 RVA: 0x0007F56C File Offset: 0x0007D76C
		// (set) Token: 0x060018B3 RID: 6323 RVA: 0x0007F5C8 File Offset: 0x0007D7C8
		public unsafe virtual long ContentLength
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593201, XrefRangeEnd = 593204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_get_ContentLength_Public_Virtual_New_get_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593204, XrefRangeEnd = 593207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_set_ContentLength_Public_Virtual_New_set_Void_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000768 RID: 1896
		// (set) Token: 0x060018B4 RID: 6324 RVA: 0x0007F628 File Offset: 0x0007D828
		public unsafe virtual string ContentType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593207, XrefRangeEnd = 593210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_set_ContentType_Public_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x060018B5 RID: 6325 RVA: 0x0007F68C File Offset: 0x0007D88C
		// (set) Token: 0x060018B6 RID: 6326 RVA: 0x0007F6F0 File Offset: 0x0007D8F0
		public unsafe virtual ICredentials Credentials
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593210, XrefRangeEnd = 593213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_get_Credentials_Public_Virtual_New_get_ICredentials_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICredentials>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593213, XrefRangeEnd = 593216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_set_Credentials_Public_Virtual_New_set_Void_ICredentials_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x060018B7 RID: 6327 RVA: 0x0007F754 File Offset: 0x0007D954
		public unsafe virtual bool UseDefaultCredentials
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593216, XrefRangeEnd = 593219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_get_UseDefaultCredentials_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x060018B8 RID: 6328 RVA: 0x0007F7B0 File Offset: 0x0007D9B0
		// (set) Token: 0x060018B9 RID: 6329 RVA: 0x0007F814 File Offset: 0x0007DA14
		public unsafe virtual IWebProxy Proxy
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593219, XrefRangeEnd = 593222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_get_Proxy_Public_Virtual_New_get_IWebProxy_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWebProxy>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593222, XrefRangeEnd = 593225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_set_Proxy_Public_Virtual_New_set_Void_IWebProxy_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700076C RID: 1900
		// (set) Token: 0x060018BA RID: 6330 RVA: 0x0007F878 File Offset: 0x0007DA78
		public unsafe virtual bool PreAuthenticate
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593225, XrefRangeEnd = 593228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_set_PreAuthenticate_Public_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x060018BB RID: 6331 RVA: 0x0007F8D8 File Offset: 0x0007DAD8
		// (set) Token: 0x060018BC RID: 6332 RVA: 0x0007F934 File Offset: 0x0007DB34
		public unsafe virtual int Timeout
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593228, XrefRangeEnd = 593231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_get_Timeout_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593231, XrefRangeEnd = 593234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_set_Timeout_Public_Virtual_New_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060018BD RID: 6333 RVA: 0x0007F994 File Offset: 0x0007DB94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593234, XrefRangeEnd = 593237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual WebResponse GetResponse()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_GetResponse_Public_Virtual_New_WebResponse_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebResponse>(intPtr3) : null;
		}

		// Token: 0x060018BE RID: 6334 RVA: 0x0007F9F8 File Offset: 0x0007DBF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593237, XrefRangeEnd = 593240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IAsyncResult BeginGetResponse(AsyncCallback callback, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_BeginGetResponse_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x060018BF RID: 6335 RVA: 0x0007FA88 File Offset: 0x0007DC88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593240, XrefRangeEnd = 593243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual WebResponse EndGetResponse(IAsyncResult asyncResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_EndGetResponse_Public_Virtual_New_WebResponse_IAsyncResult_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebResponse>(intPtr3) : null;
			}
		}

		// Token: 0x060018C0 RID: 6336 RVA: 0x0007FB00 File Offset: 0x0007DD00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593243, XrefRangeEnd = 593246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IAsyncResult BeginGetRequestStream(AsyncCallback callback, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_BeginGetRequestStream_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x060018C1 RID: 6337 RVA: 0x0007FB90 File Offset: 0x0007DD90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593246, XrefRangeEnd = 593249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Stream EndGetRequestStream(IAsyncResult asyncResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_EndGetRequestStream_Public_Virtual_New_Stream_IAsyncResult_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
			}
		}

		// Token: 0x060018C2 RID: 6338 RVA: 0x0007FC08 File Offset: 0x0007DE08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593249, XrefRangeEnd = 593289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<Stream> GetRequestStreamAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_GetRequestStreamAsync_Public_Virtual_New_Task_1_Stream_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Stream>>(intPtr3) : null;
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x0007FC6C File Offset: 0x0007DE6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593289, XrefRangeEnd = 593329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<WebResponse> GetResponseAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_GetResponseAsync_Public_Virtual_New_Task_1_WebResponse_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<WebResponse>>(intPtr3) : null;
		}

		// Token: 0x060018C4 RID: 6340 RVA: 0x0007FCD0 File Offset: 0x0007DED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593329, XrefRangeEnd = 593333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WindowsIdentity SafeCaptureIdenity()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.NativeMethodInfoPtr_SafeCaptureIdenity_Private_WindowsIdentity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WindowsIdentity>(intPtr3) : null;
		}

		// Token: 0x060018C5 RID: 6341 RVA: 0x0007FD28 File Offset: 0x0007DF28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593333, XrefRangeEnd = 593336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Abort()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequest.NativeMethodInfoPtr_Abort_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x060018C6 RID: 6342 RVA: 0x0007FD78 File Offset: 0x0007DF78
		// (set) Token: 0x060018C7 RID: 6343 RVA: 0x0007FDD0 File Offset: 0x0007DFD0
		public unsafe RequestCacheProtocol CacheProtocol
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.NativeMethodInfoPtr_get_CacheProtocol_Internal_get_RequestCacheProtocol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RequestCacheProtocol>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.NativeMethodInfoPtr_set_CacheProtocol_Internal_set_Void_RequestCacheProtocol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x060018C8 RID: 6344 RVA: 0x0007FE2C File Offset: 0x0007E02C
		public unsafe static IWebProxy InternalDefaultWebProxy
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 593367, RefRangeEnd = 593368, XrefRangeStart = 593336, XrefRangeEnd = 593367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.NativeMethodInfoPtr_get_InternalDefaultWebProxy_Internal_Static_get_IWebProxy_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWebProxy>(intPtr3) : null;
			}
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x0007FE74 File Offset: 0x0007E074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593368, XrefRangeEnd = 593382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Stream> _GetRequestStreamAsync_b__78_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.NativeMethodInfoPtr__GetRequestStreamAsync_b__78_0_Private_Task_1_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Stream>>(intPtr3) : null;
		}

		// Token: 0x060018CA RID: 6346 RVA: 0x0007FECC File Offset: 0x0007E0CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593382, XrefRangeEnd = 593396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<WebResponse> _GetResponseAsync_b__79_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.NativeMethodInfoPtr__GetResponseAsync_b__79_0_Private_Task_1_WebResponse_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<WebResponse>>(intPtr3) : null;
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x0007FF24 File Offset: 0x0007E124
		// Note: this type is marked as 'beforefieldinit'.
		static WebRequest()
		{
			Il2CppClassPointerStore<WebRequest>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "WebRequest");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebRequest>.NativeClassPtr);
			WebRequest.NativeFieldInfoPtr_s_PrefixList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, "s_PrefixList");
			WebRequest.NativeFieldInfoPtr_s_InternalSyncObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, "s_InternalSyncObject");
			WebRequest.NativeFieldInfoPtr_s_DefaultTimerQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, "s_DefaultTimerQueue");
			WebRequest.NativeFieldInfoPtr_m_AuthenticationLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, "m_AuthenticationLevel");
			WebRequest.NativeFieldInfoPtr_m_ImpersonationLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, "m_ImpersonationLevel");
			WebRequest.NativeFieldInfoPtr_m_CachePolicy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, "m_CachePolicy");
			WebRequest.NativeFieldInfoPtr_m_CacheProtocol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, "m_CacheProtocol");
			WebRequest.NativeFieldInfoPtr_m_CacheBinding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, "m_CacheBinding");
			WebRequest.NativeFieldInfoPtr_webRequestCreate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, "webRequestCreate");
			WebRequest.NativeFieldInfoPtr_s_DefaultWebProxy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, "s_DefaultWebProxy");
			WebRequest.NativeFieldInfoPtr_s_DefaultWebProxyInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, "s_DefaultWebProxyInitialized");
			WebRequest.NativeMethodInfoPtr_get_InternalSyncObject_Private_Static_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666474);
			WebRequest.NativeMethodInfoPtr_Create_Private_Static_WebRequest_Uri_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666475);
			WebRequest.NativeMethodInfoPtr_Create_Public_Static_WebRequest_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666476);
			WebRequest.NativeMethodInfoPtr_Create_Public_Static_WebRequest_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666477);
			WebRequest.NativeMethodInfoPtr_get_PrefixList_Internal_Static_get_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666478);
			WebRequest.NativeMethodInfoPtr_PopulatePrefixList_Private_Static_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666479);
			WebRequest.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666480);
			WebRequest.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666481);
			WebRequest.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666482);
			WebRequest.NativeMethodInfoPtr_GetObjectData_Protected_Virtual_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666483);
			WebRequest.NativeMethodInfoPtr_get_DefaultCachePolicy_Public_Static_get_RequestCachePolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666484);
			WebRequest.NativeMethodInfoPtr_set_CachePolicy_Public_Virtual_New_set_Void_RequestCachePolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666485);
			WebRequest.NativeMethodInfoPtr_InternalSetCachePolicy_Private_Void_RequestCachePolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666486);
			WebRequest.NativeMethodInfoPtr_get_Method_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666487);
			WebRequest.NativeMethodInfoPtr_set_Method_Public_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666488);
			WebRequest.NativeMethodInfoPtr_get_RequestUri_Public_Virtual_New_get_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666489);
			WebRequest.NativeMethodInfoPtr_set_ConnectionGroupName_Public_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666490);
			WebRequest.NativeMethodInfoPtr_get_Headers_Public_Virtual_New_get_WebHeaderCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666491);
			WebRequest.NativeMethodInfoPtr_set_Headers_Public_Virtual_New_set_Void_WebHeaderCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666492);
			WebRequest.NativeMethodInfoPtr_get_ContentLength_Public_Virtual_New_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666493);
			WebRequest.NativeMethodInfoPtr_set_ContentLength_Public_Virtual_New_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666494);
			WebRequest.NativeMethodInfoPtr_set_ContentType_Public_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666495);
			WebRequest.NativeMethodInfoPtr_get_Credentials_Public_Virtual_New_get_ICredentials_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666496);
			WebRequest.NativeMethodInfoPtr_set_Credentials_Public_Virtual_New_set_Void_ICredentials_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666497);
			WebRequest.NativeMethodInfoPtr_get_UseDefaultCredentials_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666498);
			WebRequest.NativeMethodInfoPtr_get_Proxy_Public_Virtual_New_get_IWebProxy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666499);
			WebRequest.NativeMethodInfoPtr_set_Proxy_Public_Virtual_New_set_Void_IWebProxy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666500);
			WebRequest.NativeMethodInfoPtr_set_PreAuthenticate_Public_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666501);
			WebRequest.NativeMethodInfoPtr_get_Timeout_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666502);
			WebRequest.NativeMethodInfoPtr_set_Timeout_Public_Virtual_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666503);
			WebRequest.NativeMethodInfoPtr_GetResponse_Public_Virtual_New_WebResponse_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666504);
			WebRequest.NativeMethodInfoPtr_BeginGetResponse_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666505);
			WebRequest.NativeMethodInfoPtr_EndGetResponse_Public_Virtual_New_WebResponse_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666506);
			WebRequest.NativeMethodInfoPtr_BeginGetRequestStream_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666507);
			WebRequest.NativeMethodInfoPtr_EndGetRequestStream_Public_Virtual_New_Stream_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666508);
			WebRequest.NativeMethodInfoPtr_GetRequestStreamAsync_Public_Virtual_New_Task_1_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666509);
			WebRequest.NativeMethodInfoPtr_GetResponseAsync_Public_Virtual_New_Task_1_WebResponse_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666510);
			WebRequest.NativeMethodInfoPtr_SafeCaptureIdenity_Private_WindowsIdentity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666511);
			WebRequest.NativeMethodInfoPtr_Abort_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666512);
			WebRequest.NativeMethodInfoPtr_get_CacheProtocol_Internal_get_RequestCacheProtocol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666513);
			WebRequest.NativeMethodInfoPtr_set_CacheProtocol_Internal_set_Void_RequestCacheProtocol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666514);
			WebRequest.NativeMethodInfoPtr_get_InternalDefaultWebProxy_Internal_Static_get_IWebProxy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666515);
			WebRequest.NativeMethodInfoPtr__GetRequestStreamAsync_b__78_0_Private_Task_1_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666517);
			WebRequest.NativeMethodInfoPtr__GetResponseAsync_b__79_0_Private_Task_1_WebResponse_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, 100666518);
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x0004E30C File Offset: 0x0004C50C
		public WebRequest(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x060018CD RID: 6349 RVA: 0x000803A0 File Offset: 0x0007E5A0
		// (set) Token: 0x060018CE RID: 6350 RVA: 0x000803CB File Offset: 0x0007E5CB
		public unsafe static ArrayList s_PrefixList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WebRequest.NativeFieldInfoPtr_s_PrefixList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WebRequest.NativeFieldInfoPtr_s_PrefixList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x060018CF RID: 6351 RVA: 0x000803E0 File Offset: 0x0007E5E0
		// (set) Token: 0x060018D0 RID: 6352 RVA: 0x0008040B File Offset: 0x0007E60B
		public unsafe static Object s_InternalSyncObject
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WebRequest.NativeFieldInfoPtr_s_InternalSyncObject, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WebRequest.NativeFieldInfoPtr_s_InternalSyncObject, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x060018D1 RID: 6353 RVA: 0x00080420 File Offset: 0x0007E620
		// (set) Token: 0x060018D2 RID: 6354 RVA: 0x0008044B File Offset: 0x0007E64B
		public unsafe static TimerThread.Queue s_DefaultTimerQueue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WebRequest.NativeFieldInfoPtr_s_DefaultTimerQueue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimerThread.Queue>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WebRequest.NativeFieldInfoPtr_s_DefaultTimerQueue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x060018D3 RID: 6355 RVA: 0x00080460 File Offset: 0x0007E660
		// (set) Token: 0x060018D4 RID: 6356 RVA: 0x00080488 File Offset: 0x0007E688
		public unsafe AuthenticationLevel m_AuthenticationLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.NativeFieldInfoPtr_m_AuthenticationLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.NativeFieldInfoPtr_m_AuthenticationLevel)) = value;
			}
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x060018D5 RID: 6357 RVA: 0x000804AC File Offset: 0x0007E6AC
		// (set) Token: 0x060018D6 RID: 6358 RVA: 0x000804D4 File Offset: 0x0007E6D4
		public unsafe TokenImpersonationLevel m_ImpersonationLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.NativeFieldInfoPtr_m_ImpersonationLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.NativeFieldInfoPtr_m_ImpersonationLevel)) = value;
			}
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x060018D7 RID: 6359 RVA: 0x000804F8 File Offset: 0x0007E6F8
		// (set) Token: 0x060018D8 RID: 6360 RVA: 0x0008052C File Offset: 0x0007E72C
		public unsafe RequestCachePolicy m_CachePolicy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.NativeFieldInfoPtr_m_CachePolicy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RequestCachePolicy>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.NativeFieldInfoPtr_m_CachePolicy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x060018D9 RID: 6361 RVA: 0x00080554 File Offset: 0x0007E754
		// (set) Token: 0x060018DA RID: 6362 RVA: 0x00080588 File Offset: 0x0007E788
		public unsafe RequestCacheProtocol m_CacheProtocol
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.NativeFieldInfoPtr_m_CacheProtocol);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RequestCacheProtocol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.NativeFieldInfoPtr_m_CacheProtocol), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x060018DB RID: 6363 RVA: 0x000805B0 File Offset: 0x0007E7B0
		// (set) Token: 0x060018DC RID: 6364 RVA: 0x000805E4 File Offset: 0x0007E7E4
		public unsafe RequestCacheBinding m_CacheBinding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.NativeFieldInfoPtr_m_CacheBinding);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RequestCacheBinding>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.NativeFieldInfoPtr_m_CacheBinding), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x060018DD RID: 6365 RVA: 0x0008060C File Offset: 0x0007E80C
		// (set) Token: 0x060018DE RID: 6366 RVA: 0x00080637 File Offset: 0x0007E837
		public unsafe static WebRequest.DesignerWebRequestCreate webRequestCreate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WebRequest.NativeFieldInfoPtr_webRequestCreate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebRequest.DesignerWebRequestCreate>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WebRequest.NativeFieldInfoPtr_webRequestCreate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x060018DF RID: 6367 RVA: 0x0008064C File Offset: 0x0007E84C
		// (set) Token: 0x060018E0 RID: 6368 RVA: 0x00080677 File Offset: 0x0007E877
		public unsafe static IWebProxy s_DefaultWebProxy
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WebRequest.NativeFieldInfoPtr_s_DefaultWebProxy, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IWebProxy>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WebRequest.NativeFieldInfoPtr_s_DefaultWebProxy, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x060018E1 RID: 6369 RVA: 0x0008068C File Offset: 0x0007E88C
		// (set) Token: 0x060018E2 RID: 6370 RVA: 0x000806AA File Offset: 0x0007E8AA
		public unsafe static bool s_DefaultWebProxyInitialized
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(WebRequest.NativeFieldInfoPtr_s_DefaultWebProxyInitialized, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WebRequest.NativeFieldInfoPtr_s_DefaultWebProxyInitialized, (void*)(&value));
			}
		}

		// Token: 0x04001483 RID: 5251
		private static readonly IntPtr NativeFieldInfoPtr_s_PrefixList;

		// Token: 0x04001484 RID: 5252
		private static readonly IntPtr NativeFieldInfoPtr_s_InternalSyncObject;

		// Token: 0x04001485 RID: 5253
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultTimerQueue;

		// Token: 0x04001486 RID: 5254
		private static readonly IntPtr NativeFieldInfoPtr_m_AuthenticationLevel;

		// Token: 0x04001487 RID: 5255
		private static readonly IntPtr NativeFieldInfoPtr_m_ImpersonationLevel;

		// Token: 0x04001488 RID: 5256
		private static readonly IntPtr NativeFieldInfoPtr_m_CachePolicy;

		// Token: 0x04001489 RID: 5257
		private static readonly IntPtr NativeFieldInfoPtr_m_CacheProtocol;

		// Token: 0x0400148A RID: 5258
		private static readonly IntPtr NativeFieldInfoPtr_m_CacheBinding;

		// Token: 0x0400148B RID: 5259
		private static readonly IntPtr NativeFieldInfoPtr_webRequestCreate;

		// Token: 0x0400148C RID: 5260
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultWebProxy;

		// Token: 0x0400148D RID: 5261
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultWebProxyInitialized;

		// Token: 0x0400148E RID: 5262
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalSyncObject_Private_Static_get_Object_0;

		// Token: 0x0400148F RID: 5263
		private static readonly IntPtr NativeMethodInfoPtr_Create_Private_Static_WebRequest_Uri_Boolean_0;

		// Token: 0x04001490 RID: 5264
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_WebRequest_String_0;

		// Token: 0x04001491 RID: 5265
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_WebRequest_Uri_0;

		// Token: 0x04001492 RID: 5266
		private static readonly IntPtr NativeMethodInfoPtr_get_PrefixList_Internal_Static_get_ArrayList_0;

		// Token: 0x04001493 RID: 5267
		private static readonly IntPtr NativeMethodInfoPtr_PopulatePrefixList_Private_Static_ArrayList_0;

		// Token: 0x04001494 RID: 5268
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04001495 RID: 5269
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04001496 RID: 5270
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04001497 RID: 5271
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Protected_Virtual_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04001498 RID: 5272
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultCachePolicy_Public_Static_get_RequestCachePolicy_0;

		// Token: 0x04001499 RID: 5273
		private static readonly IntPtr NativeMethodInfoPtr_set_CachePolicy_Public_Virtual_New_set_Void_RequestCachePolicy_0;

		// Token: 0x0400149A RID: 5274
		private static readonly IntPtr NativeMethodInfoPtr_InternalSetCachePolicy_Private_Void_RequestCachePolicy_0;

		// Token: 0x0400149B RID: 5275
		private static readonly IntPtr NativeMethodInfoPtr_get_Method_Public_Virtual_New_get_String_0;

		// Token: 0x0400149C RID: 5276
		private static readonly IntPtr NativeMethodInfoPtr_set_Method_Public_Virtual_New_set_Void_String_0;

		// Token: 0x0400149D RID: 5277
		private static readonly IntPtr NativeMethodInfoPtr_get_RequestUri_Public_Virtual_New_get_Uri_0;

		// Token: 0x0400149E RID: 5278
		private static readonly IntPtr NativeMethodInfoPtr_set_ConnectionGroupName_Public_Virtual_New_set_Void_String_0;

		// Token: 0x0400149F RID: 5279
		private static readonly IntPtr NativeMethodInfoPtr_get_Headers_Public_Virtual_New_get_WebHeaderCollection_0;

		// Token: 0x040014A0 RID: 5280
		private static readonly IntPtr NativeMethodInfoPtr_set_Headers_Public_Virtual_New_set_Void_WebHeaderCollection_0;

		// Token: 0x040014A1 RID: 5281
		private static readonly IntPtr NativeMethodInfoPtr_get_ContentLength_Public_Virtual_New_get_Int64_0;

		// Token: 0x040014A2 RID: 5282
		private static readonly IntPtr NativeMethodInfoPtr_set_ContentLength_Public_Virtual_New_set_Void_Int64_0;

		// Token: 0x040014A3 RID: 5283
		private static readonly IntPtr NativeMethodInfoPtr_set_ContentType_Public_Virtual_New_set_Void_String_0;

		// Token: 0x040014A4 RID: 5284
		private static readonly IntPtr NativeMethodInfoPtr_get_Credentials_Public_Virtual_New_get_ICredentials_0;

		// Token: 0x040014A5 RID: 5285
		private static readonly IntPtr NativeMethodInfoPtr_set_Credentials_Public_Virtual_New_set_Void_ICredentials_0;

		// Token: 0x040014A6 RID: 5286
		private static readonly IntPtr NativeMethodInfoPtr_get_UseDefaultCredentials_Public_Virtual_New_get_Boolean_0;

		// Token: 0x040014A7 RID: 5287
		private static readonly IntPtr NativeMethodInfoPtr_get_Proxy_Public_Virtual_New_get_IWebProxy_0;

		// Token: 0x040014A8 RID: 5288
		private static readonly IntPtr NativeMethodInfoPtr_set_Proxy_Public_Virtual_New_set_Void_IWebProxy_0;

		// Token: 0x040014A9 RID: 5289
		private static readonly IntPtr NativeMethodInfoPtr_set_PreAuthenticate_Public_Virtual_New_set_Void_Boolean_0;

		// Token: 0x040014AA RID: 5290
		private static readonly IntPtr NativeMethodInfoPtr_get_Timeout_Public_Virtual_New_get_Int32_0;

		// Token: 0x040014AB RID: 5291
		private static readonly IntPtr NativeMethodInfoPtr_set_Timeout_Public_Virtual_New_set_Void_Int32_0;

		// Token: 0x040014AC RID: 5292
		private static readonly IntPtr NativeMethodInfoPtr_GetResponse_Public_Virtual_New_WebResponse_0;

		// Token: 0x040014AD RID: 5293
		private static readonly IntPtr NativeMethodInfoPtr_BeginGetResponse_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0;

		// Token: 0x040014AE RID: 5294
		private static readonly IntPtr NativeMethodInfoPtr_EndGetResponse_Public_Virtual_New_WebResponse_IAsyncResult_0;

		// Token: 0x040014AF RID: 5295
		private static readonly IntPtr NativeMethodInfoPtr_BeginGetRequestStream_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0;

		// Token: 0x040014B0 RID: 5296
		private static readonly IntPtr NativeMethodInfoPtr_EndGetRequestStream_Public_Virtual_New_Stream_IAsyncResult_0;

		// Token: 0x040014B1 RID: 5297
		private static readonly IntPtr NativeMethodInfoPtr_GetRequestStreamAsync_Public_Virtual_New_Task_1_Stream_0;

		// Token: 0x040014B2 RID: 5298
		private static readonly IntPtr NativeMethodInfoPtr_GetResponseAsync_Public_Virtual_New_Task_1_WebResponse_0;

		// Token: 0x040014B3 RID: 5299
		private static readonly IntPtr NativeMethodInfoPtr_SafeCaptureIdenity_Private_WindowsIdentity_0;

		// Token: 0x040014B4 RID: 5300
		private static readonly IntPtr NativeMethodInfoPtr_Abort_Public_Virtual_New_Void_0;

		// Token: 0x040014B5 RID: 5301
		private static readonly IntPtr NativeMethodInfoPtr_get_CacheProtocol_Internal_get_RequestCacheProtocol_0;

		// Token: 0x040014B6 RID: 5302
		private static readonly IntPtr NativeMethodInfoPtr_set_CacheProtocol_Internal_set_Void_RequestCacheProtocol_0;

		// Token: 0x040014B7 RID: 5303
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalDefaultWebProxy_Internal_Static_get_IWebProxy_0;

		// Token: 0x040014B8 RID: 5304
		private static readonly IntPtr NativeMethodInfoPtr__GetRequestStreamAsync_b__78_0_Private_Task_1_Stream_0;

		// Token: 0x040014B9 RID: 5305
		private static readonly IntPtr NativeMethodInfoPtr__GetResponseAsync_b__79_0_Private_Task_1_WebResponse_0;

		// Token: 0x020001AF RID: 431
		public class DesignerWebRequestCreate : Object
		{
			// Token: 0x060018E3 RID: 6371 RVA: 0x000806BC File Offset: 0x0007E8BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592960, XrefRangeEnd = 592964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual WebRequest Create(Uri uri)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.DesignerWebRequestCreate.NativeMethodInfoPtr_Create_Public_Virtual_Final_New_WebRequest_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebRequest>(intPtr3) : null;
				}
			}

			// Token: 0x060018E4 RID: 6372 RVA: 0x0008072C File Offset: 0x0007E92C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DesignerWebRequestCreate()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebRequest.DesignerWebRequestCreate>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.DesignerWebRequestCreate.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060018E5 RID: 6373 RVA: 0x00080778 File Offset: 0x0007E978
			// Note: this type is marked as 'beforefieldinit'.
			static DesignerWebRequestCreate()
			{
				Il2CppClassPointerStore<WebRequest.DesignerWebRequestCreate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, "DesignerWebRequestCreate");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebRequest.DesignerWebRequestCreate>.NativeClassPtr);
				WebRequest.DesignerWebRequestCreate.NativeMethodInfoPtr_Create_Public_Virtual_Final_New_WebRequest_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest.DesignerWebRequestCreate>.NativeClassPtr, 100666519);
				WebRequest.DesignerWebRequestCreate.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest.DesignerWebRequestCreate>.NativeClassPtr, 100666520);
			}

			// Token: 0x060018E6 RID: 6374 RVA: 0x0000257C File Offset: 0x0000077C
			public DesignerWebRequestCreate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040014BA RID: 5306
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Virtual_Final_New_WebRequest_Uri_0;

			// Token: 0x040014BB RID: 5307
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001B0 RID: 432
		[ObfuscatedName("System.Net.WebRequest/<>c__DisplayClass78_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique : Object
		{
			// Token: 0x060018E7 RID: 6375 RVA: 0x000807CC File Offset: 0x0007E9CC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060018E8 RID: 6376 RVA: 0x00080818 File Offset: 0x0007EA18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592964, XrefRangeEnd = 592988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<Stream> _GetRequestStreamAsync_b__1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique.NativeMethodInfoPtr__GetRequestStreamAsync_b__1_Internal_Task_1_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Stream>>(intPtr3) : null;
			}

			// Token: 0x060018E9 RID: 6377 RVA: 0x00080870 File Offset: 0x0007EA70
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique()
			{
				Il2CppClassPointerStore<WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, "<>c__DisplayClass78_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique>.NativeClassPtr);
				WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique.NativeFieldInfoPtr_currentUser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique>.NativeClassPtr, "currentUser");
				WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique.NativeFieldInfoPtr_field_Public_WebRequest_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique>.NativeClassPtr, "<>4__this");
				WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique>.NativeClassPtr, 100666521);
				WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique.NativeMethodInfoPtr__GetRequestStreamAsync_b__1_Internal_Task_1_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique>.NativeClassPtr, 100666522);
			}

			// Token: 0x060018EA RID: 6378 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000770 RID: 1904
			// (get) Token: 0x060018EB RID: 6379 RVA: 0x000808EC File Offset: 0x0007EAEC
			// (set) Token: 0x060018EC RID: 6380 RVA: 0x00080920 File Offset: 0x0007EB20
			public unsafe WindowsIdentity currentUser
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique.NativeFieldInfoPtr_currentUser);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WindowsIdentity>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique.NativeFieldInfoPtr_currentUser), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000771 RID: 1905
			// (get) Token: 0x060018ED RID: 6381 RVA: 0x00080948 File Offset: 0x0007EB48
			// (set) Token: 0x060018EE RID: 6382 RVA: 0x0008097C File Offset: 0x0007EB7C
			public unsafe WebRequest field_Public_WebRequest_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique.NativeFieldInfoPtr_field_Public_WebRequest_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1StUnique.NativeFieldInfoPtr_field_Public_WebRequest_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040014BC RID: 5308
			private static readonly IntPtr NativeFieldInfoPtr_currentUser;

			// Token: 0x040014BD RID: 5309
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebRequest_0;

			// Token: 0x040014BE RID: 5310
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040014BF RID: 5311
			private static readonly IntPtr NativeMethodInfoPtr__GetRequestStreamAsync_b__1_Internal_Task_1_Stream_0;
		}

		// Token: 0x020001B1 RID: 433
		[ObfuscatedName("System.Net.WebRequest/<>c__DisplayClass79_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique : Object
		{
			// Token: 0x060018EF RID: 6383 RVA: 0x000809A4 File Offset: 0x0007EBA4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060018F0 RID: 6384 RVA: 0x000809F0 File Offset: 0x0007EBF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592988, XrefRangeEnd = 593012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<WebResponse> _GetResponseAsync_b__1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique.NativeMethodInfoPtr__GetResponseAsync_b__1_Internal_Task_1_WebResponse_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<WebResponse>>(intPtr3) : null;
			}

			// Token: 0x060018F1 RID: 6385 RVA: 0x00080A48 File Offset: 0x0007EC48
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique()
			{
				Il2CppClassPointerStore<WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebRequest>.NativeClassPtr, "<>c__DisplayClass79_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique>.NativeClassPtr);
				WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique.NativeFieldInfoPtr_currentUser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique>.NativeClassPtr, "currentUser");
				WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique.NativeFieldInfoPtr_field_Public_WebRequest_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique>.NativeClassPtr, "<>4__this");
				WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique>.NativeClassPtr, 100666523);
				WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique.NativeMethodInfoPtr__GetResponseAsync_b__1_Internal_Task_1_WebResponse_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique>.NativeClassPtr, 100666524);
			}

			// Token: 0x060018F2 RID: 6386 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000772 RID: 1906
			// (get) Token: 0x060018F3 RID: 6387 RVA: 0x00080AC4 File Offset: 0x0007ECC4
			// (set) Token: 0x060018F4 RID: 6388 RVA: 0x00080AF8 File Offset: 0x0007ECF8
			public unsafe WindowsIdentity currentUser
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique.NativeFieldInfoPtr_currentUser);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WindowsIdentity>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique.NativeFieldInfoPtr_currentUser), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000773 RID: 1907
			// (get) Token: 0x060018F5 RID: 6389 RVA: 0x00080B20 File Offset: 0x0007ED20
			// (set) Token: 0x060018F6 RID: 6390 RVA: 0x00080B54 File Offset: 0x0007ED54
			public unsafe WebRequest field_Public_WebRequest_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique.NativeFieldInfoPtr_field_Public_WebRequest_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequest.ObjectCompilerGeneratedNPrivateSealedWicuWeVoTa1WeUnique.NativeFieldInfoPtr_field_Public_WebRequest_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040014C0 RID: 5312
			private static readonly IntPtr NativeFieldInfoPtr_currentUser;

			// Token: 0x040014C1 RID: 5313
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebRequest_0;

			// Token: 0x040014C2 RID: 5314
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040014C3 RID: 5315
			private static readonly IntPtr NativeMethodInfoPtr__GetResponseAsync_b__1_Internal_Task_1_WebResponse_0;
		}
	}
}
