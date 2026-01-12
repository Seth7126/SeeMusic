using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Net.Http;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;

namespace NatML.API.Graph
{
	// Token: 0x02000066 RID: 102
	public sealed class DotNetClient : Object
	{
		// Token: 0x060004CF RID: 1231 RVA: 0x00016850 File Offset: 0x00014A50
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DotNetClient(string url, string accessKey)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(accessKey);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x000168CC File Offset: 0x00014ACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123593, XrefRangeEnd = 1123602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<T> Query<T>(string query, string key, Dictionary<string, Object> variables = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(query);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(variables);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient.MethodInfoStoreGeneric_Query_Public_Virtual_Final_New_Task_1_T_String_String_Dictionary_2_String_Object_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0001696C File Offset: 0x00014B6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123602, XrefRangeEnd = 1123616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<MemoryStream> Download(string url)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient.NativeMethodInfoPtr_Download_Public_Virtual_Final_New_Task_1_MemoryStream_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<MemoryStream>>(intPtr3) : null;
			}
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x000169DC File Offset: 0x00014BDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123616, XrefRangeEnd = 1123628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task Upload(MemoryStream stream, string url, string mime = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(url);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mime);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient.NativeMethodInfoPtr_Upload_Public_Virtual_Final_New_Task_MemoryStream_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00016A7C File Offset: 0x00014C7C
		// Note: this type is marked as 'beforefieldinit'.
		static DotNetClient()
		{
			Il2CppClassPointerStore<DotNetClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Graph", "DotNetClient");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr);
			DotNetClient.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, "url");
			DotNetClient.NativeFieldInfoPtr_accessKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, "accessKey");
			DotNetClient.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, 100663674);
			DotNetClient.NativeMethodInfoPtr_Query_Public_Virtual_Final_New_Task_1_T_String_String_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, 100663675);
			DotNetClient.NativeMethodInfoPtr_Download_Public_Virtual_Final_New_Task_1_MemoryStream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, 100663676);
			DotNetClient.NativeMethodInfoPtr_Upload_Public_Virtual_Final_New_Task_MemoryStream_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, 100663677);
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00002833 File Offset: 0x00000A33
		public DotNetClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x00016B24 File Offset: 0x00014D24
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x00016B4D File Offset: 0x00014D4D
		public unsafe string url
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient.NativeFieldInfoPtr_url);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x00016B74 File Offset: 0x00014D74
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x00016B9D File Offset: 0x00014D9D
		public unsafe string accessKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient.NativeFieldInfoPtr_accessKey);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient.NativeFieldInfoPtr_accessKey), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeFieldInfoPtr_url;

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeFieldInfoPtr_accessKey;

		// Token: 0x040002F3 RID: 755
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x040002F4 RID: 756
		private static readonly IntPtr NativeMethodInfoPtr_Query_Public_Virtual_Final_New_Task_1_T_String_String_Dictionary_2_String_Object_0;

		// Token: 0x040002F5 RID: 757
		private static readonly IntPtr NativeMethodInfoPtr_Download_Public_Virtual_Final_New_Task_1_MemoryStream_String_0;

		// Token: 0x040002F6 RID: 758
		private static readonly IntPtr NativeMethodInfoPtr_Upload_Public_Virtual_Final_New_Task_MemoryStream_String_String_0;

		// Token: 0x02000067 RID: 103
		[ObfuscatedName("NatML.API.Graph.DotNetClient/<Query>d__1`1")]
		public sealed class _Query_d__1<T> : ValueType
		{
			// Token: 0x060004D9 RID: 1241 RVA: 0x00016BC4 File Offset: 0x00014DC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123388, XrefRangeEnd = 1123481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient._Query_d__1<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004DA RID: 1242 RVA: 0x00016C0C File Offset: 0x00014E0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123481, XrefRangeEnd = 1123486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient._Query_d__1<T>.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060004DB RID: 1243 RVA: 0x00016C6C File Offset: 0x00014E6C
			// Note: this type is marked as 'beforefieldinit'.
			static _Query_d__1()
			{
				Il2CppClassPointerStore<DotNetClient._Query_d__1<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, "<Query>d__1`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DotNetClient._Query_d__1<T>>.NativeClassPtr);
				DotNetClient._Query_d__1<T>.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__1<T>>.NativeClassPtr, "<>1__state");
				DotNetClient._Query_d__1<T>.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__1<T>>.NativeClassPtr, "<>t__builder");
				DotNetClient._Query_d__1<T>.NativeFieldInfoPtr_query = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__1<T>>.NativeClassPtr, "query");
				DotNetClient._Query_d__1<T>.NativeFieldInfoPtr_variables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__1<T>>.NativeClassPtr, "variables");
				DotNetClient._Query_d__1<T>.NativeFieldInfoPtr_field_Public_DotNetClient_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__1<T>>.NativeClassPtr, "<>4__this");
				DotNetClient._Query_d__1<T>.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__1<T>>.NativeClassPtr, "key");
				DotNetClient._Query_d__1<T>.NativeFieldInfoPtr__client_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__1<T>>.NativeClassPtr, "<client>5__2");
				DotNetClient._Query_d__1<T>.NativeFieldInfoPtr__content_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__1<T>>.NativeClassPtr, "<content>5__3");
				DotNetClient._Query_d__1<T>.NativeFieldInfoPtr__response_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__1<T>>.NativeClassPtr, "<response>5__4");
				DotNetClient._Query_d__1<T>.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__1<T>>.NativeClassPtr, "<>u__1");
				DotNetClient._Query_d__1<T>.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__1<T>>.NativeClassPtr, "<>u__2");
				DotNetClient._Query_d__1<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient._Query_d__1<T>>.NativeClassPtr, 100663678);
				DotNetClient._Query_d__1<T>.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient._Query_d__1<T>>.NativeClassPtr, 100663679);
			}

			// Token: 0x060004DC RID: 1244 RVA: 0x00004243 File Offset: 0x00002443
			public _Query_d__1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060004DD RID: 1245 RVA: 0x00016DD6 File Offset: 0x00014FD6
			public _Query_d__1()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DotNetClient._Query_d__1<T>>.NativeClassPtr))
			{
			}

			// Token: 0x17000175 RID: 373
			// (get) Token: 0x060004DE RID: 1246 RVA: 0x00016DE8 File Offset: 0x00014FE8
			// (set) Token: 0x060004DF RID: 1247 RVA: 0x00016E10 File Offset: 0x00015010
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000176 RID: 374
			// (get) Token: 0x060004E0 RID: 1248 RVA: 0x00016E34 File Offset: 0x00015034
			// (set) Token: 0x060004E1 RID: 1249 RVA: 0x00016E68 File Offset: 0x00015068
			public unsafe AsyncTaskMethodBuilder<T> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000177 RID: 375
			// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00016E90 File Offset: 0x00015090
			// (set) Token: 0x060004E3 RID: 1251 RVA: 0x00016EB9 File Offset: 0x000150B9
			public unsafe string query
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr_query);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr_query), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000178 RID: 376
			// (get) Token: 0x060004E4 RID: 1252 RVA: 0x00016EE0 File Offset: 0x000150E0
			// (set) Token: 0x060004E5 RID: 1253 RVA: 0x00016F14 File Offset: 0x00015114
			public unsafe Dictionary<string, Object> variables
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr_variables);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr_variables), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000179 RID: 377
			// (get) Token: 0x060004E6 RID: 1254 RVA: 0x00016F3C File Offset: 0x0001513C
			// (set) Token: 0x060004E7 RID: 1255 RVA: 0x00016F70 File Offset: 0x00015170
			public unsafe DotNetClient field_Public_DotNetClient_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr_field_Public_DotNetClient_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DotNetClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr_field_Public_DotNetClient_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700017A RID: 378
			// (get) Token: 0x060004E8 RID: 1256 RVA: 0x00016F98 File Offset: 0x00015198
			// (set) Token: 0x060004E9 RID: 1257 RVA: 0x00016FC1 File Offset: 0x000151C1
			public unsafe string key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr_key);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr_key), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700017B RID: 379
			// (get) Token: 0x060004EA RID: 1258 RVA: 0x00016FE8 File Offset: 0x000151E8
			// (set) Token: 0x060004EB RID: 1259 RVA: 0x0001701C File Offset: 0x0001521C
			public unsafe HttpClient _client_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr__client_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr__client_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700017C RID: 380
			// (get) Token: 0x060004EC RID: 1260 RVA: 0x00017044 File Offset: 0x00015244
			// (set) Token: 0x060004ED RID: 1261 RVA: 0x00017078 File Offset: 0x00015278
			public unsafe StringContent _content_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr__content_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringContent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr__content_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700017D RID: 381
			// (get) Token: 0x060004EE RID: 1262 RVA: 0x000170A0 File Offset: 0x000152A0
			// (set) Token: 0x060004EF RID: 1263 RVA: 0x000170D4 File Offset: 0x000152D4
			public unsafe HttpResponseMessage _response_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr__response_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpResponseMessage>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr__response_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700017E RID: 382
			// (get) Token: 0x060004F0 RID: 1264 RVA: 0x000170FC File Offset: 0x000152FC
			// (set) Token: 0x060004F1 RID: 1265 RVA: 0x00017130 File Offset: 0x00015330
			public unsafe TaskAwaiter<HttpResponseMessage> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<HttpResponseMessage>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700017F RID: 383
			// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00017158 File Offset: 0x00015358
			// (set) Token: 0x060004F3 RID: 1267 RVA: 0x0001718C File Offset: 0x0001538C
			public unsafe TaskAwaiter<string> __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__1<T>.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002F7 RID: 759
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040002F8 RID: 760
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040002F9 RID: 761
			private static readonly IntPtr NativeFieldInfoPtr_query;

			// Token: 0x040002FA RID: 762
			private static readonly IntPtr NativeFieldInfoPtr_variables;

			// Token: 0x040002FB RID: 763
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_DotNetClient_0;

			// Token: 0x040002FC RID: 764
			private static readonly IntPtr NativeFieldInfoPtr_key;

			// Token: 0x040002FD RID: 765
			private static readonly IntPtr NativeFieldInfoPtr__client_5__2;

			// Token: 0x040002FE RID: 766
			private static readonly IntPtr NativeFieldInfoPtr__content_5__3;

			// Token: 0x040002FF RID: 767
			private static readonly IntPtr NativeFieldInfoPtr__response_5__4;

			// Token: 0x04000300 RID: 768
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000301 RID: 769
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04000302 RID: 770
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000303 RID: 771
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000068 RID: 104
		[ObfuscatedName("NatML.API.Graph.DotNetClient/<Download>d__2")]
		public sealed class _Download_d__2 : ValueType
		{
			// Token: 0x060004F4 RID: 1268 RVA: 0x000171B4 File Offset: 0x000153B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123486, XrefRangeEnd = 1123539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient._Download_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004F5 RID: 1269 RVA: 0x000171FC File Offset: 0x000153FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123539, XrefRangeEnd = 1123545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient._Download_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060004F6 RID: 1270 RVA: 0x0001725C File Offset: 0x0001545C
			// Note: this type is marked as 'beforefieldinit'.
			static _Download_d__2()
			{
				Il2CppClassPointerStore<DotNetClient._Download_d__2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, "<Download>d__2");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DotNetClient._Download_d__2>.NativeClassPtr);
				DotNetClient._Download_d__2.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Download_d__2>.NativeClassPtr, "<>1__state");
				DotNetClient._Download_d__2.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Download_d__2>.NativeClassPtr, "<>t__builder");
				DotNetClient._Download_d__2.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Download_d__2>.NativeClassPtr, "url");
				DotNetClient._Download_d__2.NativeFieldInfoPtr__client_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Download_d__2>.NativeClassPtr, "<client>5__2");
				DotNetClient._Download_d__2.NativeFieldInfoPtr__dataStream_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Download_d__2>.NativeClassPtr, "<dataStream>5__3");
				DotNetClient._Download_d__2.NativeFieldInfoPtr__memoryStream_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Download_d__2>.NativeClassPtr, "<memoryStream>5__4");
				DotNetClient._Download_d__2.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Download_d__2>.NativeClassPtr, "<>u__1");
				DotNetClient._Download_d__2.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Download_d__2>.NativeClassPtr, "<>u__2");
				DotNetClient._Download_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient._Download_d__2>.NativeClassPtr, 100663680);
				DotNetClient._Download_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient._Download_d__2>.NativeClassPtr, 100663681);
			}

			// Token: 0x060004F7 RID: 1271 RVA: 0x00004243 File Offset: 0x00002443
			public _Download_d__2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060004F8 RID: 1272 RVA: 0x0001734F File Offset: 0x0001554F
			public _Download_d__2()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DotNetClient._Download_d__2>.NativeClassPtr))
			{
			}

			// Token: 0x17000180 RID: 384
			// (get) Token: 0x060004F9 RID: 1273 RVA: 0x00017364 File Offset: 0x00015564
			// (set) Token: 0x060004FA RID: 1274 RVA: 0x0001738C File Offset: 0x0001558C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__2.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__2.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000181 RID: 385
			// (get) Token: 0x060004FB RID: 1275 RVA: 0x000173B0 File Offset: 0x000155B0
			// (set) Token: 0x060004FC RID: 1276 RVA: 0x000173E4 File Offset: 0x000155E4
			public unsafe AsyncTaskMethodBuilder<MemoryStream> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__2.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<MemoryStream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__2.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000182 RID: 386
			// (get) Token: 0x060004FD RID: 1277 RVA: 0x0001740C File Offset: 0x0001560C
			// (set) Token: 0x060004FE RID: 1278 RVA: 0x00017435 File Offset: 0x00015635
			public unsafe string url
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__2.NativeFieldInfoPtr_url);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__2.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000183 RID: 387
			// (get) Token: 0x060004FF RID: 1279 RVA: 0x0001745C File Offset: 0x0001565C
			// (set) Token: 0x06000500 RID: 1280 RVA: 0x00017490 File Offset: 0x00015690
			public unsafe HttpClient _client_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__2.NativeFieldInfoPtr__client_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__2.NativeFieldInfoPtr__client_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000184 RID: 388
			// (get) Token: 0x06000501 RID: 1281 RVA: 0x000174B8 File Offset: 0x000156B8
			// (set) Token: 0x06000502 RID: 1282 RVA: 0x000174EC File Offset: 0x000156EC
			public unsafe Stream _dataStream_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__2.NativeFieldInfoPtr__dataStream_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__2.NativeFieldInfoPtr__dataStream_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000185 RID: 389
			// (get) Token: 0x06000503 RID: 1283 RVA: 0x00017514 File Offset: 0x00015714
			// (set) Token: 0x06000504 RID: 1284 RVA: 0x00017548 File Offset: 0x00015748
			public unsafe MemoryStream _memoryStream_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__2.NativeFieldInfoPtr__memoryStream_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__2.NativeFieldInfoPtr__memoryStream_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000186 RID: 390
			// (get) Token: 0x06000505 RID: 1285 RVA: 0x00017570 File Offset: 0x00015770
			// (set) Token: 0x06000506 RID: 1286 RVA: 0x000175A4 File Offset: 0x000157A4
			public unsafe TaskAwaiter<Stream> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__2.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Stream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__2.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000187 RID: 391
			// (get) Token: 0x06000507 RID: 1287 RVA: 0x000175CC File Offset: 0x000157CC
			// (set) Token: 0x06000508 RID: 1288 RVA: 0x000175FE File Offset: 0x000157FE
			public TaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__2.NativeFieldInfoPtr___u__2);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__2.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000304 RID: 772
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000305 RID: 773
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000306 RID: 774
			private static readonly IntPtr NativeFieldInfoPtr_url;

			// Token: 0x04000307 RID: 775
			private static readonly IntPtr NativeFieldInfoPtr__client_5__2;

			// Token: 0x04000308 RID: 776
			private static readonly IntPtr NativeFieldInfoPtr__dataStream_5__3;

			// Token: 0x04000309 RID: 777
			private static readonly IntPtr NativeFieldInfoPtr__memoryStream_5__4;

			// Token: 0x0400030A RID: 778
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400030B RID: 779
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x0400030C RID: 780
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400030D RID: 781
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000069 RID: 105
		[ObfuscatedName("NatML.API.Graph.DotNetClient/<Upload>d__3")]
		public sealed class _Upload_d__3 : ValueType
		{
			// Token: 0x06000509 RID: 1289 RVA: 0x00017634 File Offset: 0x00015834
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123545, XrefRangeEnd = 1123589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient._Upload_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600050A RID: 1290 RVA: 0x0001767C File Offset: 0x0001587C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123589, XrefRangeEnd = 1123593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient._Upload_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600050B RID: 1291 RVA: 0x000176DC File Offset: 0x000158DC
			// Note: this type is marked as 'beforefieldinit'.
			static _Upload_d__3()
			{
				Il2CppClassPointerStore<DotNetClient._Upload_d__3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, "<Upload>d__3");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DotNetClient._Upload_d__3>.NativeClassPtr);
				DotNetClient._Upload_d__3.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Upload_d__3>.NativeClassPtr, "<>1__state");
				DotNetClient._Upload_d__3.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Upload_d__3>.NativeClassPtr, "<>t__builder");
				DotNetClient._Upload_d__3.NativeFieldInfoPtr_stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Upload_d__3>.NativeClassPtr, "stream");
				DotNetClient._Upload_d__3.NativeFieldInfoPtr_mime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Upload_d__3>.NativeClassPtr, "mime");
				DotNetClient._Upload_d__3.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Upload_d__3>.NativeClassPtr, "url");
				DotNetClient._Upload_d__3.NativeFieldInfoPtr__client_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Upload_d__3>.NativeClassPtr, "<client>5__2");
				DotNetClient._Upload_d__3.NativeFieldInfoPtr__content_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Upload_d__3>.NativeClassPtr, "<content>5__3");
				DotNetClient._Upload_d__3.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Upload_d__3>.NativeClassPtr, "<>u__1");
				DotNetClient._Upload_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient._Upload_d__3>.NativeClassPtr, 100663682);
				DotNetClient._Upload_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient._Upload_d__3>.NativeClassPtr, 100663683);
			}

			// Token: 0x0600050C RID: 1292 RVA: 0x00004243 File Offset: 0x00002443
			public _Upload_d__3(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600050D RID: 1293 RVA: 0x000177CF File Offset: 0x000159CF
			public _Upload_d__3()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DotNetClient._Upload_d__3>.NativeClassPtr))
			{
			}

			// Token: 0x17000188 RID: 392
			// (get) Token: 0x0600050E RID: 1294 RVA: 0x000177E4 File Offset: 0x000159E4
			// (set) Token: 0x0600050F RID: 1295 RVA: 0x0001780C File Offset: 0x00015A0C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__3.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__3.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000189 RID: 393
			// (get) Token: 0x06000510 RID: 1296 RVA: 0x00017830 File Offset: 0x00015A30
			// (set) Token: 0x06000511 RID: 1297 RVA: 0x00017862 File Offset: 0x00015A62
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__3.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__3.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700018A RID: 394
			// (get) Token: 0x06000512 RID: 1298 RVA: 0x00017898 File Offset: 0x00015A98
			// (set) Token: 0x06000513 RID: 1299 RVA: 0x000178CC File Offset: 0x00015ACC
			public unsafe MemoryStream stream
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__3.NativeFieldInfoPtr_stream);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__3.NativeFieldInfoPtr_stream), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018B RID: 395
			// (get) Token: 0x06000514 RID: 1300 RVA: 0x000178F4 File Offset: 0x00015AF4
			// (set) Token: 0x06000515 RID: 1301 RVA: 0x0001791D File Offset: 0x00015B1D
			public unsafe string mime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__3.NativeFieldInfoPtr_mime);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__3.NativeFieldInfoPtr_mime), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700018C RID: 396
			// (get) Token: 0x06000516 RID: 1302 RVA: 0x00017944 File Offset: 0x00015B44
			// (set) Token: 0x06000517 RID: 1303 RVA: 0x0001796D File Offset: 0x00015B6D
			public unsafe string url
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__3.NativeFieldInfoPtr_url);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__3.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700018D RID: 397
			// (get) Token: 0x06000518 RID: 1304 RVA: 0x00017994 File Offset: 0x00015B94
			// (set) Token: 0x06000519 RID: 1305 RVA: 0x000179C8 File Offset: 0x00015BC8
			public unsafe HttpClient _client_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__3.NativeFieldInfoPtr__client_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__3.NativeFieldInfoPtr__client_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018E RID: 398
			// (get) Token: 0x0600051A RID: 1306 RVA: 0x000179F0 File Offset: 0x00015BF0
			// (set) Token: 0x0600051B RID: 1307 RVA: 0x00017A24 File Offset: 0x00015C24
			public unsafe StreamContent _content_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__3.NativeFieldInfoPtr__content_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamContent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__3.NativeFieldInfoPtr__content_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018F RID: 399
			// (get) Token: 0x0600051C RID: 1308 RVA: 0x00017A4C File Offset: 0x00015C4C
			// (set) Token: 0x0600051D RID: 1309 RVA: 0x00017A80 File Offset: 0x00015C80
			public unsafe TaskAwaiter<HttpResponseMessage> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__3.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<HttpResponseMessage>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__3.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400030E RID: 782
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400030F RID: 783
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000310 RID: 784
			private static readonly IntPtr NativeFieldInfoPtr_stream;

			// Token: 0x04000311 RID: 785
			private static readonly IntPtr NativeFieldInfoPtr_mime;

			// Token: 0x04000312 RID: 786
			private static readonly IntPtr NativeFieldInfoPtr_url;

			// Token: 0x04000313 RID: 787
			private static readonly IntPtr NativeFieldInfoPtr__client_5__2;

			// Token: 0x04000314 RID: 788
			private static readonly IntPtr NativeFieldInfoPtr__content_5__3;

			// Token: 0x04000315 RID: 789
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000316 RID: 790
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000317 RID: 791
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200006A RID: 106
		private sealed class MethodInfoStoreGeneric_Query_Public_Virtual_Final_New_Task_1_T_String_String_Dictionary_2_String_Object_0<T>
		{
			// Token: 0x04000318 RID: 792
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(DotNetClient.NativeMethodInfoPtr_Query_Public_Virtual_Final_New_Task_1_T_String_String_Dictionary_2_String_Object_0, Il2CppClassPointerStore<DotNetClient>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
