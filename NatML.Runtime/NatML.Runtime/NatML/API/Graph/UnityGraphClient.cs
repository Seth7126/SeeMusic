using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using UnityEngine.Networking;

namespace NatML.API.Graph
{
	// Token: 0x02000071 RID: 113
	public sealed class UnityGraphClient : Object
	{
		// Token: 0x0600053B RID: 1339 RVA: 0x0001823C File Offset: 0x0001643C
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityGraphClient(string url, string accessKey)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(accessKey);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x000182B8 File Offset: 0x000164B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123828, XrefRangeEnd = 1123837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient.MethodInfoStoreGeneric_Query_Public_Virtual_Final_New_Task_1_T_String_String_Dictionary_2_String_Object_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00018358 File Offset: 0x00016558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123837, XrefRangeEnd = 1123851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<MemoryStream> Download(string url)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient.NativeMethodInfoPtr_Download_Public_Virtual_Final_New_Task_1_MemoryStream_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<MemoryStream>>(intPtr3) : null;
			}
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x000183C8 File Offset: 0x000165C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123851, XrefRangeEnd = 1123863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient.NativeMethodInfoPtr_Upload_Public_Virtual_Final_New_Task_MemoryStream_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00018468 File Offset: 0x00016668
		// Note: this type is marked as 'beforefieldinit'.
		static UnityGraphClient()
		{
			Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Graph", "UnityGraphClient");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr);
			UnityGraphClient.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, "url");
			UnityGraphClient.NativeFieldInfoPtr_accessKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, "accessKey");
			UnityGraphClient.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, 100663691);
			UnityGraphClient.NativeMethodInfoPtr_Query_Public_Virtual_Final_New_Task_1_T_String_String_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, 100663692);
			UnityGraphClient.NativeMethodInfoPtr_Download_Public_Virtual_Final_New_Task_1_MemoryStream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, 100663693);
			UnityGraphClient.NativeMethodInfoPtr_Upload_Public_Virtual_Final_New_Task_MemoryStream_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, 100663694);
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00002833 File Offset: 0x00000A33
		public UnityGraphClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x00018510 File Offset: 0x00016710
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x00018539 File Offset: 0x00016739
		public unsafe string url
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient.NativeFieldInfoPtr_url);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x00018560 File Offset: 0x00016760
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x00018589 File Offset: 0x00016789
		public unsafe string accessKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient.NativeFieldInfoPtr_accessKey);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient.NativeFieldInfoPtr_accessKey), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000326 RID: 806
		private static readonly IntPtr NativeFieldInfoPtr_url;

		// Token: 0x04000327 RID: 807
		private static readonly IntPtr NativeFieldInfoPtr_accessKey;

		// Token: 0x04000328 RID: 808
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x04000329 RID: 809
		private static readonly IntPtr NativeMethodInfoPtr_Query_Public_Virtual_Final_New_Task_1_T_String_String_Dictionary_2_String_Object_0;

		// Token: 0x0400032A RID: 810
		private static readonly IntPtr NativeMethodInfoPtr_Download_Public_Virtual_Final_New_Task_1_MemoryStream_String_0;

		// Token: 0x0400032B RID: 811
		private static readonly IntPtr NativeMethodInfoPtr_Upload_Public_Virtual_Final_New_Task_MemoryStream_String_String_0;

		// Token: 0x02000072 RID: 114
		[ObfuscatedName("NatML.API.Graph.UnityGraphClient/<Query>d__1`1")]
		public sealed class _Query_d__1<T> : ValueType
		{
			// Token: 0x06000545 RID: 1349 RVA: 0x000185B0 File Offset: 0x000167B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123634, XrefRangeEnd = 1123715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient._Query_d__1<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000546 RID: 1350 RVA: 0x000185F8 File Offset: 0x000167F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123715, XrefRangeEnd = 1123720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient._Query_d__1<T>.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000547 RID: 1351 RVA: 0x00018658 File Offset: 0x00016858
			// Note: this type is marked as 'beforefieldinit'.
			static _Query_d__1()
			{
				Il2CppClassPointerStore<UnityGraphClient._Query_d__1<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, "<Query>d__1`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityGraphClient._Query_d__1<T>>.NativeClassPtr);
				UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Query_d__1<T>>.NativeClassPtr, "<>1__state");
				UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Query_d__1<T>>.NativeClassPtr, "<>t__builder");
				UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr_query = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Query_d__1<T>>.NativeClassPtr, "query");
				UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr_variables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Query_d__1<T>>.NativeClassPtr, "variables");
				UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr_field_Public_UnityGraphClient_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Query_d__1<T>>.NativeClassPtr, "<>4__this");
				UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Query_d__1<T>>.NativeClassPtr, "key");
				UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr__client_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Query_d__1<T>>.NativeClassPtr, "<client>5__2");
				UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Query_d__1<T>>.NativeClassPtr, "<>u__1");
				UnityGraphClient._Query_d__1<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient._Query_d__1<T>>.NativeClassPtr, 100663695);
				UnityGraphClient._Query_d__1<T>.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient._Query_d__1<T>>.NativeClassPtr, 100663696);
			}

			// Token: 0x06000548 RID: 1352 RVA: 0x00004243 File Offset: 0x00002443
			public _Query_d__1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000549 RID: 1353 RVA: 0x00018786 File Offset: 0x00016986
			public _Query_d__1()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityGraphClient._Query_d__1<T>>.NativeClassPtr))
			{
			}

			// Token: 0x17000197 RID: 407
			// (get) Token: 0x0600054A RID: 1354 RVA: 0x00018798 File Offset: 0x00016998
			// (set) Token: 0x0600054B RID: 1355 RVA: 0x000187C0 File Offset: 0x000169C0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000198 RID: 408
			// (get) Token: 0x0600054C RID: 1356 RVA: 0x000187E4 File Offset: 0x000169E4
			// (set) Token: 0x0600054D RID: 1357 RVA: 0x00018818 File Offset: 0x00016A18
			public unsafe AsyncTaskMethodBuilder<T> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000199 RID: 409
			// (get) Token: 0x0600054E RID: 1358 RVA: 0x00018840 File Offset: 0x00016A40
			// (set) Token: 0x0600054F RID: 1359 RVA: 0x00018869 File Offset: 0x00016A69
			public unsafe string query
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr_query);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr_query), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700019A RID: 410
			// (get) Token: 0x06000550 RID: 1360 RVA: 0x00018890 File Offset: 0x00016A90
			// (set) Token: 0x06000551 RID: 1361 RVA: 0x000188C4 File Offset: 0x00016AC4
			public unsafe Dictionary<string, Object> variables
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr_variables);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr_variables), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700019B RID: 411
			// (get) Token: 0x06000552 RID: 1362 RVA: 0x000188EC File Offset: 0x00016AEC
			// (set) Token: 0x06000553 RID: 1363 RVA: 0x00018920 File Offset: 0x00016B20
			public unsafe UnityGraphClient field_Public_UnityGraphClient_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr_field_Public_UnityGraphClient_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityGraphClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr_field_Public_UnityGraphClient_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700019C RID: 412
			// (get) Token: 0x06000554 RID: 1364 RVA: 0x00018948 File Offset: 0x00016B48
			// (set) Token: 0x06000555 RID: 1365 RVA: 0x00018971 File Offset: 0x00016B71
			public unsafe string key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr_key);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr_key), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700019D RID: 413
			// (get) Token: 0x06000556 RID: 1366 RVA: 0x00018998 File Offset: 0x00016B98
			// (set) Token: 0x06000557 RID: 1367 RVA: 0x000189CC File Offset: 0x00016BCC
			public unsafe UnityWebRequest _client_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr__client_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr__client_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700019E RID: 414
			// (get) Token: 0x06000558 RID: 1368 RVA: 0x000189F4 File Offset: 0x00016BF4
			// (set) Token: 0x06000559 RID: 1369 RVA: 0x00018A1C File Offset: 0x00016C1C
			public unsafe YieldAwaitable.YieldAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr___u__1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__1<T>.NativeFieldInfoPtr___u__1)) = value;
				}
			}

			// Token: 0x0400032C RID: 812
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400032D RID: 813
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400032E RID: 814
			private static readonly IntPtr NativeFieldInfoPtr_query;

			// Token: 0x0400032F RID: 815
			private static readonly IntPtr NativeFieldInfoPtr_variables;

			// Token: 0x04000330 RID: 816
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_UnityGraphClient_0;

			// Token: 0x04000331 RID: 817
			private static readonly IntPtr NativeFieldInfoPtr_key;

			// Token: 0x04000332 RID: 818
			private static readonly IntPtr NativeFieldInfoPtr__client_5__2;

			// Token: 0x04000333 RID: 819
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000334 RID: 820
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000335 RID: 821
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000073 RID: 115
		[ObfuscatedName("NatML.API.Graph.UnityGraphClient/<Download>d__2")]
		public sealed class _Download_d__2 : ValueType
		{
			// Token: 0x0600055A RID: 1370 RVA: 0x00018A40 File Offset: 0x00016C40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123720, XrefRangeEnd = 1123763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient._Download_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600055B RID: 1371 RVA: 0x00018A88 File Offset: 0x00016C88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123763, XrefRangeEnd = 1123769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient._Download_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600055C RID: 1372 RVA: 0x00018AE8 File Offset: 0x00016CE8
			// Note: this type is marked as 'beforefieldinit'.
			static _Download_d__2()
			{
				Il2CppClassPointerStore<UnityGraphClient._Download_d__2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, "<Download>d__2");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityGraphClient._Download_d__2>.NativeClassPtr);
				UnityGraphClient._Download_d__2.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Download_d__2>.NativeClassPtr, "<>1__state");
				UnityGraphClient._Download_d__2.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Download_d__2>.NativeClassPtr, "<>t__builder");
				UnityGraphClient._Download_d__2.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Download_d__2>.NativeClassPtr, "url");
				UnityGraphClient._Download_d__2.NativeFieldInfoPtr__request_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Download_d__2>.NativeClassPtr, "<request>5__2");
				UnityGraphClient._Download_d__2.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Download_d__2>.NativeClassPtr, "<>u__1");
				UnityGraphClient._Download_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient._Download_d__2>.NativeClassPtr, 100663697);
				UnityGraphClient._Download_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient._Download_d__2>.NativeClassPtr, 100663698);
			}

			// Token: 0x0600055D RID: 1373 RVA: 0x00004243 File Offset: 0x00002443
			public _Download_d__2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600055E RID: 1374 RVA: 0x00018B9F File Offset: 0x00016D9F
			public _Download_d__2()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityGraphClient._Download_d__2>.NativeClassPtr))
			{
			}

			// Token: 0x1700019F RID: 415
			// (get) Token: 0x0600055F RID: 1375 RVA: 0x00018BB4 File Offset: 0x00016DB4
			// (set) Token: 0x06000560 RID: 1376 RVA: 0x00018BDC File Offset: 0x00016DDC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__2.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__2.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170001A0 RID: 416
			// (get) Token: 0x06000561 RID: 1377 RVA: 0x00018C00 File Offset: 0x00016E00
			// (set) Token: 0x06000562 RID: 1378 RVA: 0x00018C34 File Offset: 0x00016E34
			public unsafe AsyncTaskMethodBuilder<MemoryStream> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__2.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<MemoryStream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__2.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A1 RID: 417
			// (get) Token: 0x06000563 RID: 1379 RVA: 0x00018C5C File Offset: 0x00016E5C
			// (set) Token: 0x06000564 RID: 1380 RVA: 0x00018C85 File Offset: 0x00016E85
			public unsafe string url
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__2.NativeFieldInfoPtr_url);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__2.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170001A2 RID: 418
			// (get) Token: 0x06000565 RID: 1381 RVA: 0x00018CAC File Offset: 0x00016EAC
			// (set) Token: 0x06000566 RID: 1382 RVA: 0x00018CE0 File Offset: 0x00016EE0
			public unsafe UnityWebRequest _request_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__2.NativeFieldInfoPtr__request_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__2.NativeFieldInfoPtr__request_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A3 RID: 419
			// (get) Token: 0x06000567 RID: 1383 RVA: 0x00018D08 File Offset: 0x00016F08
			// (set) Token: 0x06000568 RID: 1384 RVA: 0x00018D30 File Offset: 0x00016F30
			public unsafe YieldAwaitable.YieldAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__2.NativeFieldInfoPtr___u__1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__2.NativeFieldInfoPtr___u__1)) = value;
				}
			}

			// Token: 0x04000336 RID: 822
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000337 RID: 823
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000338 RID: 824
			private static readonly IntPtr NativeFieldInfoPtr_url;

			// Token: 0x04000339 RID: 825
			private static readonly IntPtr NativeFieldInfoPtr__request_5__2;

			// Token: 0x0400033A RID: 826
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400033B RID: 827
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400033C RID: 828
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000074 RID: 116
		[ObfuscatedName("NatML.API.Graph.UnityGraphClient/<Upload>d__3")]
		public sealed class _Upload_d__3 : ValueType
		{
			// Token: 0x06000569 RID: 1385 RVA: 0x00018D54 File Offset: 0x00016F54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123769, XrefRangeEnd = 1123824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient._Upload_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600056A RID: 1386 RVA: 0x00018D9C File Offset: 0x00016F9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123824, XrefRangeEnd = 1123828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient._Upload_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600056B RID: 1387 RVA: 0x00018DFC File Offset: 0x00016FFC
			// Note: this type is marked as 'beforefieldinit'.
			static _Upload_d__3()
			{
				Il2CppClassPointerStore<UnityGraphClient._Upload_d__3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, "<Upload>d__3");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityGraphClient._Upload_d__3>.NativeClassPtr);
				UnityGraphClient._Upload_d__3.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Upload_d__3>.NativeClassPtr, "<>1__state");
				UnityGraphClient._Upload_d__3.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Upload_d__3>.NativeClassPtr, "<>t__builder");
				UnityGraphClient._Upload_d__3.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Upload_d__3>.NativeClassPtr, "url");
				UnityGraphClient._Upload_d__3.NativeFieldInfoPtr_stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Upload_d__3>.NativeClassPtr, "stream");
				UnityGraphClient._Upload_d__3.NativeFieldInfoPtr_mime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Upload_d__3>.NativeClassPtr, "mime");
				UnityGraphClient._Upload_d__3.NativeFieldInfoPtr__client_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Upload_d__3>.NativeClassPtr, "<client>5__2");
				UnityGraphClient._Upload_d__3.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Upload_d__3>.NativeClassPtr, "<>u__1");
				UnityGraphClient._Upload_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient._Upload_d__3>.NativeClassPtr, 100663699);
				UnityGraphClient._Upload_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient._Upload_d__3>.NativeClassPtr, 100663700);
			}

			// Token: 0x0600056C RID: 1388 RVA: 0x00004243 File Offset: 0x00002443
			public _Upload_d__3(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600056D RID: 1389 RVA: 0x00018EDB File Offset: 0x000170DB
			public _Upload_d__3()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityGraphClient._Upload_d__3>.NativeClassPtr))
			{
			}

			// Token: 0x170001A4 RID: 420
			// (get) Token: 0x0600056E RID: 1390 RVA: 0x00018EF0 File Offset: 0x000170F0
			// (set) Token: 0x0600056F RID: 1391 RVA: 0x00018F18 File Offset: 0x00017118
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__3.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__3.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170001A5 RID: 421
			// (get) Token: 0x06000570 RID: 1392 RVA: 0x00018F3C File Offset: 0x0001713C
			// (set) Token: 0x06000571 RID: 1393 RVA: 0x00018F6E File Offset: 0x0001716E
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__3.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__3.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170001A6 RID: 422
			// (get) Token: 0x06000572 RID: 1394 RVA: 0x00018FA4 File Offset: 0x000171A4
			// (set) Token: 0x06000573 RID: 1395 RVA: 0x00018FCD File Offset: 0x000171CD
			public unsafe string url
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__3.NativeFieldInfoPtr_url);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__3.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170001A7 RID: 423
			// (get) Token: 0x06000574 RID: 1396 RVA: 0x00018FF4 File Offset: 0x000171F4
			// (set) Token: 0x06000575 RID: 1397 RVA: 0x00019028 File Offset: 0x00017228
			public unsafe MemoryStream stream
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__3.NativeFieldInfoPtr_stream);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__3.NativeFieldInfoPtr_stream), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A8 RID: 424
			// (get) Token: 0x06000576 RID: 1398 RVA: 0x00019050 File Offset: 0x00017250
			// (set) Token: 0x06000577 RID: 1399 RVA: 0x00019079 File Offset: 0x00017279
			public unsafe string mime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__3.NativeFieldInfoPtr_mime);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__3.NativeFieldInfoPtr_mime), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170001A9 RID: 425
			// (get) Token: 0x06000578 RID: 1400 RVA: 0x000190A0 File Offset: 0x000172A0
			// (set) Token: 0x06000579 RID: 1401 RVA: 0x000190D4 File Offset: 0x000172D4
			public unsafe UnityWebRequest _client_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__3.NativeFieldInfoPtr__client_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__3.NativeFieldInfoPtr__client_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001AA RID: 426
			// (get) Token: 0x0600057A RID: 1402 RVA: 0x000190FC File Offset: 0x000172FC
			// (set) Token: 0x0600057B RID: 1403 RVA: 0x00019124 File Offset: 0x00017324
			public unsafe YieldAwaitable.YieldAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__3.NativeFieldInfoPtr___u__1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__3.NativeFieldInfoPtr___u__1)) = value;
				}
			}

			// Token: 0x0400033D RID: 829
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400033E RID: 830
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400033F RID: 831
			private static readonly IntPtr NativeFieldInfoPtr_url;

			// Token: 0x04000340 RID: 832
			private static readonly IntPtr NativeFieldInfoPtr_stream;

			// Token: 0x04000341 RID: 833
			private static readonly IntPtr NativeFieldInfoPtr_mime;

			// Token: 0x04000342 RID: 834
			private static readonly IntPtr NativeFieldInfoPtr__client_5__2;

			// Token: 0x04000343 RID: 835
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000344 RID: 836
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000345 RID: 837
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000075 RID: 117
		private sealed class MethodInfoStoreGeneric_Query_Public_Virtual_Final_New_Task_1_T_String_String_Dictionary_2_String_Object_0<T>
		{
			// Token: 0x04000346 RID: 838
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UnityGraphClient.NativeMethodInfoPtr_Query_Public_Virtual_Final_New_Task_1_T_String_String_Dictionary_2_String_Object_0, Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
