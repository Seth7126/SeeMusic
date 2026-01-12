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

namespace Function.Graph
{
	// Token: 0x02000053 RID: 83
	public sealed class UnityGraphClient : Object
	{
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000349 RID: 841 RVA: 0x0000DF24 File Offset: 0x0000C124
		// (set) Token: 0x0600034A RID: 842 RVA: 0x0000DF70 File Offset: 0x0000C170
		public unsafe string Id
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient.NativeMethodInfoPtr_set_Id_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0000DFCC File Offset: 0x0000C1CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityGraphClient(string url, string accessKey, string id = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(accessKey);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0000E060 File Offset: 0x0000C260
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143130, XrefRangeEnd = 1143139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

		// Token: 0x0600034D RID: 845 RVA: 0x0000E100 File Offset: 0x0000C300
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143139, XrefRangeEnd = 1143153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

		// Token: 0x0600034E RID: 846 RVA: 0x0000E170 File Offset: 0x0000C370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143153, XrefRangeEnd = 1143165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task Upload(Stream stream, string url, string mime = null)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient.NativeMethodInfoPtr_Upload_Public_Virtual_Final_New_Task_Stream_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0000E210 File Offset: 0x0000C410
		// Note: this type is marked as 'beforefieldinit'.
		static UnityGraphClient()
		{
			Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Graph", "UnityGraphClient");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr);
			UnityGraphClient.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, "<Id>k__BackingField");
			UnityGraphClient.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, "url");
			UnityGraphClient.NativeFieldInfoPtr_accessKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, "accessKey");
			UnityGraphClient.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, 100663437);
			UnityGraphClient.NativeMethodInfoPtr_set_Id_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, 100663438);
			UnityGraphClient.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, 100663439);
			UnityGraphClient.NativeMethodInfoPtr_Query_Public_Virtual_Final_New_Task_1_T_String_String_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, 100663440);
			UnityGraphClient.NativeMethodInfoPtr_Download_Public_Virtual_Final_New_Task_1_MemoryStream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, 100663441);
			UnityGraphClient.NativeMethodInfoPtr_Upload_Public_Virtual_Final_New_Task_Stream_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, 100663442);
		}

		// Token: 0x06000350 RID: 848 RVA: 0x000025B8 File Offset: 0x000007B8
		public UnityGraphClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000351 RID: 849 RVA: 0x0000E2F4 File Offset: 0x0000C4F4
		// (set) Token: 0x06000352 RID: 850 RVA: 0x0000E31D File Offset: 0x0000C51D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000353 RID: 851 RVA: 0x0000E344 File Offset: 0x0000C544
		// (set) Token: 0x06000354 RID: 852 RVA: 0x0000E36D File Offset: 0x0000C56D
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

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000355 RID: 853 RVA: 0x0000E394 File Offset: 0x0000C594
		// (set) Token: 0x06000356 RID: 854 RVA: 0x0000E3BD File Offset: 0x0000C5BD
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

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeFieldInfoPtr_url;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeFieldInfoPtr_accessKey;

		// Token: 0x040001C9 RID: 457
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040001CA RID: 458
		private static readonly IntPtr NativeMethodInfoPtr_set_Id_Private_set_Void_String_0;

		// Token: 0x040001CB RID: 459
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_0;

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeMethodInfoPtr_Query_Public_Virtual_Final_New_Task_1_T_String_String_Dictionary_2_String_Object_0;

		// Token: 0x040001CD RID: 461
		private static readonly IntPtr NativeMethodInfoPtr_Download_Public_Virtual_Final_New_Task_1_MemoryStream_String_0;

		// Token: 0x040001CE RID: 462
		private static readonly IntPtr NativeMethodInfoPtr_Upload_Public_Virtual_Final_New_Task_Stream_String_String_0;

		// Token: 0x02000054 RID: 84
		[ObfuscatedName("Function.Graph.UnityGraphClient/<Query>d__5`1")]
		public sealed class _Query_d__5<T> : ValueType
		{
			// Token: 0x06000357 RID: 855 RVA: 0x0000E3E4 File Offset: 0x0000C5E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142940, XrefRangeEnd = 1143021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient._Query_d__5<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000358 RID: 856 RVA: 0x0000E42C File Offset: 0x0000C62C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient._Query_d__5<T>.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000359 RID: 857 RVA: 0x0000E48C File Offset: 0x0000C68C
			// Note: this type is marked as 'beforefieldinit'.
			static _Query_d__5()
			{
				Il2CppClassPointerStore<UnityGraphClient._Query_d__5<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, "<Query>d__5`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityGraphClient._Query_d__5<T>>.NativeClassPtr);
				UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Query_d__5<T>>.NativeClassPtr, "<>1__state");
				UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Query_d__5<T>>.NativeClassPtr, "<>t__builder");
				UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr_query = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Query_d__5<T>>.NativeClassPtr, "query");
				UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr_variables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Query_d__5<T>>.NativeClassPtr, "variables");
				UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr_field_Public_UnityGraphClient_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Query_d__5<T>>.NativeClassPtr, "<>4__this");
				UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Query_d__5<T>>.NativeClassPtr, "key");
				UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr__client_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Query_d__5<T>>.NativeClassPtr, "<client>5__2");
				UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Query_d__5<T>>.NativeClassPtr, "<>u__1");
				UnityGraphClient._Query_d__5<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient._Query_d__5<T>>.NativeClassPtr, 100663443);
				UnityGraphClient._Query_d__5<T>.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient._Query_d__5<T>>.NativeClassPtr, 100663444);
			}

			// Token: 0x0600035A RID: 858 RVA: 0x00002F9B File Offset: 0x0000119B
			public _Query_d__5(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600035B RID: 859 RVA: 0x0000E5BA File Offset: 0x0000C7BA
			public _Query_d__5()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityGraphClient._Query_d__5<T>>.NativeClassPtr))
			{
			}

			// Token: 0x17000116 RID: 278
			// (get) Token: 0x0600035C RID: 860 RVA: 0x0000E5CC File Offset: 0x0000C7CC
			// (set) Token: 0x0600035D RID: 861 RVA: 0x0000E5F4 File Offset: 0x0000C7F4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000117 RID: 279
			// (get) Token: 0x0600035E RID: 862 RVA: 0x0000E618 File Offset: 0x0000C818
			// (set) Token: 0x0600035F RID: 863 RVA: 0x0000E64C File Offset: 0x0000C84C
			public unsafe AsyncTaskMethodBuilder<T> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000118 RID: 280
			// (get) Token: 0x06000360 RID: 864 RVA: 0x0000E674 File Offset: 0x0000C874
			// (set) Token: 0x06000361 RID: 865 RVA: 0x0000E69D File Offset: 0x0000C89D
			public unsafe string query
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr_query);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr_query), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000119 RID: 281
			// (get) Token: 0x06000362 RID: 866 RVA: 0x0000E6C4 File Offset: 0x0000C8C4
			// (set) Token: 0x06000363 RID: 867 RVA: 0x0000E6F8 File Offset: 0x0000C8F8
			public unsafe Dictionary<string, Object> variables
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr_variables);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr_variables), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011A RID: 282
			// (get) Token: 0x06000364 RID: 868 RVA: 0x0000E720 File Offset: 0x0000C920
			// (set) Token: 0x06000365 RID: 869 RVA: 0x0000E754 File Offset: 0x0000C954
			public unsafe UnityGraphClient field_Public_UnityGraphClient_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr_field_Public_UnityGraphClient_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityGraphClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr_field_Public_UnityGraphClient_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011B RID: 283
			// (get) Token: 0x06000366 RID: 870 RVA: 0x0000E77C File Offset: 0x0000C97C
			// (set) Token: 0x06000367 RID: 871 RVA: 0x0000E7A5 File Offset: 0x0000C9A5
			public unsafe string key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr_key);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr_key), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700011C RID: 284
			// (get) Token: 0x06000368 RID: 872 RVA: 0x0000E7CC File Offset: 0x0000C9CC
			// (set) Token: 0x06000369 RID: 873 RVA: 0x0000E800 File Offset: 0x0000CA00
			public unsafe UnityWebRequest _client_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr__client_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr__client_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011D RID: 285
			// (get) Token: 0x0600036A RID: 874 RVA: 0x0000E828 File Offset: 0x0000CA28
			// (set) Token: 0x0600036B RID: 875 RVA: 0x0000E850 File Offset: 0x0000CA50
			public unsafe YieldAwaitable.YieldAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr___u__1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Query_d__5<T>.NativeFieldInfoPtr___u__1)) = value;
				}
			}

			// Token: 0x040001CF RID: 463
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040001D0 RID: 464
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040001D1 RID: 465
			private static readonly IntPtr NativeFieldInfoPtr_query;

			// Token: 0x040001D2 RID: 466
			private static readonly IntPtr NativeFieldInfoPtr_variables;

			// Token: 0x040001D3 RID: 467
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_UnityGraphClient_0;

			// Token: 0x040001D4 RID: 468
			private static readonly IntPtr NativeFieldInfoPtr_key;

			// Token: 0x040001D5 RID: 469
			private static readonly IntPtr NativeFieldInfoPtr__client_5__2;

			// Token: 0x040001D6 RID: 470
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040001D7 RID: 471
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001D8 RID: 472
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000055 RID: 85
		[ObfuscatedName("Function.Graph.UnityGraphClient/<Download>d__6")]
		public sealed class _Download_d__6 : ValueType
		{
			// Token: 0x0600036C RID: 876 RVA: 0x0000E874 File Offset: 0x0000CA74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143021, XrefRangeEnd = 1143064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient._Download_d__6.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600036D RID: 877 RVA: 0x0000E8BC File Offset: 0x0000CABC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143064, XrefRangeEnd = 1143070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient._Download_d__6.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600036E RID: 878 RVA: 0x0000E91C File Offset: 0x0000CB1C
			// Note: this type is marked as 'beforefieldinit'.
			static _Download_d__6()
			{
				Il2CppClassPointerStore<UnityGraphClient._Download_d__6>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, "<Download>d__6");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityGraphClient._Download_d__6>.NativeClassPtr);
				UnityGraphClient._Download_d__6.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Download_d__6>.NativeClassPtr, "<>1__state");
				UnityGraphClient._Download_d__6.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Download_d__6>.NativeClassPtr, "<>t__builder");
				UnityGraphClient._Download_d__6.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Download_d__6>.NativeClassPtr, "url");
				UnityGraphClient._Download_d__6.NativeFieldInfoPtr__request_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Download_d__6>.NativeClassPtr, "<request>5__2");
				UnityGraphClient._Download_d__6.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Download_d__6>.NativeClassPtr, "<>u__1");
				UnityGraphClient._Download_d__6.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient._Download_d__6>.NativeClassPtr, 100663445);
				UnityGraphClient._Download_d__6.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient._Download_d__6>.NativeClassPtr, 100663446);
			}

			// Token: 0x0600036F RID: 879 RVA: 0x00002F9B File Offset: 0x0000119B
			public _Download_d__6(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000370 RID: 880 RVA: 0x0000E9D3 File Offset: 0x0000CBD3
			public _Download_d__6()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityGraphClient._Download_d__6>.NativeClassPtr))
			{
			}

			// Token: 0x1700011E RID: 286
			// (get) Token: 0x06000371 RID: 881 RVA: 0x0000E9E8 File Offset: 0x0000CBE8
			// (set) Token: 0x06000372 RID: 882 RVA: 0x0000EA10 File Offset: 0x0000CC10
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__6.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__6.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700011F RID: 287
			// (get) Token: 0x06000373 RID: 883 RVA: 0x0000EA34 File Offset: 0x0000CC34
			// (set) Token: 0x06000374 RID: 884 RVA: 0x0000EA68 File Offset: 0x0000CC68
			public unsafe AsyncTaskMethodBuilder<MemoryStream> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__6.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<MemoryStream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__6.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000120 RID: 288
			// (get) Token: 0x06000375 RID: 885 RVA: 0x0000EA90 File Offset: 0x0000CC90
			// (set) Token: 0x06000376 RID: 886 RVA: 0x0000EAB9 File Offset: 0x0000CCB9
			public unsafe string url
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__6.NativeFieldInfoPtr_url);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__6.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000121 RID: 289
			// (get) Token: 0x06000377 RID: 887 RVA: 0x0000EAE0 File Offset: 0x0000CCE0
			// (set) Token: 0x06000378 RID: 888 RVA: 0x0000EB14 File Offset: 0x0000CD14
			public unsafe UnityWebRequest _request_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__6.NativeFieldInfoPtr__request_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__6.NativeFieldInfoPtr__request_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000122 RID: 290
			// (get) Token: 0x06000379 RID: 889 RVA: 0x0000EB3C File Offset: 0x0000CD3C
			// (set) Token: 0x0600037A RID: 890 RVA: 0x0000EB64 File Offset: 0x0000CD64
			public unsafe YieldAwaitable.YieldAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__6.NativeFieldInfoPtr___u__1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Download_d__6.NativeFieldInfoPtr___u__1)) = value;
				}
			}

			// Token: 0x040001D9 RID: 473
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040001DA RID: 474
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040001DB RID: 475
			private static readonly IntPtr NativeFieldInfoPtr_url;

			// Token: 0x040001DC RID: 476
			private static readonly IntPtr NativeFieldInfoPtr__request_5__2;

			// Token: 0x040001DD RID: 477
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040001DE RID: 478
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001DF RID: 479
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000056 RID: 86
		[ObfuscatedName("Function.Graph.UnityGraphClient/<Upload>d__7")]
		public sealed class _Upload_d__7 : ValueType
		{
			// Token: 0x0600037B RID: 891 RVA: 0x0000EB88 File Offset: 0x0000CD88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143070, XrefRangeEnd = 1143126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient._Upload_d__7.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600037C RID: 892 RVA: 0x0000EBD0 File Offset: 0x0000CDD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143126, XrefRangeEnd = 1143130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityGraphClient._Upload_d__7.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600037D RID: 893 RVA: 0x0000EC30 File Offset: 0x0000CE30
			// Note: this type is marked as 'beforefieldinit'.
			static _Upload_d__7()
			{
				Il2CppClassPointerStore<UnityGraphClient._Upload_d__7>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr, "<Upload>d__7");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityGraphClient._Upload_d__7>.NativeClassPtr);
				UnityGraphClient._Upload_d__7.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Upload_d__7>.NativeClassPtr, "<>1__state");
				UnityGraphClient._Upload_d__7.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Upload_d__7>.NativeClassPtr, "<>t__builder");
				UnityGraphClient._Upload_d__7.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Upload_d__7>.NativeClassPtr, "url");
				UnityGraphClient._Upload_d__7.NativeFieldInfoPtr_stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Upload_d__7>.NativeClassPtr, "stream");
				UnityGraphClient._Upload_d__7.NativeFieldInfoPtr_mime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Upload_d__7>.NativeClassPtr, "mime");
				UnityGraphClient._Upload_d__7.NativeFieldInfoPtr__client_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Upload_d__7>.NativeClassPtr, "<client>5__2");
				UnityGraphClient._Upload_d__7.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityGraphClient._Upload_d__7>.NativeClassPtr, "<>u__1");
				UnityGraphClient._Upload_d__7.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient._Upload_d__7>.NativeClassPtr, 100663447);
				UnityGraphClient._Upload_d__7.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityGraphClient._Upload_d__7>.NativeClassPtr, 100663448);
			}

			// Token: 0x0600037E RID: 894 RVA: 0x00002F9B File Offset: 0x0000119B
			public _Upload_d__7(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600037F RID: 895 RVA: 0x0000ED0F File Offset: 0x0000CF0F
			public _Upload_d__7()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityGraphClient._Upload_d__7>.NativeClassPtr))
			{
			}

			// Token: 0x17000123 RID: 291
			// (get) Token: 0x06000380 RID: 896 RVA: 0x0000ED24 File Offset: 0x0000CF24
			// (set) Token: 0x06000381 RID: 897 RVA: 0x0000ED4C File Offset: 0x0000CF4C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__7.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__7.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000124 RID: 292
			// (get) Token: 0x06000382 RID: 898 RVA: 0x0000ED70 File Offset: 0x0000CF70
			// (set) Token: 0x06000383 RID: 899 RVA: 0x0000EDA2 File Offset: 0x0000CFA2
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__7.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__7.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000125 RID: 293
			// (get) Token: 0x06000384 RID: 900 RVA: 0x0000EDD8 File Offset: 0x0000CFD8
			// (set) Token: 0x06000385 RID: 901 RVA: 0x0000EE01 File Offset: 0x0000D001
			public unsafe string url
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__7.NativeFieldInfoPtr_url);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__7.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000126 RID: 294
			// (get) Token: 0x06000386 RID: 902 RVA: 0x0000EE28 File Offset: 0x0000D028
			// (set) Token: 0x06000387 RID: 903 RVA: 0x0000EE5C File Offset: 0x0000D05C
			public unsafe Stream stream
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__7.NativeFieldInfoPtr_stream);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__7.NativeFieldInfoPtr_stream), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000127 RID: 295
			// (get) Token: 0x06000388 RID: 904 RVA: 0x0000EE84 File Offset: 0x0000D084
			// (set) Token: 0x06000389 RID: 905 RVA: 0x0000EEAD File Offset: 0x0000D0AD
			public unsafe string mime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__7.NativeFieldInfoPtr_mime);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__7.NativeFieldInfoPtr_mime), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000128 RID: 296
			// (get) Token: 0x0600038A RID: 906 RVA: 0x0000EED4 File Offset: 0x0000D0D4
			// (set) Token: 0x0600038B RID: 907 RVA: 0x0000EF08 File Offset: 0x0000D108
			public unsafe UnityWebRequest _client_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__7.NativeFieldInfoPtr__client_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__7.NativeFieldInfoPtr__client_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000129 RID: 297
			// (get) Token: 0x0600038C RID: 908 RVA: 0x0000EF30 File Offset: 0x0000D130
			// (set) Token: 0x0600038D RID: 909 RVA: 0x0000EF58 File Offset: 0x0000D158
			public unsafe YieldAwaitable.YieldAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__7.NativeFieldInfoPtr___u__1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityGraphClient._Upload_d__7.NativeFieldInfoPtr___u__1)) = value;
				}
			}

			// Token: 0x040001E0 RID: 480
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040001E1 RID: 481
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040001E2 RID: 482
			private static readonly IntPtr NativeFieldInfoPtr_url;

			// Token: 0x040001E3 RID: 483
			private static readonly IntPtr NativeFieldInfoPtr_stream;

			// Token: 0x040001E4 RID: 484
			private static readonly IntPtr NativeFieldInfoPtr_mime;

			// Token: 0x040001E5 RID: 485
			private static readonly IntPtr NativeFieldInfoPtr__client_5__2;

			// Token: 0x040001E6 RID: 486
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040001E7 RID: 487
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001E8 RID: 488
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000057 RID: 87
		private sealed class MethodInfoStoreGeneric_Query_Public_Virtual_Final_New_Task_1_T_String_String_Dictionary_2_String_Object_0<T>
		{
			// Token: 0x040001E9 RID: 489
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UnityGraphClient.NativeMethodInfoPtr_Query_Public_Virtual_Final_New_Task_1_T_String_String_Dictionary_2_String_Object_0, Il2CppClassPointerStore<UnityGraphClient>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
