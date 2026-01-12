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

namespace Function.Graph
{
	// Token: 0x02000049 RID: 73
	public sealed class DotNetClient : Object
	{
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060002DB RID: 731 RVA: 0x0000C3FC File Offset: 0x0000A5FC
		// (set) Token: 0x060002DC RID: 732 RVA: 0x0000C448 File Offset: 0x0000A648
		public unsafe string Id
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient.NativeMethodInfoPtr_set_Id_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000C4A4 File Offset: 0x0000A6A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142895, XrefRangeEnd = 1142899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DotNetClient(string url, string accessKey, string id = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0000C538 File Offset: 0x0000A738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142899, XrefRangeEnd = 1142908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

		// Token: 0x060002DF RID: 735 RVA: 0x0000C5D8 File Offset: 0x0000A7D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142908, XrefRangeEnd = 1142922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

		// Token: 0x060002E0 RID: 736 RVA: 0x0000C648 File Offset: 0x0000A848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142922, XrefRangeEnd = 1142934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient.NativeMethodInfoPtr_Upload_Public_Virtual_Final_New_Task_Stream_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000C6E8 File Offset: 0x0000A8E8
		// Note: this type is marked as 'beforefieldinit'.
		static DotNetClient()
		{
			Il2CppClassPointerStore<DotNetClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Graph", "DotNetClient");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr);
			DotNetClient.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, "<Id>k__BackingField");
			DotNetClient.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, "url");
			DotNetClient.NativeFieldInfoPtr_accessKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, "accessKey");
			DotNetClient.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, 100663418);
			DotNetClient.NativeMethodInfoPtr_set_Id_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, 100663419);
			DotNetClient.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, 100663420);
			DotNetClient.NativeMethodInfoPtr_Query_Public_Virtual_Final_New_Task_1_T_String_String_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, 100663421);
			DotNetClient.NativeMethodInfoPtr_Download_Public_Virtual_Final_New_Task_1_MemoryStream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, 100663422);
			DotNetClient.NativeMethodInfoPtr_Upload_Public_Virtual_Final_New_Task_Stream_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, 100663423);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x000025B8 File Offset: 0x000007B8
		public DotNetClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x0000C7CC File Offset: 0x0000A9CC
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x0000C7F5 File Offset: 0x0000A9F5
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x0000C81C File Offset: 0x0000AA1C
		// (set) Token: 0x060002E6 RID: 742 RVA: 0x0000C845 File Offset: 0x0000AA45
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

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000C86C File Offset: 0x0000AA6C
		// (set) Token: 0x060002E8 RID: 744 RVA: 0x0000C895 File Offset: 0x0000AA95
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

		// Token: 0x0400018E RID: 398
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400018F RID: 399
		private static readonly IntPtr NativeFieldInfoPtr_url;

		// Token: 0x04000190 RID: 400
		private static readonly IntPtr NativeFieldInfoPtr_accessKey;

		// Token: 0x04000191 RID: 401
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000192 RID: 402
		private static readonly IntPtr NativeMethodInfoPtr_set_Id_Private_set_Void_String_0;

		// Token: 0x04000193 RID: 403
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_0;

		// Token: 0x04000194 RID: 404
		private static readonly IntPtr NativeMethodInfoPtr_Query_Public_Virtual_Final_New_Task_1_T_String_String_Dictionary_2_String_Object_0;

		// Token: 0x04000195 RID: 405
		private static readonly IntPtr NativeMethodInfoPtr_Download_Public_Virtual_Final_New_Task_1_MemoryStream_String_0;

		// Token: 0x04000196 RID: 406
		private static readonly IntPtr NativeMethodInfoPtr_Upload_Public_Virtual_Final_New_Task_Stream_String_String_0;

		// Token: 0x0200004A RID: 74
		[ObfuscatedName("Function.Graph.DotNetClient/<Query>d__5`1")]
		public sealed class _Query_d__5<T> : ValueType
		{
			// Token: 0x060002E9 RID: 745 RVA: 0x0000C8BC File Offset: 0x0000AABC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142682, XrefRangeEnd = 1142775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient._Query_d__5<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002EA RID: 746 RVA: 0x0000C904 File Offset: 0x0000AB04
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient._Query_d__5<T>.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002EB RID: 747 RVA: 0x0000C964 File Offset: 0x0000AB64
			// Note: this type is marked as 'beforefieldinit'.
			static _Query_d__5()
			{
				Il2CppClassPointerStore<DotNetClient._Query_d__5<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, "<Query>d__5`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DotNetClient._Query_d__5<T>>.NativeClassPtr);
				DotNetClient._Query_d__5<T>.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__5<T>>.NativeClassPtr, "<>1__state");
				DotNetClient._Query_d__5<T>.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__5<T>>.NativeClassPtr, "<>t__builder");
				DotNetClient._Query_d__5<T>.NativeFieldInfoPtr_query = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__5<T>>.NativeClassPtr, "query");
				DotNetClient._Query_d__5<T>.NativeFieldInfoPtr_variables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__5<T>>.NativeClassPtr, "variables");
				DotNetClient._Query_d__5<T>.NativeFieldInfoPtr_field_Public_DotNetClient_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__5<T>>.NativeClassPtr, "<>4__this");
				DotNetClient._Query_d__5<T>.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__5<T>>.NativeClassPtr, "key");
				DotNetClient._Query_d__5<T>.NativeFieldInfoPtr__client_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__5<T>>.NativeClassPtr, "<client>5__2");
				DotNetClient._Query_d__5<T>.NativeFieldInfoPtr__content_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__5<T>>.NativeClassPtr, "<content>5__3");
				DotNetClient._Query_d__5<T>.NativeFieldInfoPtr__response_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__5<T>>.NativeClassPtr, "<response>5__4");
				DotNetClient._Query_d__5<T>.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__5<T>>.NativeClassPtr, "<>u__1");
				DotNetClient._Query_d__5<T>.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Query_d__5<T>>.NativeClassPtr, "<>u__2");
				DotNetClient._Query_d__5<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient._Query_d__5<T>>.NativeClassPtr, 100663424);
				DotNetClient._Query_d__5<T>.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient._Query_d__5<T>>.NativeClassPtr, 100663425);
			}

			// Token: 0x060002EC RID: 748 RVA: 0x00002F9B File Offset: 0x0000119B
			public _Query_d__5(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002ED RID: 749 RVA: 0x0000CACE File Offset: 0x0000ACCE
			public _Query_d__5()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DotNetClient._Query_d__5<T>>.NativeClassPtr))
			{
			}

			// Token: 0x170000F1 RID: 241
			// (get) Token: 0x060002EE RID: 750 RVA: 0x0000CAE0 File Offset: 0x0000ACE0
			// (set) Token: 0x060002EF RID: 751 RVA: 0x0000CB08 File Offset: 0x0000AD08
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170000F2 RID: 242
			// (get) Token: 0x060002F0 RID: 752 RVA: 0x0000CB2C File Offset: 0x0000AD2C
			// (set) Token: 0x060002F1 RID: 753 RVA: 0x0000CB60 File Offset: 0x0000AD60
			public unsafe AsyncTaskMethodBuilder<T> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F3 RID: 243
			// (get) Token: 0x060002F2 RID: 754 RVA: 0x0000CB88 File Offset: 0x0000AD88
			// (set) Token: 0x060002F3 RID: 755 RVA: 0x0000CBB1 File Offset: 0x0000ADB1
			public unsafe string query
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr_query);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr_query), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000F4 RID: 244
			// (get) Token: 0x060002F4 RID: 756 RVA: 0x0000CBD8 File Offset: 0x0000ADD8
			// (set) Token: 0x060002F5 RID: 757 RVA: 0x0000CC0C File Offset: 0x0000AE0C
			public unsafe Dictionary<string, Object> variables
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr_variables);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr_variables), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F5 RID: 245
			// (get) Token: 0x060002F6 RID: 758 RVA: 0x0000CC34 File Offset: 0x0000AE34
			// (set) Token: 0x060002F7 RID: 759 RVA: 0x0000CC68 File Offset: 0x0000AE68
			public unsafe DotNetClient field_Public_DotNetClient_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr_field_Public_DotNetClient_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DotNetClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr_field_Public_DotNetClient_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F6 RID: 246
			// (get) Token: 0x060002F8 RID: 760 RVA: 0x0000CC90 File Offset: 0x0000AE90
			// (set) Token: 0x060002F9 RID: 761 RVA: 0x0000CCB9 File Offset: 0x0000AEB9
			public unsafe string key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr_key);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr_key), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000F7 RID: 247
			// (get) Token: 0x060002FA RID: 762 RVA: 0x0000CCE0 File Offset: 0x0000AEE0
			// (set) Token: 0x060002FB RID: 763 RVA: 0x0000CD14 File Offset: 0x0000AF14
			public unsafe HttpClient _client_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr__client_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr__client_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F8 RID: 248
			// (get) Token: 0x060002FC RID: 764 RVA: 0x0000CD3C File Offset: 0x0000AF3C
			// (set) Token: 0x060002FD RID: 765 RVA: 0x0000CD70 File Offset: 0x0000AF70
			public unsafe StringContent _content_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr__content_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringContent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr__content_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F9 RID: 249
			// (get) Token: 0x060002FE RID: 766 RVA: 0x0000CD98 File Offset: 0x0000AF98
			// (set) Token: 0x060002FF RID: 767 RVA: 0x0000CDCC File Offset: 0x0000AFCC
			public unsafe HttpResponseMessage _response_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr__response_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpResponseMessage>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr__response_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000FA RID: 250
			// (get) Token: 0x06000300 RID: 768 RVA: 0x0000CDF4 File Offset: 0x0000AFF4
			// (set) Token: 0x06000301 RID: 769 RVA: 0x0000CE28 File Offset: 0x0000B028
			public unsafe TaskAwaiter<HttpResponseMessage> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<HttpResponseMessage>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000FB RID: 251
			// (get) Token: 0x06000302 RID: 770 RVA: 0x0000CE50 File Offset: 0x0000B050
			// (set) Token: 0x06000303 RID: 771 RVA: 0x0000CE84 File Offset: 0x0000B084
			public unsafe TaskAwaiter<string> __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Query_d__5<T>.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000197 RID: 407
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000198 RID: 408
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000199 RID: 409
			private static readonly IntPtr NativeFieldInfoPtr_query;

			// Token: 0x0400019A RID: 410
			private static readonly IntPtr NativeFieldInfoPtr_variables;

			// Token: 0x0400019B RID: 411
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_DotNetClient_0;

			// Token: 0x0400019C RID: 412
			private static readonly IntPtr NativeFieldInfoPtr_key;

			// Token: 0x0400019D RID: 413
			private static readonly IntPtr NativeFieldInfoPtr__client_5__2;

			// Token: 0x0400019E RID: 414
			private static readonly IntPtr NativeFieldInfoPtr__content_5__3;

			// Token: 0x0400019F RID: 415
			private static readonly IntPtr NativeFieldInfoPtr__response_5__4;

			// Token: 0x040001A0 RID: 416
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040001A1 RID: 417
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x040001A2 RID: 418
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001A3 RID: 419
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200004B RID: 75
		[ObfuscatedName("Function.Graph.DotNetClient/<Download>d__6")]
		public sealed class _Download_d__6 : ValueType
		{
			// Token: 0x06000304 RID: 772 RVA: 0x0000CEAC File Offset: 0x0000B0AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142775, XrefRangeEnd = 1142841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient._Download_d__6.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000305 RID: 773 RVA: 0x0000CEF4 File Offset: 0x0000B0F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142841, XrefRangeEnd = 1142847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient._Download_d__6.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000306 RID: 774 RVA: 0x0000CF54 File Offset: 0x0000B154
			// Note: this type is marked as 'beforefieldinit'.
			static _Download_d__6()
			{
				Il2CppClassPointerStore<DotNetClient._Download_d__6>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, "<Download>d__6");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DotNetClient._Download_d__6>.NativeClassPtr);
				DotNetClient._Download_d__6.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Download_d__6>.NativeClassPtr, "<>1__state");
				DotNetClient._Download_d__6.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Download_d__6>.NativeClassPtr, "<>t__builder");
				DotNetClient._Download_d__6.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Download_d__6>.NativeClassPtr, "url");
				DotNetClient._Download_d__6.NativeFieldInfoPtr__client_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Download_d__6>.NativeClassPtr, "<client>5__2");
				DotNetClient._Download_d__6.NativeFieldInfoPtr__dataStream_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Download_d__6>.NativeClassPtr, "<dataStream>5__3");
				DotNetClient._Download_d__6.NativeFieldInfoPtr__memoryStream_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Download_d__6>.NativeClassPtr, "<memoryStream>5__4");
				DotNetClient._Download_d__6.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Download_d__6>.NativeClassPtr, "<>u__1");
				DotNetClient._Download_d__6.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Download_d__6>.NativeClassPtr, "<>u__2");
				DotNetClient._Download_d__6.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient._Download_d__6>.NativeClassPtr, 100663426);
				DotNetClient._Download_d__6.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient._Download_d__6>.NativeClassPtr, 100663427);
			}

			// Token: 0x06000307 RID: 775 RVA: 0x00002F9B File Offset: 0x0000119B
			public _Download_d__6(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000308 RID: 776 RVA: 0x0000D047 File Offset: 0x0000B247
			public _Download_d__6()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DotNetClient._Download_d__6>.NativeClassPtr))
			{
			}

			// Token: 0x170000FC RID: 252
			// (get) Token: 0x06000309 RID: 777 RVA: 0x0000D05C File Offset: 0x0000B25C
			// (set) Token: 0x0600030A RID: 778 RVA: 0x0000D084 File Offset: 0x0000B284
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__6.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__6.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170000FD RID: 253
			// (get) Token: 0x0600030B RID: 779 RVA: 0x0000D0A8 File Offset: 0x0000B2A8
			// (set) Token: 0x0600030C RID: 780 RVA: 0x0000D0DC File Offset: 0x0000B2DC
			public unsafe AsyncTaskMethodBuilder<MemoryStream> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__6.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<MemoryStream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__6.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000FE RID: 254
			// (get) Token: 0x0600030D RID: 781 RVA: 0x0000D104 File Offset: 0x0000B304
			// (set) Token: 0x0600030E RID: 782 RVA: 0x0000D12D File Offset: 0x0000B32D
			public unsafe string url
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__6.NativeFieldInfoPtr_url);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__6.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000FF RID: 255
			// (get) Token: 0x0600030F RID: 783 RVA: 0x0000D154 File Offset: 0x0000B354
			// (set) Token: 0x06000310 RID: 784 RVA: 0x0000D188 File Offset: 0x0000B388
			public unsafe HttpClient _client_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__6.NativeFieldInfoPtr__client_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__6.NativeFieldInfoPtr__client_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000100 RID: 256
			// (get) Token: 0x06000311 RID: 785 RVA: 0x0000D1B0 File Offset: 0x0000B3B0
			// (set) Token: 0x06000312 RID: 786 RVA: 0x0000D1E4 File Offset: 0x0000B3E4
			public unsafe Stream _dataStream_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__6.NativeFieldInfoPtr__dataStream_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__6.NativeFieldInfoPtr__dataStream_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000101 RID: 257
			// (get) Token: 0x06000313 RID: 787 RVA: 0x0000D20C File Offset: 0x0000B40C
			// (set) Token: 0x06000314 RID: 788 RVA: 0x0000D240 File Offset: 0x0000B440
			public unsafe MemoryStream _memoryStream_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__6.NativeFieldInfoPtr__memoryStream_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__6.NativeFieldInfoPtr__memoryStream_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000102 RID: 258
			// (get) Token: 0x06000315 RID: 789 RVA: 0x0000D268 File Offset: 0x0000B468
			// (set) Token: 0x06000316 RID: 790 RVA: 0x0000D29C File Offset: 0x0000B49C
			public unsafe TaskAwaiter<Stream> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__6.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Stream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__6.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000103 RID: 259
			// (get) Token: 0x06000317 RID: 791 RVA: 0x0000D2C4 File Offset: 0x0000B4C4
			// (set) Token: 0x06000318 RID: 792 RVA: 0x0000D2F6 File Offset: 0x0000B4F6
			public TaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__6.NativeFieldInfoPtr___u__2);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Download_d__6.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040001A4 RID: 420
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040001A5 RID: 421
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040001A6 RID: 422
			private static readonly IntPtr NativeFieldInfoPtr_url;

			// Token: 0x040001A7 RID: 423
			private static readonly IntPtr NativeFieldInfoPtr__client_5__2;

			// Token: 0x040001A8 RID: 424
			private static readonly IntPtr NativeFieldInfoPtr__dataStream_5__3;

			// Token: 0x040001A9 RID: 425
			private static readonly IntPtr NativeFieldInfoPtr__memoryStream_5__4;

			// Token: 0x040001AA RID: 426
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040001AB RID: 427
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x040001AC RID: 428
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001AD RID: 429
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200004C RID: 76
		[ObfuscatedName("Function.Graph.DotNetClient/<Upload>d__7")]
		public sealed class _Upload_d__7 : ValueType
		{
			// Token: 0x06000319 RID: 793 RVA: 0x0000D32C File Offset: 0x0000B52C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142847, XrefRangeEnd = 1142891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient._Upload_d__7.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600031A RID: 794 RVA: 0x0000D374 File Offset: 0x0000B574
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142891, XrefRangeEnd = 1142895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotNetClient._Upload_d__7.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600031B RID: 795 RVA: 0x0000D3D4 File Offset: 0x0000B5D4
			// Note: this type is marked as 'beforefieldinit'.
			static _Upload_d__7()
			{
				Il2CppClassPointerStore<DotNetClient._Upload_d__7>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DotNetClient>.NativeClassPtr, "<Upload>d__7");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DotNetClient._Upload_d__7>.NativeClassPtr);
				DotNetClient._Upload_d__7.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Upload_d__7>.NativeClassPtr, "<>1__state");
				DotNetClient._Upload_d__7.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Upload_d__7>.NativeClassPtr, "<>t__builder");
				DotNetClient._Upload_d__7.NativeFieldInfoPtr_stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Upload_d__7>.NativeClassPtr, "stream");
				DotNetClient._Upload_d__7.NativeFieldInfoPtr_mime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Upload_d__7>.NativeClassPtr, "mime");
				DotNetClient._Upload_d__7.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Upload_d__7>.NativeClassPtr, "url");
				DotNetClient._Upload_d__7.NativeFieldInfoPtr__client_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Upload_d__7>.NativeClassPtr, "<client>5__2");
				DotNetClient._Upload_d__7.NativeFieldInfoPtr__content_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Upload_d__7>.NativeClassPtr, "<content>5__3");
				DotNetClient._Upload_d__7.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DotNetClient._Upload_d__7>.NativeClassPtr, "<>u__1");
				DotNetClient._Upload_d__7.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient._Upload_d__7>.NativeClassPtr, 100663428);
				DotNetClient._Upload_d__7.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotNetClient._Upload_d__7>.NativeClassPtr, 100663429);
			}

			// Token: 0x0600031C RID: 796 RVA: 0x00002F9B File Offset: 0x0000119B
			public _Upload_d__7(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600031D RID: 797 RVA: 0x0000D4C7 File Offset: 0x0000B6C7
			public _Upload_d__7()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DotNetClient._Upload_d__7>.NativeClassPtr))
			{
			}

			// Token: 0x17000104 RID: 260
			// (get) Token: 0x0600031E RID: 798 RVA: 0x0000D4DC File Offset: 0x0000B6DC
			// (set) Token: 0x0600031F RID: 799 RVA: 0x0000D504 File Offset: 0x0000B704
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__7.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__7.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000105 RID: 261
			// (get) Token: 0x06000320 RID: 800 RVA: 0x0000D528 File Offset: 0x0000B728
			// (set) Token: 0x06000321 RID: 801 RVA: 0x0000D55A File Offset: 0x0000B75A
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__7.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__7.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000106 RID: 262
			// (get) Token: 0x06000322 RID: 802 RVA: 0x0000D590 File Offset: 0x0000B790
			// (set) Token: 0x06000323 RID: 803 RVA: 0x0000D5C4 File Offset: 0x0000B7C4
			public unsafe Stream stream
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__7.NativeFieldInfoPtr_stream);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__7.NativeFieldInfoPtr_stream), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000107 RID: 263
			// (get) Token: 0x06000324 RID: 804 RVA: 0x0000D5EC File Offset: 0x0000B7EC
			// (set) Token: 0x06000325 RID: 805 RVA: 0x0000D615 File Offset: 0x0000B815
			public unsafe string mime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__7.NativeFieldInfoPtr_mime);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__7.NativeFieldInfoPtr_mime), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000108 RID: 264
			// (get) Token: 0x06000326 RID: 806 RVA: 0x0000D63C File Offset: 0x0000B83C
			// (set) Token: 0x06000327 RID: 807 RVA: 0x0000D665 File Offset: 0x0000B865
			public unsafe string url
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__7.NativeFieldInfoPtr_url);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__7.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000109 RID: 265
			// (get) Token: 0x06000328 RID: 808 RVA: 0x0000D68C File Offset: 0x0000B88C
			// (set) Token: 0x06000329 RID: 809 RVA: 0x0000D6C0 File Offset: 0x0000B8C0
			public unsafe HttpClient _client_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__7.NativeFieldInfoPtr__client_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__7.NativeFieldInfoPtr__client_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700010A RID: 266
			// (get) Token: 0x0600032A RID: 810 RVA: 0x0000D6E8 File Offset: 0x0000B8E8
			// (set) Token: 0x0600032B RID: 811 RVA: 0x0000D71C File Offset: 0x0000B91C
			public unsafe StreamContent _content_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__7.NativeFieldInfoPtr__content_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamContent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__7.NativeFieldInfoPtr__content_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700010B RID: 267
			// (get) Token: 0x0600032C RID: 812 RVA: 0x0000D744 File Offset: 0x0000B944
			// (set) Token: 0x0600032D RID: 813 RVA: 0x0000D778 File Offset: 0x0000B978
			public unsafe TaskAwaiter<HttpResponseMessage> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__7.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<HttpResponseMessage>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DotNetClient._Upload_d__7.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001AE RID: 430
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040001AF RID: 431
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040001B0 RID: 432
			private static readonly IntPtr NativeFieldInfoPtr_stream;

			// Token: 0x040001B1 RID: 433
			private static readonly IntPtr NativeFieldInfoPtr_mime;

			// Token: 0x040001B2 RID: 434
			private static readonly IntPtr NativeFieldInfoPtr_url;

			// Token: 0x040001B3 RID: 435
			private static readonly IntPtr NativeFieldInfoPtr__client_5__2;

			// Token: 0x040001B4 RID: 436
			private static readonly IntPtr NativeFieldInfoPtr__content_5__3;

			// Token: 0x040001B5 RID: 437
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040001B6 RID: 438
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001B7 RID: 439
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200004D RID: 77
		private sealed class MethodInfoStoreGeneric_Query_Public_Virtual_Final_New_Task_1_T_String_String_Dictionary_2_String_Object_0<T>
		{
			// Token: 0x040001B8 RID: 440
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(DotNetClient.NativeMethodInfoPtr_Query_Public_Virtual_Final_New_Task_1_T_String_String_Dictionary_2_String_Object_0, Il2CppClassPointerStore<DotNetClient>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
